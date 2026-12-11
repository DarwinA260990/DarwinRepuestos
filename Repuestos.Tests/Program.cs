using Microsoft.EntityFrameworkCore;
using Repuestos.API.Controllers;
using Repuestos.API.Middleware;
using Repuestos.Application.Contract;
using Repuestos.Application.Services;
using Repuestos.Domain.Entities;
using Repuestos.Domain.Repository;
using Repuestos.Infrastructure.Context;
using Repuestos.Infrastructure.Repositories;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

// Pruebas de integración aisladas: no usan ni modifican la base de datos LocalDB.
var file = Path.Combine(Path.GetTempPath(), $"repuestos-tests-{Guid.NewGuid():N}.db");
var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.WebHost.UseUrls("http://127.0.0.1:6180");
builder.Services.AddControllers().AddApplicationPart(typeof(MarcasController).Assembly);
builder.Services.AddCors(o=>o.AddDefaultPolicy(p=>p.WithOrigins("http://localhost:5500","http://127.0.0.1:5500").AllowAnyHeader().AllowAnyMethod()));
builder.Services.AddScoped<DataContext>(_=>new TestDataContext(new DbContextOptionsBuilder<DataContext>().UseSqlite($"Data Source={file}").Options));
builder.Services.AddScoped<IMarcaRepository,MarcaRepository>();builder.Services.AddScoped<IRepuestoRepository,RepuestoRepository>();
builder.Services.AddScoped<IClienteRepository,ClienteRepository>();builder.Services.AddScoped<IVentaRepository,VentaRepository>();
builder.Services.AddScoped<IMarcaService,MarcaService>();builder.Services.AddScoped<IRepuestoService,RepuestoService>();
builder.Services.AddScoped<IClienteService,ClienteService>();builder.Services.AddScoped<IVentaService,VentaService>();
var app=builder.Build();app.UseMiddleware<ErroresMiddleware>();app.UseCors();app.MapControllers();
using(var scope=app.Services.CreateScope())scope.ServiceProvider.GetRequiredService<DataContext>().Database.EnsureCreated();
await app.StartAsync();
if(args.Contains("--serve")){Console.WriteLine("Servidor de pruebas con SQLite: http://127.0.0.1:6180 (datos temporales)");await app.WaitForShutdownAsync();File.Delete(file);return;}
var http=new HttpClient{BaseAddress=new Uri("http://127.0.0.1:6180/api/")};int checks=0;
async Task<JsonElement> Call(string method,string path,object? body,int expected,string label){
 var req=new HttpRequestMessage(new HttpMethod(method),path);if(body!=null)req.Content=JsonContent.Create(body);
 var res=await http.SendAsync(req);var text=await res.Content.ReadAsStringAsync();
 if((int)res.StatusCode!=expected)throw new Exception($"{label}: esperado {expected}, recibido {(int)res.StatusCode}. {text}");
 checks++;Console.WriteLine($"OK {checks:00} {label}");return text.Length==0 || (int)res.StatusCode>=400 ? default:JsonSerializer.Deserialize<JsonElement>(text);
}
void Check(bool condition,string label){if(!condition)throw new Exception(label);checks++;Console.WriteLine($"OK {checks:00} {label}");}
try{
 var m=await Call("POST","Marcas",new{nombre="Bosch"},201,"Crear marca");int mid=m.GetProperty("id").GetInt32();
 await Call("POST","Marcas",new{nombre=" "},400,"Nombre de marca obligatorio");
 var c=await Call("POST","Clientes",new{nombre="Ana Pérez",documento="DOC-001",telefono="809-555-0100",direccion="Santo Domingo"},201,"Crear cliente");int cid=c.GetProperty("id").GetInt32();
 await Call("POST","Clientes",new{nombre="Otra",documento="DOC-001",telefono="8095550100",direccion="Centro"},409,"Documento único");
 foreach(var field in new[]{"nombre","documento","telefono","direccion"}){
 var data=new Dictionary<string,object>{{"nombre","Ana"},{"documento","D2"},{"telefono","8095550100"},{"direccion","Centro"}};data[field]="";
 await Call("POST","Clientes",data,400,$"Validar cliente: {field}");}
 await Call("POST","Clientes",new{nombre="Ana",documento="D2",telefono="abcdefghi",direccion="Centro"},400,"Rechazar teléfono sin dígitos");
 var product=new Dictionary<string,object>{{"codigo","F-001"},{"nombre","Filtro"},{"precio",450.50m},{"cantidad",10},{"marcaId",mid}};
 var r=await Call("POST","Repuestos",product,201,"Crear repuesto");int rid=r.GetProperty("id").GetInt32();
 await Call("POST","Repuestos",product,409,"Código de repuesto único");
 foreach(var entry in new (string,object)[]{("codigo",""),("nombre",""),("precio",0m),("precio",1.234m),("cantidad",-1),("marcaId",99999)}){
 var data=new Dictionary<string,object>(product);data[entry.Item1]=entry.Item2;
 await Call("POST","Repuestos",data,400,$"Validar repuesto: {entry.Item1}={entry.Item2}");}
 await Call("POST","Ventas",new{clienteId=cid,detalles=Array.Empty<object>()},400,"Venta requiere detalles");
 await Call("POST","Ventas",new{clienteId=99999,detalles=new[]{new{repuestoId=rid,cantidad=1}}},400,"Cliente debe existir");
 await Call("POST","Ventas",new{clienteId=cid,detalles=new[]{new{repuestoId=rid,cantidad=11}}},409,"Rechazar stock insuficiente");
 await Call("POST","Ventas",new{clienteId=cid,detalles=new[]{new{repuestoId=rid,cantidad=2},new{repuestoId=99999,cantidad=1}}},400,"Revertir venta si una línea no existe");
 var stock=await Call("GET",$"Repuestos/{rid}",null,200,"Consultar stock tras fallo");Check(stock.GetProperty("cantidad").GetInt32()==10,"Fallo no descuenta existencias");
 var all=await Call("GET","Ventas",null,200,"Consultar ventas tras fallo");Check(all.GetArrayLength()==0,"Fallo no guarda factura parcial");
 var v=await Call("POST","Ventas",new{clienteId=cid,detalles=new[]{new{repuestoId=rid,cantidad=2},new{repuestoId=rid,cantidad=1}}},201,"Registrar venta con líneas repetidas");int vid=v.GetProperty("id").GetInt32();
 Check(v.GetProperty("total").GetDecimal()==1351.50m,"Total usa el precio del servidor y suma cantidades");
 stock=await Call("GET",$"Repuestos/{rid}",null,200,"Consultar inventario vendido");Check(stock.GetProperty("cantidad").GetInt32()==7,"Venta descuenta 3 unidades");
 await Call("DELETE",$"Marcas/{mid}",null,400,"Proteger marca relacionada");
 await Call("DELETE",$"Clientes/{cid}",null,409,"Proteger cliente con ventas");
 await Call("DELETE",$"Repuestos/{rid}",null,409,"Proteger repuesto facturado");
 await Call("PUT",$"Clientes/{cid}",new{id=cid,nombre="Ana editada",documento="DOC-EDIT",telefono="8095550100",direccion="Otra dirección"},204,"Editar cliente");
 var edit=new Dictionary<string,object>(product);edit["id"]=rid;edit["precio"]=999m;edit["cantidad"]=7;
 await Call("PUT",$"Repuestos/{rid}",edit,204,"Editar precio actual");
 v=await Call("GET",$"Ventas/{vid}",null,200,"Consultar factura histórica");
 Check(v.GetProperty("clienteNombre").GetString()=="Ana Pérez"&&v.GetProperty("detalles")[0].GetProperty("precio").GetDecimal()==450.50m,"Factura conserva cliente y precio originales");
 await Call("GET","Clientes/99999",null,404,"Registro inexistente");
 var sinVenta=await Call("POST","Clientes",new{nombre="Temporal",documento="TMP",telefono="8095550200",direccion="Centro"},201,"Crear cliente temporal");
 await Call("DELETE",$"Clientes/{sinVenta.GetProperty("id").GetInt32()}",null,204,"Eliminar cliente sin ventas");
 var persona=(Repuestos.Domain.Core.Persona)new Cliente("Ana","DOC","8095550100","Centro");Check(persona.ObtenerIdentificacion()=="Ana (DOC)","Polimorfismo de Persona");
 var venta=new Venta();Check(venta.CalcularTotal()==venta.CalcularTotal(venta.Detalles),"Sobrecargas de CalcularTotal");
 Console.WriteLine($"RESULTADO: {checks} comprobaciones correctas.");
}finally{await app.StopAsync();await app.DisposeAsync();http.Dispose();File.Delete(file);}

public class TestDataContext(DbContextOptions<DataContext> options):DataContext(options){
 protected override void OnModelCreating(ModelBuilder model){base.OnModelCreating(model);
  // SQLite no genera rowversion. SQL Server conserva su configuración real.
  model.Entity<Repuesto>().Property<byte[]>("Version").IsConcurrencyToken(false).ValueGeneratedNever().HasDefaultValue(new byte[]{1});
 }
}
