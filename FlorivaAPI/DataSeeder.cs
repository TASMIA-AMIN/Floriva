using FlorivaDataAccess.Data;
using FlorivaDataAccess.Enums;
using FlorivaDataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace FlorivaAPI;

/// <summary>Creates safe demo catalogue data after the shared database migrations have been applied.</summary>
public static class DataSeeder
{
    private sealed record Plant(string Name, string Category, decimal Price, string Description,
        int Stock, int LowStock, string Image, string Care);

    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<FlorivaDbContext>();

        var categoryDescriptions = new Dictionary<string, string>
        {
            ["Indoor Plants"] = "Decorative foliage plants for homes, offices and indoor spaces.",
            ["Flowering Plants"] = "Colourful flowering plants for balconies, patios and gardens.",
            ["Succulents"] = "Water-wise plants with attractive shapes and fleshy leaves.",
            ["Herbs"] = "Useful aromatic herbs for kitchen gardens and containers.",
            ["Fruit Plants"] = "Fruit-bearing plants and young trees for home gardens."
        };
        foreach (var item in categoryDescriptions)
        {
            var category = await db.Categories.SingleOrDefaultAsync(x => x.CategoryName == item.Key);
            if (category == null)
                db.Categories.Add(new Category { CategoryName = item.Key, Description = item.Value });
            else if (string.IsNullOrWhiteSpace(category.Description)) category.Description = item.Value;
        }
        await db.SaveChangesAsync();

        // Member 1 may already have created users/nurseries. Only create demo records if the tables are empty.
        var demoUser = await db.Users.OrderBy(x => x.UserId).FirstOrDefaultAsync();
        if (demoUser == null)
        {
            demoUser = new User
            {
                FullName = "Floriva Demo Customer", Email = "demo.customer@floriva.local",
                PasswordHash = "NOT-USED-DEMO-RECORD", PhoneNumber = "01700000000",
                Address = "Floriva Demo Garden, Dhaka", IsActive = true
            };
            db.Users.Add(demoUser);
            await db.SaveChangesAsync();
        }

        var nursery = await db.Nurseries.OrderBy(x => x.NurseryId).FirstOrDefaultAsync();
        if (nursery == null)
        {
            nursery = new Nursery
            {
                UserId = demoUser.UserId, NurseryName = "Floriva Demo Nursery",
                Description = "Sample nursery record for demonstrating Member 2 product and inventory modules.",
                Address = "Dhanmondi, Dhaka, Bangladesh", ContactNumber = "01700000000",
                VerificationStatus = VerificationStatus.Approved
            };
            db.Nurseries.Add(nursery);
            await db.SaveChangesAsync();
        }

