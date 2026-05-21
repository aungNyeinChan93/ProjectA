using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ProjectA.Domain.Entity
{
    public class Permission
    {
        [Key]
        public int PermissionId { get; set; }

        public string Name { get; set; } = string.Empty;

        public List<RolePermission>? RolePermissions { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

    }
}
