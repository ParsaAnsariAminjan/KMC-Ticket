using KMC_Ticket.Models;
using Microsoft.EntityFrameworkCore;

namespace KMC_Ticket.Context
{
    public class KMC_Dbcontext : DbContext
    {
     public KMC_Dbcontext (DbContextOptions<KMC_Dbcontext> options) : base(options) { }
        
       public DbSet<Users> Users { get; set; }
    }
    
}
