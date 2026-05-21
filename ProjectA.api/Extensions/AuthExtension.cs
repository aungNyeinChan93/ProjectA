using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace ProjectA.api.Extensions
{
    public static class AuthExtension 
    {
        public static IServiceCollection MapAuth(this IServiceCollection services,IConfiguration configuration)
        {
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            })
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters()
                    {
                        ValidateIssuer = false,
                        ValidateAudience = false,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(configuration.GetValue<string>("JWT:SECRET")!))
                    };
                });

            services.AddAuthorization(options =>
            {
                options.AddPolicy("test:admin", p =>
                {
                    p.RequireClaim(ClaimTypes.Role, "admin");
                });

                options.AddPolicy("DEPT:HR", p =>
                {
                    p.RequireClaim("dept", "HR");
                });
            });

            return services;
        }
    }
}
