using Admin_Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Admin_Api.Data
{
    public static class SeedData
    {
        public static async Task Init(AppDbContext context)
        {
            await context.Database.MigrateAsync();

            if (await context.Products.AnyAsync()) return;

            // ===== 1. Categories =====
            var categories = new List<Category>
            {
                new Category { Name = "Food", Description = "Main food" },
                new Category { Name = "Drink", Description = "Beverage"},
                new Category { Name = "Snack", Description = "Snack"},
                new Category { Name = "Household", Description = "Home item"}
            };

            await context.Categories.AddRangeAsync(categories);
            await context.SaveChangesAsync();

            // ===== 2. Stores =====
            var stores = new List<Store>
            {
                new Store { Name = "Store A" },
                new Store { Name = "Store B" }
            };

            await context.Stores.AddRangeAsync(stores);
            await context.SaveChangesAsync();

            // ===== 3. Products =====
            var products = new List<Product>
            {
                new Product { Name = "Coca Cola", Price = 10, Cost = 5, CategoryId = categories[1].Id },
                new Product { Name = "Pepsi", Price = 9, Cost = 3, CategoryId = categories[1].Id },
                new Product { Name = "Bread", Price = 5, Cost = 2, CategoryId = categories[0].Id },
                new Product { Name = "Milk", Price = 7, Cost = 3, CategoryId = categories[0].Id },
                new Product { Name = "Chips", Price = 6, Cost = 3, CategoryId = categories[2].Id },
                new Product { Name = "Soap", Price = 4, Cost = 2, CategoryId = categories[3].Id }
            };

            await context.Products.AddRangeAsync(products);
            await context.SaveChangesAsync();

            // ===== 4. Inventories =====
            var inventories = new List<Inventory>();

            foreach (var product in products)
            {
                foreach (var store in stores)
                {
                    inventories.Add(new Inventory
                    {
                        ProductId = product.Id,
                        StoreId = store.Id,
                        Quantity = Random.Shared.Next(50, 200),
                        Type = InventoryType.Import
                    });
                }
            }

            await context.Inventories.AddRangeAsync(inventories);
            await context.SaveChangesAsync();

            // ===== 5. User =====
            var user = new User
            {
                Name = "admin",
                Email = "test@gmail.com",
                Password = "$2b$10$Fhrr6eO.vAraIfApShccJ.zRwWwmlaqhNyjsVmisa39S/FNJxvuWq",
                IsVerified = true,
            };

            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();

            // ===== 6. Invoice =====
            var invoice = new Invoice
            {
                StoreId = stores.First().Id,
                UserId = user.Id,
                CreatedAt = DateTime.UtcNow,
                TotalAmount = 0
            };

            await context.Invoices.AddAsync(invoice);
            await context.SaveChangesAsync();

            // ===== 7. Invoice Items =====
            var items = new List<InvoiceItem>
            {
                new InvoiceItem
                {
                    InvoiceId = invoice.Id,
                    ProductId = products[0].Id,
                    Quantity = 2,
                    Price = products[0].Price
                },
                new InvoiceItem
                {
                    InvoiceId = invoice.Id,
                    ProductId = products[2].Id,
                    Quantity = 1,
                    Price = products[2].Price
                }
            };

            await context.InvoiceItems.AddRangeAsync(items);
            await context.SaveChangesAsync();

            // Update total
            invoice.TotalAmount = items.Sum(x => x.Price * x.Quantity);
            await context.SaveChangesAsync();
        }
    }
}