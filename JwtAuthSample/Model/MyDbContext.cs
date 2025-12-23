using Microsoft.EntityFrameworkCore;

namespace JwtAuthSample.Model
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options) { }

    }
}
