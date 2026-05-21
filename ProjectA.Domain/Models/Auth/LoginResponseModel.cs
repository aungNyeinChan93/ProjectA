using ProjectA.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectA.Domain.Models.Auth
{
    public class LoginResponseModel
    {
        public string Name { get; set; }

        public string Email { get; set; }

        public string Role { get; set; }

        public string AccessToken { get; set; }
    }
}
