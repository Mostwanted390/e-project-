using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
// Neeche wali line mein apna actual project ka namespace check karen
// Agar Models folder ke andar classes hain toh namespace ka khayal rakhein
using System.Reflection.Emit;

namespace JavaFlorist.Data // Ya jahan bhi aapne ye file rakhi hai
{
    public class MyDbContext : DbContext
    {
        // Constructor ye zaroori hai taaki app settings se connection string utha sake
        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options)
        {
        }

        // --- Yahan par apni saari Tables (DbSets) add karein ---

        // 1. Customer Table
        public DbSet<Customer> Customers { get; set; }

        // 2. Bouquet Table
        public DbSet<Bouquet> Bouquets { get; set; }

        // 3. Message Table
        public DbSet<Message> Messages { get; set; }

        // 4. Order Table (Ismein delivery details hongi)
        public DbSet<Order> Orders { get; set; }

        // 5. OrderItem Table (Agar multiple items in one order ho)
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Agar koi special relationship hai toh yahan define kar sakte hain
            // Example: Agar Order delete ho toh OrderItems bhi delete ho jayen
            modelBuilder.Entity<Order>()
                .HasMany(o => o.OrderItems)
                .WithOne()
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}