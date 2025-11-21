using Microsoft.EntityFrameworkCore;
using WebAppiMonterrosales.Models;

namespace WebAppiMonterrosales.Context
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options): base(options)
        {
            
        }
        public DbSet<Empleado> EMPLEADOS { get; set; }
    }
}
