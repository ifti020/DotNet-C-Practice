using Microsoft.EntityFrameworkCore;

namespace Enquiery.api.Models
{
    public class EnquiryDbContext:DbContext
    {
        public EnquiryDbContext(DbContextOptions<EnquiryDbContext> otp):base(otp)
        {


        }

        public DbSet<EnquiryMaster> Masters { get; set; }

        public DbSet<Services> Services { get; set; }



    }
}
