using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Identity.Web;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using ReportService.API.Service;
using ReportService.Application.Handlers;
using ReportService.Application.Handlers.Subscription;
using ReportService.Core.Repositories;
using ReportService.Core.Repository;
using ReportService.Core.Repository.Base;
using ReportService.Infrastructure.DBContext;
using ReportService.Infrastructure.Helper;
using ReportService.Infrastructure.Repositories;
using ReportService.Infrastructure.Repositories.Subscription;
using System.Reflection;
using System.Text;

namespace ReportService.API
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
            Dictionary<string, string> myConfiguration = new Dictionary<string, string>
                {
                    {"AzureAd:Instance",Environment.GetEnvironmentVariable("AZUREAD_INSTANCE")},
                    {"AzureAd:Domain",Environment.GetEnvironmentVariable("AZUREAD_DOMAIN")},
                    {"AzureAd:clientId", Environment.GetEnvironmentVariable("AZUREAD_CID")},
                    {"AzureAd:TenantId", Environment.GetEnvironmentVariable("AZUREAD_TID")},
                    {"AzureAd:audience",Environment.GetEnvironmentVariable("AZUREAD_AUD")},
                };
            IConfiguration configurationENV = new ConfigurationBuilder().AddInMemoryCollection(myConfiguration).Build();
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
             .AddMicrosoftIdentityWebApi(configurationENV.GetSection("AzureAd"));
            //.AddMicrosoftIdentityWebApi(Configuration.GetSection("AzureAd"));
            // services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            //.AddJwtBearer(options =>
            //{
            //    options.TokenValidationParameters = new TokenValidationParameters
            //    {
            //        ValidateIssuer = true,
            //        ValidateAudience = true,
            //        ValidateLifetime = true,
            //        ValidateIssuerSigningKey = true,
            //        ValidIssuer = Configuration["Jwt:Issuer"],
            //        ValidAudience = Configuration["Jwt:Audience"],
            //        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration["Jwt:Key"]))
            //    };
            //});
            services.AddControllers();
            var dbName = Environment.GetEnvironmentVariable("Asset_DB_NAME");
            var dbPassword = Environment.GetEnvironmentVariable("DB_SA_PASSWORD");
            var dbHost = Environment.GetEnvironmentVariable("DB_HOST");
            var dbUserName = Environment.GetEnvironmentVariable("DB_LOGIN_USERNAME");
            var connectionString = $"Data Source={dbHost};Initial Catalog={dbName};User ID={dbUserName};Password={dbPassword}";
            //var connectionString = Configuration.GetConnectionString("AssetDB");
            services.AddDbContext<dbContext>(
              o => o.UseSqlServer(connectionString), ServiceLifetime.Transient);
            
            services.AddControllers();

            services.AddCors();
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "Subscription.API", Version = "v1" });
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    In = ParameterLocation.Header,
                    Description = "Please enter a valid token",
                    Name = "www.Authorization",
                    Type = SecuritySchemeType.Http,
                    BearerFormat = "JWT",
                    Scheme = "Bearer"
                });
                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type=ReferenceType.SecurityScheme,
                                Id="Bearer"
                            }
                        },
                        new string[]{}
                    }
                });
            });
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddMediatR(typeof(SubscriptionRepo).GetTypeInfo().Assembly);

            services.AddTransient<ISubscriptionRepository,SubscriptionRepo>();

            services.AddMediatR(typeof(TransationRpository).GetTypeInfo().Assembly);

            services.AddTransient<ITransationRepository, TransationRpository>();
            services.AddMediatR(typeof(SubscriptionHandler).GetTypeInfo().Assembly);
            services.AddMediatR(typeof(GetChargingSessionHandler).GetTypeInfo().Assembly);
            services.AddTransient<IChargerSessionRepository, ChargingSessionRepository>();
            services.AddMediatR(typeof(GetChargingSessionlenghtHandler).GetTypeInfo().Assembly);
            services.AddTransient<IChargerSessionLenghtRepository, ChargingSessionLenghtRepository>();
            services.AddMediatR(typeof(GetUpcomingSessionByLocationIDHandler).GetTypeInfo().Assembly);
            services.AddTransient<IUpcomingSessionByLocationIDRepository,UpcomingSessionByLocationIDRepository>();

            services.AddTransient<IMTCoSavedEnergyRepository, MTCoSavedEnergyRepository>();
            services.AddMediatR(typeof(GetEnergyByLocationIDHandler).GetTypeInfo().Assembly);
            services.AddTransient<IEnergyByLocationIDRepository, EnergyByLocationIDRepository>();
            services.AddMediatR(typeof(GetMilesAddedByLocationHandler).GetTypeInfo().Assembly);
            services.AddTransient<IMilesAddedByLocationQueryRepository, MilesAddedByLocationRepository>();
            services.AddHealthChecks()
                .AddCheck<ReportHealthCheck>("example_health_check");

            services.AddScoped<TokenBase>();
        }
        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            //if (env.IsDevelopment())
            //{
            app.UseDeveloperExceptionPage();
            app.UseSwagger();
            app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "SUBSCRIPTION.API v1"));
            //}
            //db.Database.EnsureCreated();
             app.UseHttpsRedirection();

            app.UseCors(buider =>
            {
                buider
                .AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader();
            });

            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapHealthChecks("/health", new HealthCheckOptions()
                {
                    ResultStatusCodes =
                    {
                        [HealthStatus.Healthy] = StatusCodes.Status200OK,
                        [HealthStatus.Degraded] = StatusCodes.Status200OK,
                        [HealthStatus.Unhealthy] = StatusCodes.Status503ServiceUnavailable
                    }
                });
            });
        }
    }
}
