using PuuMarket.Models;

namespace PuuMarket.Data
{
    // Algandmete lisamine andmebaasi
    public static class DbInitializer
    {
        public static void Initialize(PuuMarketContext context)
        {
 
            context.Database.EnsureCreated();

            if (context.Products.Any())
            {
                return;
            }

            var products = new Product[]
            {
                new Product { Name = "Puitlaud 50x150", Price = 15.50m, Quantity = 120, Category = "Saematerjal", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Product { Name = "Puitlaud 25x100", Price = 8.90m, Quantity = 250, Category = "Saematerjal", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Product { Name = "Naela 4x100mm", Price = 12.00m, Quantity = 45, Category = "Kinnitusvahendid", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Product { Name = "Kruvikeeraja", Price = 24.50m, Quantity = 15, Category = "Tööriistad", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Product { Name = "Värv 10L", Price = 45.00m, Quantity = 30, Category = "Viimistlusmaterjalid", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Product { Name = "OSB-plaat 12mm", Price = 18.20m, Quantity = 80, Category = "Plaatmaterjalid", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Product { Name = "Kipsplaat 12.5mm", Price = 7.50m, Quantity = 200, Category = "Plaatmaterjalid", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Product { Name = "Vasara 500g", Price = 14.00m, Quantity = 25, Category = "Tööriistad", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now }
            };

            // Lisab tooted andmebaasi
            context.Products.AddRange(products);
            context.SaveChanges();

            // Loob nimekirja töötajatega
            var workers = new Worker[]
            {
                new Worker { FirstMidName = "Jaan", LastName = "Kask", Position = "Müügijuht", Salary = 2500, HireDate = DateTime.Parse("2020-01-15"), PhoneNumber = "+372 5000 0001", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Worker { FirstMidName = "Mari", LastName = "Tamm", Position = "Laohoidja", Salary = 1800, HireDate = DateTime.Parse("2021-03-01"), PhoneNumber = "+372 5000 0002", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Worker { FirstMidName = "Peeter", LastName = "Mägi", Position = "Tehnik", Salary = 2200, HireDate = DateTime.Parse("2019-06-10"), PhoneNumber = "+372 5000 0003", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Worker { FirstMidName = "Kaarina", LastName = "Pärn", Position = "Kassapidaja", Salary = 1700, HireDate = DateTime.Parse("2022-01-20"), PhoneNumber = "+372 5000 0004", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now }
            };

            // Lisab töötajad andmebaasi
            context.Workers.AddRange(workers);
            context.SaveChanges();
        }
    }
}