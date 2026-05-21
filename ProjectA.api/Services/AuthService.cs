using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ProjectA.Database.Data;
using ProjectA.Domain.Dtos;
using ProjectA.Domain.Entity;
using ProjectA.Domain.Interfaces;
using ProjectA.Domain.Models.Auth;
using ProjectA.Domain.Models.HelperModels;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ProjectA.Database.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;

        private readonly IConfiguration _configuration;

        public AuthService(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<ResultModel<LoginResponseModel>> LoginAsync(LoginRequestModel request)
        {
            var responseModel = new ResultModel<LoginResponseModel>();

            if(request is null)
            {
                responseModel = ResultModel<LoginResponseModel>.ValidationError(400,"Request Body is invalid");
                goto skip;
            }


            var user = await _context.AppUsers.AsNoTracking()
                .FirstOrDefaultAsync(u=>u.Email == request.Email);

            if (user is null)
            {
                responseModel = ResultModel<LoginResponseModel>.ValidationError(400, "user not foun!");
                goto skip;
            }

            var checkPassword = new PasswordHasher<AppUser>().VerifyHashedPassword(user,user.Password,request.Password);

            if (checkPassword == PasswordVerificationResult.Failed)
            {
                responseModel = ResultModel<LoginResponseModel>.ValidationError(400, "Credential is invalid!");
                goto skip;
            }
            var role = await _context.Roles.AsNoTracking()
                .Where(r => r.RoleId == user.RoleId)
                .Select(x => x.RoleName)
                .FirstOrDefaultAsync();

            if (role is null)
            {
                responseModel = ResultModel<LoginResponseModel>.ValidationError(500, "role not found!");
                goto skip;
            }

            var token = await this.GenerateAccesstoken(user,role);

            if (string.IsNullOrEmpty(token))
            {
                responseModel = ResultModel<LoginResponseModel>.SystemError(500, "Token is invalid!");
                goto skip;
            }

            var data = new LoginResponseModel
            {
                Name = user.Name,
                Email = user.Email,
                Role =role,
                AccessToken= token
            };

            responseModel = ResultModel<LoginResponseModel>.Success(data,200,"Login Success!");

        skip:
            return responseModel;
        }

        public async Task<ResultModel<RegisterResponseModel>> RegisterAsync(RegisterRequestModel request)
        {
            var responseModel = new ResultModel<RegisterResponseModel>();

            if (request is null)
            {
                responseModel = ResultModel<RegisterResponseModel>.ValidationError(400, "Request Body is invalid");
                goto skip;
            }

            var isExistUser = await _context.AppUsers.AsNoTracking()
                .AnyAsync(u=>u.Email == request.Email);

            if (isExistUser)
            {
                responseModel = ResultModel<RegisterResponseModel>.ValidationError(400, "Email is already exist!");
                goto skip;
            }

            var newUser = new AppUser
            {
                Name = request.Name,
                Email = request.Email,
                Password = request.Password,
                RoleId = request.RoleId,
            };

            if (newUser is null)
            {
                responseModel = ResultModel<RegisterResponseModel>.SystemError(500, "An unexpected error occurred");
                goto skip;
            }

            var hashPassword = new PasswordHasher<AppUser>().HashPassword(newUser, newUser.Password);

            if (string.IsNullOrEmpty(hashPassword))
            {
                responseModel = ResultModel<RegisterResponseModel>.SystemError(500, "Password hashing Fail");
                goto skip;
            }


            newUser.Password = hashPassword;
            await _context.AppUsers.AddAsync(newUser);

            var result = await _context.SaveChangesAsync();
            if (result <=0)
            {
                responseModel = ResultModel<RegisterResponseModel>.SystemError(500,"Register Fail");
                goto skip;
            }

            var role = await _context.Roles.AsNoTracking()
                .Where(r => r.RoleId == newUser.RoleId)
                .Select(r => r.RoleName)
                .FirstOrDefaultAsync();

            if (role is null  || string.IsNullOrEmpty(role))
            {
                responseModel = ResultModel<RegisterResponseModel>.ValidationError(400, "role is invalid");
                goto skip;
            }

            var data = new RegisterResponseModel
            {
                Name = newUser.Name,
                Email = newUser.Email,
                Role = role
            };

            responseModel = ResultModel<RegisterResponseModel>.Success(data,200,"Register Success!");

        skip:
            return responseModel;
        }

        public async Task<string> GenerateAccesstoken(AppUser user,string role)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier,user.AppUserId.ToString()),
                new Claim(ClaimTypes.Email , user.Email),
                new Claim(ClaimTypes.Role , role)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration.GetValue<string>("JWT:SECRET")!));

            var credential = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

            var permissions = await(from rp in _context.RolesPermissions
                              join p in _context.Permissions
                              on rp.PermissionId equals p.PermissionId
                              where rp.RoleId == user.RoleId
                              select p.Name).ToListAsync();

            if (permissions is not null || permissions!.Count >=1)
            {
                foreach (var permission in permissions)
                {
                    claims.Add(new Claim("permission",permission));
                }
            }

            var tokenDescriptior = new JwtSecurityToken(
                    claims:claims,
                    expires:DateTime.Now.AddDays(1),
                    signingCredentials:credential
                );

            var token = new JwtSecurityTokenHandler().WriteToken(tokenDescriptior);
            return token;

        }
    }
}
