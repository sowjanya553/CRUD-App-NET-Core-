using Microsoft.EntityFrameworkCore;

namespace StudentApi.Model
{
    public class StudentDBContext:DbContext
    {
        public StudentDBContext(DbContextOptions<StudentDBContext> options):base(options)
        {
        
        }
        public DbSet <Student> Student { get; set; }

        
    }     
   
}
