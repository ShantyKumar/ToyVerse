using ToyVerse.Api.Middleware;
using ToyVerse.Business.Extensions;
using ToyVerse.Business.Helpers;

var builder = WebApplication.CreateBuilder(args);

// -------------------- Controllers & Swagger --------------------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// -------------------- Cloudinary Configuration --------------------
builder.Services.Configure<CloudinarySettings>(
    builder.Configuration.GetSection("CloudinarySettings"));


// -------------------- Dependency Injection --------------------
builder.Services.RegisterRepositories();
builder.Services.RegisterServices();

var app = builder.Build();

// -------------------- Middleware Pipeline --------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Root redirect (Swagger only, not shown in Swagger docs)
app.MapGet("/", () => Results.Redirect("/swagger"))
   .ExcludeFromDescription();

// Custom exception middleware
app.UseExceptionMiddleware();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
