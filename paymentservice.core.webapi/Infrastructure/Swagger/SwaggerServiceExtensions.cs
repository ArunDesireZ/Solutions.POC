using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using PaymentService.Core.WebAPI.Middleware;
using System;
using System.Text;

namespace PaymentService.Core.WebAPI.Infrastructure.Swagger
{
    /// <summary>
    /// SwaggerServiceExtensions
    /// Refrences: https://www.c-sharpcorner.com/article/authentication-authorization-using-net-core-web-api-using-jwt-token-and/
    ///            https://dotnetcorecentral.com/blog/authentication-handler-in-asp-net-core/
    /// </summary>
    public static class SwaggerServiceExtensions
    {
        public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSwaggerGen(swagger =>
            {
                // sepcify our operation filter here.  
                swagger.OperationFilter<AddRequiredHeaderParameter>();

                //This is to generate the Default UI of Swagger Documentation  
                swagger.SwaggerDoc("v1.0", new OpenApiInfo
                {
                    Version = "v1.0",
                    Title = "IDV - PaymentService",
                    Description = "PaymentService - ASP.NET Core REST API",
                    TermsOfService = new Uri("https://example.com/terms"),
                    Contact = new OpenApiContact
                    {
                        Name = "UK home Office",
                        Email = string.Empty,
                        Url = new Uri("https://twitter.com/ukhomeoffice"),
                    },
                    License = new OpenApiLicense
                    {
                        Name = "Use under LICX",
                        Url = new Uri("https://example.com/license"),
                    }
                });

                // To Enable authorization using Swagger (JWT)  
                swagger.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "JWT Authorization header using the Bearer scheme. \r\n\r\n Enter 'Bearer' [space] and then your token in the text input below.\r\n\r\nExample: \"Bearer 12345abcdef\"",
                });
                swagger.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                          new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                    Type = ReferenceType.SecurityScheme,
                                    Id = "Bearer"
                                }
                            },
                            new string[] {}
                    }
                });

                services.AddAuthentication(option =>
                {
                    option.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;

                }).AddJwtBearer(options =>
                {
                    options.RequireHttpsMetadata = false;
                    options.SaveToken = true;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = false,
                        ValidateAudience = false,
                        ValidateLifetime = false,
                        ValidateIssuerSigningKey = true,
                        //ValidIssuer = configuration.GetSection("Issuer").Value,
                        //ValidAudience = configuration["Jwt:Issuer"],
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(configuration.GetSection("SigningKey").Value)) //Configuration["JwtToken:SecretKey"]  
                    };
                });

                //services.AddSingleton<IJWTAuthenticationManager>(new JWTAuthenticationManager(configuration.GetSection("SigningKey").Value));

                //services.AddAuthentication(OAuthValidationDefaults.AuthenticationScheme)
                //.AddOAuthValidation();
            });

            return services;
        }

        public static IApplicationBuilder UseSwaggerDocumentation(this IApplicationBuilder app, IConfiguration configuration)
        {
            app.UseSwagger(c =>
            {
            });

            // Swagger Configuration in API  
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1.0/swagger.json", "PaymentService - ASP.NET Core REST API");

                c.DocumentTitle = "PaymentService - ASP.NET Core 5 REST API";
                //c.DocExpansion(DocExpansion.None);

            });

            return app;
        }
    }
}
