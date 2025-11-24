using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace NZWalk.Data
{
    public class NZWalksAuthDbContext : IdentityDbContext
    {
        public NZWalksAuthDbContext(DbContextOptions<NZWalksAuthDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            var readerRole = "50039858-6b39-48bb-bbd1-9bae883098e4";
            var writerRole = "a2715146-b68e-4a0d-9958-f1459baf52b2";

            var roles = new List<IdentityRole>
            {
                new IdentityRole
                {
                    Id=readerRole,
                    ConcurrencyStamp=readerRole,
                    Name="Reader",
                    NormalizedName="Reader".ToUpper(),

                },new IdentityRole
                {
                    Id=writerRole,
                    ConcurrencyStamp=writerRole,
                    Name="Writer",
                    NormalizedName="Writer".ToUpper(),

                }

            };

            builder.Entity<IdentityRole>().HasData(roles);

        }
       
    }
}
