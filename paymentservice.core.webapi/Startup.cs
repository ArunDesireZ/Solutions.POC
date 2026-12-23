using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using System.Reflection;
using System.IO;
using Microsoft.OpenApi.Models;
using PaymentService.Core.WebAPI.Middleware;
using PaymentService.Core.WebAPI.Middleware.Swashbuckle;
using Swashbuckle.AspNetCore.SwaggerUI;
using PaymentService.Core.WebAPI.Infrastructure.Swagger;
using AspNet.Security.OAuth.Validation;

namespace PaymentService.Core.WebAPI
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;

            //var builder = new ConfigurationBuilder().AddJsonFile("appSettings.json");
            //Configuration = builder.Build();
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            //services.AddOptions();

            ////Configure Option using Extensions method  
            ////services.Configure<ConnectionString>(Configuration.GetSection("ConnectionStrings"));

            services.AddSingleton<IConfiguration>(Configuration);

            services.AddMvc(options =>
            {
                //options.Filters.Add(new ProducesAttribute("application/xml")); default response format for the entire application. 
                //options.RespectBrowserAcceptHeader = true; // false by default
                //options.InputFormatters.Insert(0,new XDocumentInputFormatter());
            });
              //.SetCompatibilityVersion(CompatibilityVersion.Version_3_0)
              //.AddXmlSerializerFormatters()
              //.AddXmlDataContractSerializerFormatters();

            services.AddControllers();

            services.AddSwaggerDocumentation(Configuration);           
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                //endpoints.MapAreaControllerRoute(
                //    "admin",
                //    "admin",
                //    "Admin/{controller=Home}/{action=Index}/{id?}");
                //endpoints.MapControllerRoute(
                //    "default", "{controller=Home}/{action=Index}/{id?}");

                //endpoints.MapAreaControllerRoute(
                //    name: "areas", "areas",
                //    pattern: "{area:exists}/{controller=Default}/{action=Index}/{id?}");
            });

            app.UseAuthentication();

            app.UseSwaggerDocumentation(Configuration);
        }
  
    }
}
