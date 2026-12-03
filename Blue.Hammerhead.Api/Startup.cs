using Blue.Hammerhead.Api.Security;
using Blue.Hammerhead.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Blue.Hammerhead.Api
{
    public class Startup
    {
        public IConfiguration Configuration { get; }

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            string authority = Configuration["Auth0:Authority"]
                ?? throw new ArgumentNullException("Auth0:Authority");

            string audience = Configuration["Auth0:Audience"]
                ?? throw new ArgumentNullException("Auth0:Audience");

            services.AddDbContext<StoreContext>(options =>
                options.UseSqlServer(
                    Configuration.GetConnectionString("StoreConnection"),
                    b => b.MigrationsAssembly("Blue.Hammerhead.Api")
                          .EnableRetryOnFailure()
                ));

            services.AddCors(options =>
            {
                options.AddDefaultPolicy(builder =>
                {
                    builder.WithOrigins(
                        "http://localhost:3000",
                        "https://project-blue-hammerhead-web-dyaycmbpcxcgekev.swedencentral-01.azurewebsites.net"
                    )
                    .AllowAnyHeader()
                    .AllowAnyMethod();
                });
            });

            services.AddControllers();

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme =
                    JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme =
                    JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.Authority = authority;
                options.Audience = audience;
            });

            services.AddAuthorization(options =>
            {
                options.AddPolicy(
                    "delete:catalog",
                    policy => policy.RequireAuthenticatedUser()
                                    .RequireClaim("scope", "delete:catalog")
                );
            });

            services.AddSingleton<IAuthorizationHandler, HasScopeHandler>();

            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();
        }

        public void Configure(
            IApplicationBuilder app,
            IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();

                app.UseSwagger();

                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint(
                        "/swagger/v1/swagger.json",
                        "Blue.Hammerhead.Api v1"
                    );
                });
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseCors();

            app.UseAuthentication();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}