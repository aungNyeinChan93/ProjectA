using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ProjectA.Domain.Entity
{
    public class Role
    {
        [Key]
        public int RoleId { get; set; }

        [Required]
        public string RoleName { get; set; } = string.Empty;

        public List<AppUser>? Users { get; set; }

        public List<RolePermission>? RolePermissions { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
