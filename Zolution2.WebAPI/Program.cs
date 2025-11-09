namespace Zolution2.WebAPI
{
    using Microsoft.AspNetCore.Authentication.JwtBearer;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.IdentityModel.Tokens;
    using System.Text;
    using Zolution2.Application;
    using Zolution2.Domain;
    using Zolution2.Infrastructure;
    using Zolution2.Infrastructure.Persistence;

    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddInfrastructureServices(builder.Configuration);
            builder.Services.AddApplicationServices();
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer(); // Important for Swashbuckle
            builder.Services.AddSwaggerGen(); // Registers the Swagger generator
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                // Optional: Configure password requirements if needed
                // options.Password.RequireDigit = false; 
                // options.Password.RequireLowercase = false;
                // options.Password.RequireUppercase = false;
            }).AddEntityFrameworkStores<YuvalEducationprodContext>().AddDefaultTokenProviders();

            var jwtSecret = builder.Configuration["Jwt:Secret"] ?? throw new InvalidOperationException("JWT Secret is not configured.");
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret));
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                // Guiding Question: What settings do we need to set to 'true' 
                // and how do we provide the 'securityKey' we created above?
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    // 1. Validate the token's signing key
                    // 2. Set the key we expect to see
                    // 3. We can set these to false for now, as we only need the key validation
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = securityKey,
                    ValidateIssuer = false, // We won't check the server issuing the token
                    ValidateAudience = false, // We won't check who the token is for
                                              // 4. Check that the token hasn't expired
                    ValidateLifetime = true,
                };
            });

            var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";
            builder.Services.AddCors(options =>
            {
                options.AddPolicy(name: MyAllowSpecificOrigins,
                    policy =>
                    {
                        // IMPORTANT: Use the exact URL/Port of your Blazor client (e.g., https://localhost:7152)
                        policy.WithOrigins("https://localhost:7152")
                            .AllowAnyHeader()
                            .AllowAnyMethod();
                    });
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseCors(MyAllowSpecificOrigins);
            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();
            app.Run();
        }
    }
}
