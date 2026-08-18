using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SRMS.Data.Entities.Identity;
using SRMS.Data.Helpers;
using SRMS.Infrustructure.Context;
using System.Text;

namespace SRMS.Infrustructure
{
    public static class ServiceRegisteration
    {
        public static IServiceCollection AddServiceRegisteration(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddIdentity<User, Role>(option =>
            {
                // Password settings.
                option.Password.RequireDigit = true;
                option.Password.RequireLowercase = true;
                option.Password.RequireNonAlphanumeric = true;
                option.Password.RequireUppercase = true;
                option.Password.RequiredLength = 6;
                option.Password.RequiredUniqueChars = 1;

                // Lockout settings.
                option.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                option.Lockout.MaxFailedAccessAttempts = 5;
                option.Lockout.AllowedForNewUsers = true;

                // User settings.
                option.User.AllowedUserNameCharacters =
                "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
                option.User.RequireUniqueEmail = true;
                option.SignIn.RequireConfirmedEmail = false;

            }).AddEntityFrameworkStores<SRMSDbContext>().AddDefaultTokenProviders();


         
            //JWT Authentication
            var jwtSettings = new JwtSettings();
            //var emailSettings = new EmailSettings();
            configuration.GetSection(nameof(jwtSettings)).Bind(jwtSettings);
            //configuration.GetSection(nameof(emailSettings)).Bind(emailSettings);
            // Add JWT Authentication

          

      

           
            services.AddSingleton(jwtSettings);
            //services.AddSingleton(emailSettings);

            services.AddAuthentication(x =>
            {

                x.DefaultAuthenticateScheme = "Bearer";
                x.DefaultChallengeScheme = "Bearer";
            })
           .AddJwtBearer(x =>
           {
               x.RequireHttpsMetadata = false;
               x.SaveToken = true;
               x.TokenValidationParameters = new TokenValidationParameters
               {
                   ValidateIssuer = jwtSettings.ValidateIssuer,
                   ValidIssuers = new[] { jwtSettings.Issuer },
                   ValidateIssuerSigningKey = jwtSettings.ValidateIssuerSigningKey,
                   IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtSettings.Secret)),
                   ValidAudience = jwtSettings.Audience,
                   ValidateAudience = jwtSettings.ValidateAudience,
                   ValidateLifetime = jwtSettings.ValidateLifeTime,
               };



               // ✨✨ إضافة هذا الجزء لدعم SignalR ✨✨

               x.Events = new Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerEvents
               {
                   OnMessageReceived = context =>
                   {
                       var accessToken = context.Request.Query["access_token"];
                       var path = context.HttpContext.Request.Path;

                       // إذا كان الطلب لـ SignalR Hub، نأخذ الـ Token من Query String
                       if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs"))
                       {
                           context.Token = accessToken;
                       }
                       return Task.CompletedTask;
                   }
               };
           });


            ////Swagger Gn
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "Smart Restaurant Management System", Version = "v1" });
                c.EnableAnnotations();

                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "JWT Authorization header using the Bearer scheme (Example: 'Bearer 12345abcdef')",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer"
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                 {
                         {
                             new OpenApiSecurityScheme
                             {
                                 Reference = new OpenApiReference
                                 {
                                     Type = ReferenceType.SecurityScheme,
                                     Id =  "Bearer"
                                 }
                             },
                             Array.Empty<string>()
                         }
                });

            });

            services.AddMvc();

            //services.AddAuthorization(option =>
            //{
            //    option.AddPolicy("CreateAccount", policy =>
            //    {
            //        policy.RequireClaim("Create Account", "True");
            //    });
            //    option.AddPolicy("DeleteAccount", policy =>
            //    {
            //        policy.RequireClaim("Delete Account", "True");
            //    });
            //    option.AddPolicy("EditAccount", policy =>
            //    {
            //        policy.RequireClaim("Edit Account", "True");
            //    });
            //});

            //// services add the group Authrization 
            //var permissionGroup = PermissionGroups.permissionGroup;

            //services.AddAuthorization(options =>
            //{
            //    foreach (var group in permissionGroup)
            //    {
            //        var groupName = group.Key;
            //        var permissions = group.Value;

            //        foreach (var p in permissions)
            //        {
            //            var policyName = $"{groupName}.{p}";

            //            options.AddPolicy(policyName, policy =>
            //            {
            //                policy.RequireClaim(policyName, "True");
            //            }
            //            );
            //        }
            //    }

            //}
            //    );

            //    services.AddAuthorization(option =>
            //{
            //    option.AddPolicy("CreateStudent", policy =>
            //    {
            //        policy.RequireClaim("Create Student", "True");
            //    });
            //    option.AddPolicy("DeleteStudent", policy =>
            //    {
            //        policy.RequireClaim("Delete Student", "True");
            //    });
            //    option.AddPolicy("EditStudent", policy =>
            //    {
            //        policy.RequireClaim("Edit Student", "True");
            //    });




            return services;
        }
    }
}







