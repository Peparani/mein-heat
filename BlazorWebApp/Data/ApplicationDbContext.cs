using BlazorWebApp.Data.Entities;
using Microsoft.EntityFrameworkCore;


namespace BlazorWebApp.Data;

public class ApplicationDbContext : DbContext //(DbContextOptions<ApplicationDbContext> options)
//: IdentityDbContext<User>(options) {
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder builder) {
        base.OnModelCreating(builder);

        //Mapping for table "users"
        builder.Entity<User>().ToTable("users");
        builder.Entity<User>().HasKey(u => u.UserId);
        builder.Entity<User>().Property(u => u.UserId).HasColumnName("user_id").HasDefaultValueSql("gen_random_uuid()")
            .ValueGeneratedOnAdd();
        builder.Entity<User>().Property(u => u.Name).HasColumnName("name");
        builder.Entity<User>().Property(u => u.Email).HasColumnName("email");
        builder.Entity<User>().Property(u => u.Password).HasColumnName("password");
    }
}