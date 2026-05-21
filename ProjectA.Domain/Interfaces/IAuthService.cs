using ProjectA.Domain.Entity;
using ProjectA.Domain.Models.Auth;
using ProjectA.Domain.Models.HelperModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectA.Domain.Interfaces
{
    public interface IAuthService
    {
        Task<ResultModel<RegisterResponseModel>> RegisterAsync(RegisterRequestModel request);

        Task<ResultModel<LoginResponseModel>> LoginAsync(LoginRequestModel request);

        Task<string> GenerateAccesstoken(AppUser user,string role);
    }
}
