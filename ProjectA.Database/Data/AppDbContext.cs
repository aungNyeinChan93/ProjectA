using Microsoft.EntityFrameworkCore;
using ProjectA.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectA.Database.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<AppUser> AppUsers { get; set; }

        public DbSet<Role> Roles { get; set; }

        public DbSet<Permission> Permissions { get; set; }

        public DbSet<RolePermission> RolesPermissions { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<RolePermission>()
                .HasKey(rp=> new {rp.RoleId,rp.PermissionId});
            modelBuilder.Entity<RolePermission>()
                .HasOne(r => r.Role)
                .WithMany(rp => rp.RolePermissions)
                .HasForeignKey(rp => rp.RoleId);
            modelBuilder.Entity<RolePermission>()
                .HasOne(p => p.Permission)
                .WithMany(rp => rp.RolePermissions)
                .HasForeignKey(rp => rp.PermissionId);
        }
    }
}
