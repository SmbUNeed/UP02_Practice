using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Bicycles.Models;

namespace Bicycles
{
    public interface ICoreDbContext
    {
        DbSet<Category> Categories { get; set; }
        DbSet<Manufacturer> Manufacturers { get; set; }
        DbSet<Order> Orders { get; set; }
        DbSet<OrderPoint> OrderPoints { get; set; }
        DbSet<OrderProduct> OrderProducts { get; set; }
        DbSet<OrderStatus> OrderStatuses { get; set; }
        DbSet<Product> Products { get; set; }
        DbSet<Role> Roles { get; set; }
        DbSet<Supplier> Suppliers { get; set; }
        DbSet<User> Users { get; set; }

        int SaveChanges();
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
