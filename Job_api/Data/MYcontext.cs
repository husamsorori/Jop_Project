using Job_api.Models;
using Microsoft.EntityFrameworkCore;

namespace Job_api.Data
{
    public class MYcontext : DbContext
    {
        public MYcontext(DbContextOptions<MYcontext> options) : base(options)
        { }
        public DbSet<User> Users { get; set; }
        public DbSet<Desire> Desires { get; set; }
        public DbSet<Experience> Experiences { get; set; }
        public DbSet<Job_advertisement> Job_advertisements { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Searcher> Searchers { get; set; }
        public DbSet<Searcher_Data> Searcher_Datas { get; set; }
        public DbSet<Skil> Skils { get; set; }
        public DbSet<Company> companies { get; set; }
        public DbSet<Addres_Job> addres_Jobs { get; set; }
        public DbSet<Works_File> Works_Files { get; set; }
        public DbSet<Country> Country { get; set; } = default!;
        public DbSet<interest> interest { get; set; } = default!;
        public DbSet<Expier_us> Expier_us { get; set; } = default!;
        public DbSet<Skai_us> Skai_us { get; set; } = default!;
        public DbSet<Interst_us> Interst_us { get; set; } = default!;


    }
}
