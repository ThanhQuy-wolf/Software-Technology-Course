using Microsoft.EntityFrameworkCore;

namespace OrderManagementRazor.Models;

public partial class OrderDbContext : DbContext
{
    public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options) { }

    public virtual DbSet<User> Users { get; set; }
    public virtual DbSet<Item> Items { get; set; }
    public virtual DbSet<Agent> Agents { get; set; }
    public virtual DbSet<Order> Orders { get; set; }
    public virtual DbSet<OrderDetail> OrderDetails { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(e => e.UserId);
            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.UserName).HasColumnName("UserName");
            entity.Property(e => e.Email).HasColumnName("Email");
            entity.Property(e => e.Password).HasColumnName("Password");
            entity.Property(e => e.IsLocked).HasColumnName("IsLocked");
        });

        modelBuilder.Entity<Item>(entity =>
        {
            entity.ToTable("Item");
            entity.HasKey(e => e.ItemId);
            entity.Property(e => e.ItemId).HasColumnName("ItemID");
            entity.Property(e => e.ItemName).HasColumnName("ItemName");
            entity.Property(e => e.Size).HasColumnName("Size");
            entity.Property(e => e.Price).HasColumnName("Price").HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<Agent>(entity =>
        {
            entity.ToTable("Agent");
            entity.HasKey(e => e.AgentId);
            entity.Property(e => e.AgentId).HasColumnName("AgentID");
            entity.Property(e => e.AgentName).HasColumnName("AgentName");
            entity.Property(e => e.Address).HasColumnName("Address");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("Order");
            entity.HasKey(e => e.OrderId);
            entity.Property(e => e.OrderId).HasColumnName("OrderID");
            entity.Property(e => e.OrderDate).HasColumnName("OrderDate").HasColumnType("date");
            entity.Property(e => e.AgentId).HasColumnName("AgentID");
            entity.HasOne(e => e.Agent)
                  .WithMany(a => a.Orders)
                  .HasForeignKey(e => e.AgentId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OrderDetail>(entity =>
        {
            entity.ToTable("OrderDetail");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.OrderId).HasColumnName("OrderID");
            entity.Property(e => e.ItemId).HasColumnName("ItemID");
            entity.Property(e => e.Quantity).HasColumnName("Quantity");
            entity.Property(e => e.UnitAmount).HasColumnName("UnitAmount").HasColumnType("decimal(18,2)");
            entity.HasOne(e => e.Order)
                  .WithMany(o => o.OrderDetails)
                  .HasForeignKey(e => e.OrderId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Item)
                  .WithMany(i => i.OrderDetails)
                  .HasForeignKey(e => e.ItemId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