        var plants = new[]
        {
            new Plant("Snake Plant", "Indoor Plants", 450m, "Sansevieria with upright, sword-shaped leaves. A hardy statement plant for bedrooms, offices and low-maintenance corners. Care: bright indirect light or partial shade; water only after the soil dries completely; use a pot with drainage.", 18, 5, "01-snake-plant.jpg", "Bright indirect light; allow soil to dry fully between watering."),
            new Plant("Money Plant", "Indoor Plants", 220m, "A trailing pothos with glossy heart-shaped leaves, ideal for shelves, hanging baskets and beginner plant lovers. Care: indirect light; water when the top 2–3 cm of soil feels dry; trim long vines to encourage growth.", 25, 6, "02-money-plant.jpg", "Indirect light; water when the topsoil dries."),
            new Plant("Areca Palm", "Indoor Plants", 850m, "A graceful tropical palm with soft, feathery fronds that brightens living rooms and reception spaces. Care: bright filtered light; keep soil lightly moist but never waterlogged; protect from cold drafts.", 8, 4, "03-areca-palm.jpg", "Bright filtered light; water when the topsoil begins to dry."),
            new Plant("Peace Lily", "Flowering Plants", 650m, "A lush foliage plant known for elegant white spathes and deep-green leaves. Suitable for bright bathrooms and shaded indoor corners. Care: medium indirect light; water when the surface begins to dry; avoid harsh afternoon sun.", 12, 4, "04-peace-lily.jpg", "Medium indirect light; keep soil lightly moist."),
            new Plant("Aloe Vera", "Succulents", 300m, "A useful sculptural succulent with fleshy leaves and a compact growth habit, perfect for a sunny windowsill. Care: bright light; use gritty, well-draining soil; water deeply but infrequently after the soil dries.", 30, 8, "05-aloe-vera.jpg", "Bright light; allow soil to dry completely between watering."),
            new Plant("Jade Plant", "Succulents", 380m, "A compact branching succulent with plump oval leaves. Its tree-like shape makes it a beautiful desk or patio accent. Care: several hours of bright light; water sparingly; avoid standing water in the saucer.", 16, 5, "06-jade-plant.jpg", "Bright light; water sparingly when soil is dry."),
            new Plant("Rubber Plant", "Indoor Plants", 700m, "A bold indoor foliage plant with large, glossy leaves and a strong upright form. Care: bright indirect light; rotate the pot for even growth; water when the top layer of soil dries.", 10, 4, "07-rubber-plant.jpg", "Bright indirect light; water when topsoil dries."),
            new Plant("Monstera", "Indoor Plants", 780m, "A tropical favourite with dramatic split leaves that creates a lush statement in living rooms and studios. Care: bright indirect light; provide a moss pole as it matures; water when the upper soil is dry.", 9, 4, "08-monstera.jpg", "Bright indirect light; water when the upper soil dries."),
            new Plant("Spider Plant", "Indoor Plants", 260m, "An easy-care plant with arching striped leaves and baby plantlets, excellent for hanging baskets and shelves. Care: indirect light; water after the topsoil dries; remove brown tips when needed.", 22, 6, "09-spider-plant.jpg", "Indirect light; water when topsoil is dry."),
            new Plant("ZZ Plant", "Indoor Plants", 620m, "A resilient architectural plant with shiny dark-green leaflets that tolerates lower-light indoor spaces. Care: low to bright indirect light; allow soil to dry between watering; never leave roots sitting in water.", 11, 4, "10-zz-plant.jpg", "Low to bright indirect light; water only after soil dries."),
            new Plant("Boston Fern", "Indoor Plants", 390m, "A full, arching fern with delicate fronds that adds a soft woodland feel to shaded rooms and covered balconies. Care: bright indirect light; maintain humidity; keep soil evenly moist without waterlogging.", 13, 5, "11-boston-fern.jpg", "Bright indirect light; keep soil evenly moist and air humid."),
            new Plant("Fiddle Leaf Fig", "Indoor Plants", 1250m, "A premium feature plant with large violin-shaped leaves for bright interiors. Care: bright filtered light; avoid frequent relocation; water when the top few centimetres of soil dry.", 6, 3, "12-fiddle-leaf-fig.jpg", "Bright filtered light; water when the top few centimetres dry."),
            new Plant("Anthurium", "Flowering Plants", 520m, "A tropical flowering plant with glossy foliage and long-lasting colourful heart-shaped blooms. Care: bright indirect light; use airy soil; water when the top layer dries and avoid wet crowns.", 10, 4, "13-anthurium.jpg", "Bright indirect light; water when the topsoil begins to dry."),
            new Plant("Hibiscus", "Flowering Plants", 320m, "A tropical flowering shrub with large showy blooms, suited to sunny balconies, patios and garden beds. Care: at least 5–6 hours of sun; water regularly during active growth; prune lightly after flowering.", 14, 5, "14-hibiscus.jpg", "Full sun; water regularly during active growth."),
            new Plant("Rose", "Flowering Plants", 250m, "A classic garden rose with colourful fragrant blooms, suitable for containers and garden borders. Care: 5–6 hours of direct sun; water at soil level; remove faded flowers to encourage new blooms.", 20, 6, "15-rose.jpg", "At least six hours of sun; water at soil level."),
            new Plant("Lucky Bamboo", "Indoor Plants", 350m, "An elegant indoor plant with upright green canes, popular for desks and decorative arrangements. Care: bright indirect light; keep roots in clean water or moist soil; refresh water regularly if grown hydroponically.", 15, 5, "16-lucky-bamboo.jpg", "Bright indirect light; refresh water regularly."),
            new Plant("Basil", "Herbs", 120m, "A fragrant culinary herb with tender aromatic leaves for fresh cooking, pots and kitchen gardens. Care: 4–6 hours of sun; pinch growing tips; keep soil lightly moist and harvest regularly.", 28, 8, "17-basil.jpg", "Sunlight; pinch tips and keep soil lightly moist."),
            new Plant("Mint", "Herbs", 100m, "A refreshing, fast-growing herb for tea, drinks and cooking. Best grown in its own pot because its roots spread quickly. Care: partial sun; keep soil moist; trim often for bushier growth.", 32, 8, "18-mint.jpg", "Partial sun; keep soil moist and trim regularly."),
            new Plant("Lemon Plant", "Fruit Plants", 550m, "A young citrus plant with glossy leaves and fragrant future blossoms, ideal for a sunny rooftop or patio. Care: 6+ hours of sun; use a large draining pot; water deeply when the topsoil dries.", 9, 4, "19-lemon-plant.jpg", "Full sun; well-drained soil and deep watering."),
            new Plant("Bougainvillea", "Flowering Plants", 400m, "A vibrant sun-loving climber with vivid papery bracts, perfect for walls, fences and large patio pots. Care: full sun; allow soil to dry slightly between watering; prune after a flowering flush.", 15, 5, "20-bougainvillea.jpg", "Full sun; allow soil to dry slightly between watering.")
        };

