using GymApp.Core.Entities;
using Microsoft.EntityFrameworkCore;


namespace GymApp.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<RegisterModel> regiseters { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<WorkoutPlan> workoutplans { get; set; }
        public DbSet<Payment> payments { get; set; }
        public DbSet<Attendence> attendences { get; set; }
        public DbSet<ProductModel> products { get; set; }
        public DbSet<Cart> carts { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Payment>()
                .HasOne(p => p.member)
                .WithMany(m => m.Payments)
                .HasForeignKey(P => P.MemberId);


            modelBuilder.Entity<Member>()
        .HasMany(m => m.WorkoutPlans)
        .WithOne(w => w.Members)
        .HasForeignKey(w => w.MemberId);



            modelBuilder.Entity<Attendence>()
                .HasIndex(a => new { a.MemberId, a.Datetime })
                .IsUnique();

            modelBuilder.Entity<Attendence>()
                .Property(a => a.Status)
                .HasConversion<string>();




            modelBuilder.Entity<WorkoutPlan>()
                  .HasOne(wp => wp.Members)
                  .WithMany(m => m.WorkoutPlans)
                  .HasForeignKey(wp => wp.MemberId)
                  .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
