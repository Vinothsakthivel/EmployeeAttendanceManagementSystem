using EAMS_Using_Entityframeworkcore.Models;
using Microsoft.EntityFrameworkCore;

namespace EAMS_Using_Entityframeworkcore.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
    : base(options)
        {
        }

        public DbSet<EmployeeModel> Employees { get; set; }

        public DbSet<AttendanceModel> Attendance { get; set; }
    }
}