        foreach (var plant in plants)
        {
            var product = await db.Products.Include(x => x.Inventory).Include(x => x.ProductImages)
                .FirstOrDefaultAsync(x => x.NurseryId == nursery.NurseryId && x.ProductName == plant.Name);
            if (product == null)
            {
                var categoryId = await db.Categories.Where(x => x.CategoryName == plant.Category)
                    .Select(x => x.CategoryId).SingleAsync();
                product = new Product
                {
                    NurseryId = nursery.NurseryId, CategoryId = categoryId,
                    ProductName = plant.Name, Description = plant.Description,
                    Price = plant.Price, ApprovalStatus = ApprovalStatus.Approved, IsActive = true,
                    Inventory = new Inventory { AvailableQuantity = plant.Stock, LowStockThreshold = plant.LowStock },
                    ProductImages = new List<ProductImage> { new() { ImagePath = "/images/plants/" + plant.Image } }
                };
                db.Products.Add(product);
                await db.SaveChangesAsync();
            }
            else
            {
                product.CategoryId = await db.Categories.Where(x => x.CategoryName == plant.Category)
                    .Select(x => x.CategoryId).SingleAsync();
                product.Description = plant.Description;
                product.Price = plant.Price;
                product.IsActive = true;
                if (product.Inventory == null)
                    product.Inventory = new Inventory { AvailableQuantity = plant.Stock, LowStockThreshold = plant.LowStock };
                if (product.ProductImages.Count == 0)
                    product.ProductImages.Add(new ProductImage { ImagePath = "/images/plants/" + plant.Image });
                else if (product.ProductImages.All(x => x.ImagePath.StartsWith("/images/plants/", StringComparison.OrdinalIgnoreCase)))
                    product.ProductImages.OrderBy(x => x.ProductImageId).First().ImagePath = "/images/plants/" + plant.Image;
                if (product.ApprovalStatus == ApprovalStatus.Pending) product.ApprovalStatus = ApprovalStatus.Approved;
                await db.SaveChangesAsync();
            }

            if (!await db.StockTransactions.AnyAsync(x => x.ProductId == product.ProductId))
                db.StockTransactions.Add(new StockTransaction
                {
                    ProductId = product.ProductId, TransactionType = TransactionType.StockIn,
                    Quantity = plant.Stock, Remarks = "Opening demo stock", TransactionDate = DateTime.UtcNow
                });
            if (!await db.Reviews.AnyAsync(x => x.ProductId == product.ProductId))
                db.Reviews.Add(new Review
                {
                    UserId = demoUser.UserId, ProductId = product.ProductId, Rating = 4 + (product.ProductId % 2),
                    Comment = "Healthy plant and carefully packed. A lovely addition to the garden!",
                    CreatedAt = DateTime.UtcNow.AddDays(-((product.ProductId % 12) + 1))
                });
        }
        await db.SaveChangesAsync();

        // Add one service review when the shared service module has already supplied a service.
        var service = await db.GardeningServices.OrderBy(x => x.GardeningServiceId).FirstOrDefaultAsync();
        if (service != null && !await db.Reviews.AnyAsync(x => x.GardeningServiceId == service.GardeningServiceId))
        {
            db.Reviews.Add(new Review
            {
                UserId = demoUser.UserId, GardeningServiceId = service.GardeningServiceId,
                Rating = 5, Comment = "Professional gardening guidance and helpful plant-care tips.",
                CreatedAt = DateTime.UtcNow.AddDays(-3)
            });
            await db.SaveChangesAsync();
        }
    }
}
