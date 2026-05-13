using Microsoft.EntityFrameworkCore;
using MyApp.Models;

namespace MyApp.Dal
{
    public class MyAppDbContext : DbContext
    {
        public MyAppDbContext(DbContextOptions<MyAppDbContext> options) :base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Role>().ToTable("Role");
            modelBuilder.Entity<User>().ToTable("User");
            modelBuilder.Entity<Course>().ToTable("Course");  
            modelBuilder.Entity<CourseImage>().ToTable("CourseImage");
            modelBuilder.Entity<ContentProvider>().ToTable("ContentProvider");
            modelBuilder.Entity<Lesson>().ToTable("Lesson");
            modelBuilder.Entity<ContentProviderCourse>().ToTable("ContentProviderCourse");
            modelBuilder.Entity<Subscriber>().ToTable("Subscriber");
            modelBuilder.Entity<Subscription>().ToTable("Subscription");
            modelBuilder.Entity<SubSubScription>().ToTable("SubSubScription");
            modelBuilder.Entity<Payment>().ToTable("Payment");
            modelBuilder.Entity<Slider>().ToTable("Slider");


        }

        public DbSet<Role> roles { get; set; }
        public DbSet<User> users { get; set; }
     
        
        public DbSet<Course> courses { set; get; }
        public DbSet<Lesson> lessons { set; get; }
        public DbSet<MyApp.Models.CourseImage> CourseImage { get; set; } = default!;
        public DbSet<MyApp.Models.Category> Category { get; set; } = default!;
       
        

        public DbSet<ContentProvider> contentprovider { get; set; }

        public DbSet<ContentProviderCourse> contentProvidercourse { set; get; }

        public DbSet<Subscriber> subscriber { get; set; }

        public DbSet<Subscription> subscription { set; get; }

        public DbSet<SubSubScription> subsubscriptions { set; get; }

        public DbSet<Payment> payment { set; get; }

        public DbSet<Slider> slider { set; get; }
    }
}
