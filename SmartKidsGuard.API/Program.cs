using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SmartKidsGuard.API.Error;
using SmartKidsGuard.API.Extensions;
using SmartKidsGuard.API.Hubs;
using SmartKidsGuard.API.Mideelwares;
using SmartKidsGuard.Repository.Data;
using System.Text;

namespace SmartKidsGuard.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            if (FirebaseApp.DefaultInstance == null)
            {
                FirebaseApp.Create(new AppOptions()
                {
                    Credential = GoogleCredential.FromFile("firebase.json"),
                    ProjectId = "smart-kids-guard"
                });
            }
            // Add services to the container.

            builder.Services.AddDbContext<AppDbContext>(options =>
            {
                options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"), x =>
                                    x.MigrationsHistoryTable("__EFMigrationsHistory", "dbo"));
            });

            ApplicationServicesExtension.AddApplicationSevices(builder.Services);

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("admin", new OpenApiInfo
                {
                    Title = "Admin API",
                    Version = "v1"
                });

                c.SwaggerDoc("parent", new OpenApiInfo
                {
                    Title = "Parent API",
                    Version = "v1"
                });

                c.DocInclusionPredicate((docName, apiDesc) =>
                {
                    var groupName = apiDesc.GroupName;

                    // ?? ???? group ? ???? ?? ????
                    if (string.IsNullOrEmpty(groupName))
                        return true;

                    return groupName == docName;
                });
            });
            builder.Services.AddMemoryCache();


            builder.Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = (actionContext) =>
                {
                    var errors = actionContext.ModelState.Where(P => P.Value.Errors.Count() > 0)
                                                         .SelectMany(p => p.Value.Errors)
                                                         .Select(E => E.ErrorMessage)
                                                         .ToList();
                    var response = new ApiValidationErrorResponse() { Errors = errors };
                    return new BadRequestObjectResult(response);
                };
            });


            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = true,
                    ValidIssuer = builder.Configuration["JwtSettings:ValidIssuer"],

                    ValidateAudience = true,
                    ValidAudience = builder.Configuration["JwtSettings:ValidAudience"],

                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,

                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:SecurityKey"]))
                };
            });


            var app = builder.Build();

            using var scope = app.Services.CreateScope();
            var service = scope.ServiceProvider;
            var _dbContext = service.GetRequiredService<AppDbContext>();
            var loggerF = service.GetRequiredService<ILoggerFactory>();
            try
            {
                await _dbContext.Database.MigrateAsync();
            }
            catch (Exception ex) {
                var logger = loggerF.CreateLogger<Program>();
                logger.LogError(ex, "El Error fe el Migration");
            }


            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();

                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/admin/swagger.json", "Admin API");
                    c.SwaggerEndpoint("/swagger/parent/swagger.json", "Parent API");
                });
            }

            app.UseMiddleware<ExceptionMiddelware>();

            app.UseHttpsRedirection();

            app.UseStaticFiles();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();
            app.MapHub<LocationHub>("/hubs/location");
            app.Run();
        }
    }
}
