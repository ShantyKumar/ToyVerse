//using ToyVerse.Api.Middleware;
//using ToyVerse.Business.Extensions;

//var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddControllers();
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

//builder.Services.RegisterRepositories();
//builder.Services.RegisterServices();

//var app = builder.Build();

//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

//app.MapGet("/", () => Results.Redirect("/swagger"));

//app.UseExceptionMiddleware();
//app.UseHttpsRedirection();
//app.UseAuthorization();

//app.MapControllers();
//app.Run();



using ToyVerse.Api.Middleware;
using ToyVerse.Business.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.RegisterRepositories();
builder.Services.RegisterServices();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/", () => Results.Redirect("/swagger"))
   .ExcludeFromDescription();

app.UseExceptionMiddleware();
app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();
app.Run();
