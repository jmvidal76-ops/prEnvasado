using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using MSM_EnvasadoAPI.Services.ParosPerdidas;
using MSM_EnvasadoAPI.Services.Turnos;
using MSM_EnvasadoAPI.Services.Arranques;
using Newtonsoft.Json.Serialization;
using System;
using System.IO;
using System.Reflection;
using MSM_EnvasadoAPI.Services.General;
using MSM_EnvasadoAPI.Services.Cambios;
using MSM_EnvasadoAPI.Services.Produccion;
using MSM_EnvasadoAPI.Services.AccionCorrectivaTurno;
using MSM_EnvasadoAPI.Services.Mermas;
using MSM_EnvasadoAPI.Services.Planificador;
using MSM_EnvasadoAPI.Services.Lotes;
using MSM_EnvasadoAPI.Services.Productos;
using MSM_EnvasadoAPI.Services.PropiedadesMMPP;
using MSM_EnvasadoAPI.Services.Smile;
using MSM_EnvasadoAPI.Services.NoConformidad;
using MSM_EnvasadoAPI.Services.Envasado;

namespace MSM_EnvasadoApi
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            //Enable CORS
            services.AddCors(c =>
            {
                c.AddPolicy("AllowOrigin", options => options.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
            });

            //JSON Serializer
            services.AddControllersWithViews().AddNewtonsoftJson(options =>
            options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore)
                .AddNewtonsoftJson(options => options.SerializerSettings.ContractResolver
                = new DefaultContractResolver());

            //Implementación de interfaces
            ImplementarInterfaces(services);

            services.AddSwaggerGen();

            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Documentación Llamadas API",
                    Version = "v1"
                });

                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                c.IncludeXmlComments(xmlPath);
            });


            services.AddControllers();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            app.UseCors(options => options.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });

            app.UseSwagger(c=> {
               
                c.RouteTemplate = "swagger/{documentName}/swagger.json";
            });

            app.UseSwaggerUI(c =>
            {
                c.RoutePrefix = "help";
                c.SwaggerEndpoint("../swagger/v1/swagger.json", "MSM_EnvasadoApi");
            });



        }

        private static void ImplementarInterfaces(IServiceCollection services)
        {
            services.AddSingleton<ITurnosService, TurnosService>();
            services.AddSingleton<IParosPerdidasService, ParosPerdidasService>();
            services.AddSingleton<IArranquesService, ArranquesService>();
            services.AddSingleton<ICambiosService, CambiosService>();
            services.AddSingleton<IProduccionService, ProduccionService>();
            services.AddSingleton<IProductosService, ProductosService>();
            services.AddSingleton<IGeneralService, GeneralService>();
            services.AddSingleton<IAccionCorrectivaTurnoService, AccionCorrectivaTurnoService>();
            services.AddSingleton<IMermasService, MermasService>();
            services.AddSingleton<IPlanificadorService, PlanificadorService>();
            services.AddSingleton<ILotesService, LotesService>();
            services.AddSingleton<IPropiedadesMMPPService, PropiedadesMMPPService>();
            services.AddSingleton<ISmileService, SmileService>();
            services.AddSingleton<INoConformidadService, NoConformidadService>();
            services.AddSingleton<IEnvasadoService,EnvasadoService>();
        }
    }
}
