
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

public class Bai8_MovieEFCoreContext : IdentityDbContext
{
    public Bai8_MovieEFCoreContext(
        DbContextOptions<Bai8_MovieEFCoreContext> options
    ) : base(options)
    {
    }
    
}

