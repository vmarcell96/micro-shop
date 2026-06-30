namespace Catalog.Data;

public static class DataSeeder
{
    public static void Seed(ProductDbContext dbContext)
    {
        if (dbContext.Products.Any())
        {
            return;
        }

        dbContext.Products.AddRange(Products);
        dbContext.SaveChanges();
    }

    public static IEnumerable<Product> Products =>
        new List<Product>
        {
            new()
            {
                Id = 1,
                Name = "Wireless Mouse",
                Description = "Ergonomic wireless mouse with silent clicks",
                Price = 24.99m,
                ImageUrl = "https://example.com/images/wireless-mouse.jpg",
            },
            new Product
            {
                Id = 2,
                Name = "Mechanical Keyboard",
                Description = "Compact mechanical keyboard with blue switches",
                Price = 79.99m,
                ImageUrl = "https://example.com/images/mechanical-keyboard.jpg",
            },
            new Product
            {
                Id = 3,
                Name = "USB-C Hub",
                Description = "6-in-1 USB-C hub with HDMI and card reader",
                Price = 34.50m,
                ImageUrl = "https://example.com/images/usb-c-hub.jpg",
            },
            new Product
            {
                Id = 4,
                Name = "Monitor Stand",
                Description = "Adjustable aluminum monitor stand",
                Price = 29.00m,
                ImageUrl = "https://example.com/images/monitor-stand.jpg",
            },
            new Product
            {
                Id = 5,
                Name = "Laptop Sleeve",
                Description = "Protective 13-inch laptop sleeve",
                Price = 18.75m,
                ImageUrl = "https://example.com/images/laptop-sleeve.jpg",
            },
            new Product
            {
                Id = 6,
                Name = "Bluetooth Speaker",
                Description = "Portable Bluetooth speaker with rich bass",
                Price = 49.99m,
                ImageUrl = "https://example.com/images/bluetooth-speaker.jpg",
            },
            new Product
            {
                Id = 7,
                Name = "Webcam",
                Description = "1080p webcam for calls and streaming",
                Price = 39.90m,
                ImageUrl = "https://example.com/images/webcam.jpg",
            },
            new Product
            {
                Id = 8,
                Name = "External SSD",
                Description = "1TB portable external SSD",
                Price = 99.99m,
                ImageUrl = "https://example.com/images/external-ssd.jpg",
            },
            new Product
            {
                Id = 9,
                Name = "Desk Lamp",
                Description = "LED desk lamp with adjustable brightness",
                Price = 22.49m,
                ImageUrl = "https://example.com/images/desk-lamp.jpg",
            },
            new Product
            {
                Id = 10,
                Name = "Phone Stand",
                Description = "Aluminum phone stand for desk use",
                Price = 14.95m,
                ImageUrl = "https://example.com/images/phone-stand.jpg",
            },
        };
}
