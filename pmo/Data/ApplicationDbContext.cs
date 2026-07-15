using Microsoft.EntityFrameworkCore;
using pmo.Models.Entities;

namespace pmo.Data
{
    // يرث الكلاس من DbContext ليتعامل مع قاعدة البيانات
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // هذا السطر يخبر البرنامج بأن يجعل كلاس Employee جدولاً اسمه Employees
        public DbSet<Employee> Employees { get; set; }
    }
}
