using BlazorWebApp.Data.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;


namespace BlazorWebApp.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser> {
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    //public DbSet<ApplicationUser> Users { get; set; } = null!;
    public DbSet<Group> Groups { get; set; } = null!;
    public DbSet<Arduino> Arduinos { get; set; } = null!;
    public DbSet<AdminGroup> AdminGroups { get; set; } = null!;
    public DbSet<ArduinoGroup> ArduinoGroups { get; set; } = null!;
    public DbSet<GroupUser> GroupUsers { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder) {
        base.OnModelCreating(builder);

        //Mapping for table "users"
        builder.Entity<ApplicationUser>().HasIndex(u => u.NormalizedUserName).IsUnique();
        builder.Entity<ApplicationUser>().HasIndex(u => u.NormalizedEmail).IsUnique();

        //Mapping for table "group"
        builder.Entity<Group>().ToTable("group");
        builder.Entity<Group>().HasKey(g => g.GroupId);
        builder.Entity<Group>().Property(g => g.GroupId).HasColumnName("group_id")
            .HasDefaultValueSql("gen_random_uuid()")
            .ValueGeneratedOnAdd();

        //Mapping for table "arduino"
        builder.Entity<Arduino>().ToTable("arduino");
        builder.Entity<Arduino>().HasKey(a => a.ArduinoId);
        builder.Entity<Arduino>().Property(a => a.ArduinoId).HasColumnName("arduino_id")
            .HasDefaultValueSql("gen_random_uuid()")
            .ValueGeneratedOnAdd();

        //Mapping for table "admin_group"
        builder.Entity<AdminGroup>().ToTable("admin_group");
        builder.Entity<AdminGroup>().HasKey(ag => ag.AdminGroupId);
        builder.Entity<AdminGroup>().Property(ag => ag.AdminGroupId).HasColumnName("admin_group_id")
            .HasDefaultValueSql("gen_random_uuid()")
            .ValueGeneratedOnAdd();
        builder.Entity<AdminGroup>().HasOne(ag => ag.User).WithMany(u => u.AdminGroups).HasForeignKey(ag => ag.UserId);
        builder.Entity<AdminGroup>().HasOne(ag => ag.Group).WithMany(g => g.AdminGroups)
            .HasForeignKey(ag => ag.GroupId);

        //Mapping for table "group_user"
        builder.Entity<GroupUser>().ToTable("group_user");
        builder.Entity<GroupUser>().HasKey(gu => gu.GroupUserId);
        builder.Entity<GroupUser>().Property(gu => gu.GroupUserId).HasColumnName("group_user_id")
            .HasDefaultValueSql("gen_random_uuid()")
            .ValueGeneratedOnAdd();
        builder.Entity<GroupUser>().HasOne(gu => gu.User).WithMany(u => u.GroupUsers).HasForeignKey(gu => gu.UserId);
        builder.Entity<GroupUser>().HasOne(gu => gu.Group).WithMany(g => g.GroupUsers).HasForeignKey(gu => gu.GroupId);

        //Mapping for table "arduino_group"
        builder.Entity<ArduinoGroup>().ToTable("arduino_group");
        builder.Entity<ArduinoGroup>().HasKey(ag => ag.ArduinoGroupId);
        builder.Entity<ArduinoGroup>().Property(ag => ag.ArduinoGroupId).HasColumnName("arduino_group_id")
            .HasDefaultValueSql("gen_random_uuid()")
            .ValueGeneratedOnAdd();
        builder.Entity<ArduinoGroup>().HasOne(ag => ag.Arduino).WithMany(a => a.ArduinoGroups)
            .HasForeignKey(ag => ag.ArduinoId);
        builder.Entity<ArduinoGroup>().HasOne(ag => ag.Group).WithMany(g => g.ArduinoGroups)
            .HasForeignKey(ag => ag.GroupId);
    }
}