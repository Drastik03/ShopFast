using FluentResults.Extensions.AspNetCore;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using ShopFast.Api.Extensions.Swagger;
using ShopFast.Api.Middlewares;
using ShopFast.Api.Utils;
using ShopFast.Application;
using ShopFast.Identity;
using ShopFast.Infrastructure;
using ShopFast.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers().AddNewtonsoftJson();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
//Swagger Extension services
builder.Services.AddSwaggerGenService();


//Servicios de persistencia
AspNetCoreResult.Setup(config => config.DefaultProfile = new ResponseControllerExtension());

builder.Services.AddPersistenceServices(builder.Configuration);
builder.Services.AddOutputCache(opt =>
{
    opt.DefaultExpirationTimeSpan = TimeSpan.FromSeconds(120);
});
//Servicios de identidad
builder.Services.AddIdentityServices(builder.Configuration);
//Servicios de aplicacion
builder.Services.AddApplicationServices(builder.Configuration);
//iNFRASTRUCTURE SERVICES
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddMvc().AddNewtonsoftJson();

//Cors
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {

        builder.WithOrigins("http://localhost:4200")
                      .AllowAnyHeader()
                      .AllowAnyMethod()
                        .AllowCredentials();

    });
});
var app = builder.Build();
await app.SeedIdentityDataAsync();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "ShopFast API V1");
        options.RoutePrefix = string.Empty;
        options.DocumentTitle = "ShopFast API";
        var personalization = Convert.ToBoolean(builder.Configuration["CustomSwaggerUI:Personalised"]);
        if (personalization)
        {
            options.HeadContent = builder.Configuration["CustomSwaggerUI:HeaderImg"];
            options.InjectStylesheet(builder.Configuration["CustomSwaggerUI:PathCss"]);
        }
    });
}



app.UseResponseErrorMiddleware();
app.UseCors("AllowAll");
app.UseOutputCache();
//app.UseHttpsRedirection();                  

app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
