using EMS.DAL.Models;
using EMS.DAL.Models.SP;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace EMS.DAL.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<EmployeeMaster> EmployeeMaster { get; set; }
        public DbSet<EmployeeOfficial> EmployeeOfficial { get; set; }
        public DbSet<Attendance> Attendance { get; set; }

        public DbSet<EmployeeDetailList> EmployeeDetailLists { get; set; }
        public DbSet<EmployeeAttendanceReport> EmployeeAttendanceReports { get; set; }
        public DbSet<CurrentAttendance> GetCurrentAttendances { get; set; }

        protected override void OnModelCreating(ModelBuilder modelbuilder)
        {
            
            modelbuilder.Entity<EmployeeMaster>(entity =>
            {
                entity.HasIndex(e => e.EmployeeCode).IsUnique();
            });
           modelbuilder.Entity<EmployeeOfficial>(entity =>
            {
                entity.HasIndex(e => e.EmployeeCode).IsUnique();
            });
            modelbuilder.Entity<Attendance>(entity =>
            {
                entity.HasIndex(e => new { e.EmployeeCode, e.AttendanceDate }).IsUnique();
            });
            modelbuilder.Entity<EmployeeDetailList>(entity =>
            {
                entity.HasNoKey();
                entity.ToView(null); // Not mapped to any view
            });

            modelbuilder.Entity<CurrentAttendance>(entity =>
            {
                entity.HasNoKey();
                entity.ToView(null);
            });

            modelbuilder.Entity<EmployeeAttendanceReport>(entity =>
            {
                entity.HasNoKey();
                entity.ToView(null);
            });
            base.OnModelCreating(modelbuilder);
        }
    }
}
