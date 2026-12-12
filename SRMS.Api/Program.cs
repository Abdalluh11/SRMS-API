

//  C: \Users\Abdul\Projects\Project\

using Autofac;
using Autofac.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.EntityFrameworkCore;
using SRMS.Api;
using SRMS.Core;
using SRMS.Core.Features.Authorization;
using SRMS.Core.Features.Authorization.Queries.Handlers;
using SRMS.Core.MiddleWare;
using SRMS.Data.Entities.Identity;


using SRMS.Infrustructure;
using SRMS.Infrustructure.Context;
using SRMS.Infrustructure.Seeder;

//using SRMS.Infrustructure.Seeder;
using SRMS.Service;
using System.Globalization;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add connection to sql server
builder.Services.AddDbContext<SRMSDbContext>(options =>
   options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


var configuration = builder.Configuration;




builder.Services.AddSwaggerGen();
//builder.Services.AddSignalR();
// Add CORS
var configuredCorsOrigins = configuration["CORS_ORIGINS"]?.Split(",", StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
var corsOrigins = configuredCorsOrigins is { Length: > 0 }
    ? configuredCorsOrigins
    : new[] { "http://localhost:4200" };
//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowAll", policy =>
//    {
//        policy
//        .AllowAnyOrigin()
//            .AllowAnyMethod()
//            .AllowAnyHeader();
//    });
//});

builder.Services.AddCors(options =>
{
    options.AddPolicy("Angular", policy =>
    {
        policy
            .WithOrigins(corsOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

#region Dependency Injections

builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());

// Call ConfigureContainer on the Host sub property 
builder.Host.ConfigureContainer<ContainerBuilder>(builder =>
{
    // ====================== Infrastrucure ==========================
    builder.RegisterModule(new SRMS.Infrustructure.MainModule());
    // ====================== Infrastrucure ==========================
    builder.RegisterModule(new SRMS.Service.MainModule());
});

builder.Services.AddServiceRegisteration(builder.Configuration).AddApiDependencies()
//.AddServiceDependencies()
.AddCoreDependencies();
//.AddInfrustructureDependencies();
#endregion


#region Localization
builder.Services.AddControllersWithViews();
builder.Services.AddLocalization(opt =>
{
    opt.ResourcesPath = "";
});

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture("en-US");
    List<CultureInfo> supportedCultures = new List<CultureInfo>
    {
            new("en-US"),
            new("de-DE"),
            new("fr-FR"),
            new("ar-EG")
    };
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
});


#endregion



builder.Services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();
builder.Services.AddTransient<IUrlHelper>(x =>
{
    var actionContext = x.GetRequiredService<IActionContextAccessor>().ActionContext;
    var factory = x.GetRequiredService<IUrlHelperFactory>();
    return factory.GetUrlHelper(actionContext!);
});

//builder.Services.AddTransient<AuthFilter>();
// Add services to the container.

builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApiDocument();
builder.Services.AddControllers();
builder.Services.AddAuthorization();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

#region AllowCORS
//var CORS = "_cors";
//builder.Services.AddCors(options =>
//{
//    options.AddPolicy(name: CORS,
//                      policy =>
//                      {
//                          policy.AllowAnyHeader();
//                          policy.AllowAnyMethod();
//                          policy.AllowAnyOrigin();
//                      });
//});
#endregion

// Add SignalR
builder.Services.AddSignalR();

// Authorization
builder.Services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
builder.Services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();


var app = builder.Build();
app.UseStaticFiles();
app.UseCors("Angular");
//app.UseCors(x =>
//  x.AllowAnyOrigin()
//   .AllowAnyHeader()
//   .AllowAnyMethod()
//);

using (var scope = app.Services.CreateScope())
{
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<Role>>();
    var context = scope.ServiceProvider.GetRequiredService<SRMSDbContext>();
    //await RoleSeeder.SeedAsync(roleManager);
    await UserSeeder.SeedAsync(roleManager ,userManager, context);

}



// Configure the HTTP request pipelin
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "My Api v1");
    });
    app.MapControllers();
}


app.UseMiddleware<ErrorHandlerMiddleware>();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseStaticFiles();

app.MapHub<SRMS.Api.AppHub.KitchenHub>("/hubs/kitchen");
app.UseCors();
app.Run();
