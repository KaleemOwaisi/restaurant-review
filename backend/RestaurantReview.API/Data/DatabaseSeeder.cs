using Microsoft.AspNetCore.Identity;
using RestaurantReview.API.Models;

namespace RestaurantReview.API.Data;

public static class DatabaseSeeder
{
    public static async Task SeedDemoDataAsync(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        if (db.Restaurants.Any()) return;

        // --- Demo Users ---
        var owner = await GetOrCreateUser(userManager, new ApplicationUser
        {
            UserName = "demoowner@foodreview.com",
            Email = "demoowner@foodreview.com",
            FirstName = "James",
            LastName = "Carter",
            Role = UserRole.Owner,
            EmailConfirmed = true
        }, "Demo123", "Owner");

        var alice = await GetOrCreateUser(userManager, new ApplicationUser
        {
            UserName = "alice@foodreview.com",
            Email = "alice@foodreview.com",
            FirstName = "Alice",
            LastName = "Johnson",
            Role = UserRole.Reviewer,
            EmailConfirmed = true
        }, "Demo123", "Reviewer");

        var bob = await GetOrCreateUser(userManager, new ApplicationUser
        {
            UserName = "bob@foodreview.com",
            Email = "bob@foodreview.com",
            FirstName = "Bob",
            LastName = "Smith",
            Role = UserRole.Reviewer,
            EmailConfirmed = true
        }, "Demo123", "Reviewer");

        var carol = await GetOrCreateUser(userManager, new ApplicationUser
        {
            UserName = "carol@foodreview.com",
            Email = "carol@foodreview.com",
            FirstName = "Carol",
            LastName = "Williams",
            Role = UserRole.Reviewer,
            EmailConfirmed = true
        }, "Demo123", "Reviewer");

        // --- Cuisines ---
        var cuisines = db.Cuisines.ToDictionary(c => c.Name, c => c.Id);

        // --- Restaurants ---
        var restaurants = new List<Restaurant>
        {
            new()
            {
                Title = "La Bella Italia",
                PreviewImageUrl = "https://images.unsplash.com/photo-1555396273-367ea4eb4db5?w=800&q=80",
                Location = "42 Napoli Street, New York, NY",
                Description = "Authentic Italian cuisine straight from the heart of Naples. Our chefs bring decades of experience crafting handmade pasta, wood-fired pizzas, and classic tiramisu. A warm, family-friendly atmosphere with an extensive wine list.",
                OwnerId = owner.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-60),
                UpdatedAt = DateTime.UtcNow.AddDays(-60),
                RestaurantCuisines = new List<RestaurantCuisine>
                {
                    new() { CuisineId = cuisines["Italian"] }
                }
            },
            new()
            {
                Title = "Dragon Palace",
                PreviewImageUrl = "https://images.unsplash.com/photo-1563245372-f21724e3856d?w=800&q=80",
                Location = "88 Canton Road, San Francisco, CA",
                Description = "Authentic Cantonese dim sum and Sichuan specialties served in an elegant setting. Our dim sum brunch is legendary — over 50 varieties freshly prepared each morning. Private dining rooms available for special occasions.",
                OwnerId = owner.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-55),
                UpdatedAt = DateTime.UtcNow.AddDays(-55),
                RestaurantCuisines = new List<RestaurantCuisine>
                {
                    new() { CuisineId = cuisines["Chinese"] }
                }
            },
            new()
            {
                Title = "Sakura Garden",
                PreviewImageUrl = "https://images.unsplash.com/photo-1579871494447-9811cf80d66c?w=800&q=80",
                Location = "15 Shinjuku Ave, Chicago, IL",
                Description = "Traditional Japanese dining featuring omakase sushi, rich tonkotsu ramen, and seasonal kaiseki menus. Our fish is flown in fresh from Tsukiji market twice weekly. Sake and whisky pairings available.",
                OwnerId = owner.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-50),
                UpdatedAt = DateTime.UtcNow.AddDays(-50),
                RestaurantCuisines = new List<RestaurantCuisine>
                {
                    new() { CuisineId = cuisines["Japanese"] }
                }
            },
            new()
            {
                Title = "El Toro Loco",
                PreviewImageUrl = "https://images.unsplash.com/photo-1565299585323-38d6b0865b47?w=800&q=80",
                Location = "210 Mariachi Lane, Austin, TX",
                Description = "Vibrant Mexican street food elevated to a fine dining experience. Think slow-braised birria tacos, house-made mole, fresh ceviche, and the best margaritas in Austin. Live mariachi music every Friday and Saturday night.",
                OwnerId = owner.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-45),
                UpdatedAt = DateTime.UtcNow.AddDays(-45),
                RestaurantCuisines = new List<RestaurantCuisine>
                {
                    new() { CuisineId = cuisines["Mexican"] }
                }
            },
            new()
            {
                Title = "Spice Route",
                PreviewImageUrl = "https://images.unsplash.com/photo-1585937421612-70a008356fbe?w=800&q=80",
                Location = "77 Curry Mile, Houston, TX",
                Description = "A journey through the subcontinent's rich culinary heritage. From creamy butter chicken to fiery vindaloo, our menu spans every region of India. Our tandoor oven operates at 900°F for perfectly charred naan and succulent kebabs.",
                OwnerId = owner.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-40),
                UpdatedAt = DateTime.UtcNow.AddDays(-40),
                RestaurantCuisines = new List<RestaurantCuisine>
                {
                    new() { CuisineId = cuisines["Indian"] }
                }
            },
            new()
            {
                Title = "Le Petit Bistro",
                PreviewImageUrl = "https://images.unsplash.com/photo-1414235077428-338989a2e8c0?w=800&q=80",
                Location = "9 Montmartre Blvd, New Orleans, LA",
                Description = "A classic French bistro transporting you to the streets of Paris. Escargot, duck confit, beef bourguignon, and crème brûlée prepared with imported French ingredients. An intimate 40-seat dining room with Edith Piaf playing softly in the background.",
                OwnerId = owner.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-35),
                UpdatedAt = DateTime.UtcNow.AddDays(-35),
                RestaurantCuisines = new List<RestaurantCuisine>
                {
                    new() { CuisineId = cuisines["French"] }
                }
            },
            new()
            {
                Title = "The Burger Joint",
                PreviewImageUrl = "https://images.unsplash.com/photo-1568901346375-23c9450c58cd?w=800&q=80",
                Location = "500 Main Street, Los Angeles, CA",
                Description = "Gourmet burgers crafted from 100% grass-fed beef, served on freshly baked brioche buns. Over 20 signature combinations plus a fully customizable build-your-own option. Thick hand-spun milkshakes and crispy truffle fries complete the experience.",
                OwnerId = owner.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-30),
                UpdatedAt = DateTime.UtcNow.AddDays(-30),
                RestaurantCuisines = new List<RestaurantCuisine>
                {
                    new() { CuisineId = cuisines["American"] }
                }
            },
            new()
            {
                Title = "Thai Orchid",
                PreviewImageUrl = "https://images.unsplash.com/photo-1562802378-063ec186a863?w=800&q=80",
                Location = "33 Bangkok Street, Seattle, WA",
                Description = "Authentic Thai cuisine using recipes passed down through four generations. Our pad thai, green curry, and mango sticky rice are consistently voted best in the city. All dishes can be adjusted from mild to Thai-hot.",
                OwnerId = owner.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-28),
                UpdatedAt = DateTime.UtcNow.AddDays(-28),
                RestaurantCuisines = new List<RestaurantCuisine>
                {
                    new() { CuisineId = cuisines["Thai"] }
                }
            },
            new()
            {
                Title = "Mediterranean Breeze",
                PreviewImageUrl = "https://images.unsplash.com/photo-1544025162-d76694265947?w=800&q=80",
                Location = "120 Aegean Way, Miami, FL",
                Description = "Fresh seafood and mezze inspired by the coasts of Greece, Turkey, and Lebanon. Grilled octopus, hummus made from scratch daily, slow-roasted lamb, and baklava drizzled with local honey. Rooftop terrace with ocean views.",
                OwnerId = owner.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-25),
                UpdatedAt = DateTime.UtcNow.AddDays(-25),
                RestaurantCuisines = new List<RestaurantCuisine>
                {
                    new() { CuisineId = cuisines["Mediterranean"] },
                    new() { CuisineId = cuisines["Greek"] }
                }
            },
            new()
            {
                Title = "Seoul Kitchen",
                PreviewImageUrl = "https://images.unsplash.com/photo-1498654896293-37aacf113fd9?w=800&q=80",
                Location = "66 Gangnam Road, Las Vegas, NV",
                Description = "Korean BBQ and traditional dishes in a lively, social atmosphere. Cook marinated galbi and samgyeopsal at your table over smokeless grills. An extensive banchan spread accompanies every meal, with soju and makgeolli cocktails to match.",
                OwnerId = owner.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-20),
                UpdatedAt = DateTime.UtcNow.AddDays(-20),
                RestaurantCuisines = new List<RestaurantCuisine>
                {
                    new() { CuisineId = cuisines["Korean"] }
                }
            },
            new()
            {
                Title = "Pho Saigon",
                PreviewImageUrl = "https://images.unsplash.com/photo-1503764654157-72d979d9af2f?w=800&q=80",
                Location = "28 Ho Chi Minh Ave, Portland, OR",
                Description = "Soul-warming Vietnamese pho simmered for 24 hours with star anise, cinnamon, and beef bones. Beyond pho, our bánh mì, bún bò Huế, and fresh spring rolls keep regulars coming back daily. Quick service, generous portions, great value.",
                OwnerId = owner.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-15),
                UpdatedAt = DateTime.UtcNow.AddDays(-15),
                RestaurantCuisines = new List<RestaurantCuisine>
                {
                    new() { CuisineId = cuisines["Vietnamese"] }
                }
            },
            new()
            {
                Title = "Casa Brazuca",
                PreviewImageUrl = "https://images.unsplash.com/photo-1558030006-450675393462?w=800&q=80",
                Location = "180 Copacabana Drive, Dallas, TX",
                Description = "Brazilian churrascaria experience featuring unlimited cuts of fire-roasted meats carved tableside by our passadores. The salad bar alone boasts over 40 items including hearts of palm, quail eggs, and fresh cheeses. Caipirinhas mixed to order.",
                OwnerId = owner.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-10),
                UpdatedAt = DateTime.UtcNow.AddDays(-10),
                RestaurantCuisines = new List<RestaurantCuisine>
                {
                    new() { CuisineId = cuisines["Brazilian"] }
                }
            }
        };

        db.Restaurants.AddRange(restaurants);
        await db.SaveChangesAsync();

        // --- Reviews ---
        var reviews = new List<Review>
        {
            // La Bella Italia
            new() { RestaurantId = restaurants[0].Id, ReviewerId = alice.Id, Rating = 5, Comment = "Absolutely incredible pasta! The carbonara was the best I've ever had outside of Rome. Cozy atmosphere and the staff were so welcoming. Will definitely be back.", CreatedAt = DateTime.UtcNow.AddDays(-20) },
            new() { RestaurantId = restaurants[0].Id, ReviewerId = bob.Id, Rating = 4, Comment = "Great food and lovely ambiance. The pizza dough is perfectly charred. Service was a little slow on a busy Saturday night but the quality made up for it.", CreatedAt = DateTime.UtcNow.AddDays(-10) },
            new() { RestaurantId = restaurants[0].Id, ReviewerId = carol.Id, Rating = 5, Comment = "The tiramisu is to die for! Every dish was fresh and bursting with flavour. Best Italian in the city by far.", CreatedAt = DateTime.UtcNow.AddDays(-5) },

            // Dragon Palace
            new() { RestaurantId = restaurants[1].Id, ReviewerId = alice.Id, Rating = 5, Comment = "The dim sum brunch is an absolute must. We ordered at least 15 different items and everything was flawless. The har gow was silky and the char siu bao was pillowy perfection.", CreatedAt = DateTime.UtcNow.AddDays(-18) },
            new() { RestaurantId = restaurants[1].Id, ReviewerId = bob.Id, Rating = 4, Comment = "Very authentic Cantonese food. The Peking duck was crispy and the spring rolls were light and crispy. Can get busy on weekends so book in advance.", CreatedAt = DateTime.UtcNow.AddDays(-8) },

            // Sakura Garden
            new() { RestaurantId = restaurants[2].Id, ReviewerId = bob.Id, Rating = 5, Comment = "The omakase experience here is world-class. Chef Kenji's selection was creative and every piece of nigiri melted in my mouth. The wagyu course was phenomenal.", CreatedAt = DateTime.UtcNow.AddDays(-22) },
            new() { RestaurantId = restaurants[2].Id, ReviewerId = carol.Id, Rating = 5, Comment = "Stunning sushi. The fish is incredibly fresh — you can really taste the quality. The tonkotsu ramen is also exceptional. A true gem.", CreatedAt = DateTime.UtcNow.AddDays(-12) },

            // El Toro Loco
            new() { RestaurantId = restaurants[3].Id, ReviewerId = alice.Id, Rating = 4, Comment = "The birria tacos are life-changing. Rich, deeply flavoured and the consommé for dipping was perfect. Margaritas are strong and well balanced. Live music on Friday was a bonus!", CreatedAt = DateTime.UtcNow.AddDays(-16) },
            new() { RestaurantId = restaurants[3].Id, ReviewerId = carol.Id, Rating = 3, Comment = "Good flavours but the wait time was quite long even with a reservation. The tacos were worth it but the service needs improvement. Would try again on a quieter night.", CreatedAt = DateTime.UtcNow.AddDays(-7) },

            // Spice Route
            new() { RestaurantId = restaurants[4].Id, ReviewerId = bob.Id, Rating = 5, Comment = "The butter chicken here redefined the dish for me — so rich and velvety. The naan straight from the tandoor is incredible. Staff are knowledgeable about the spice levels too.", CreatedAt = DateTime.UtcNow.AddDays(-14) },
            new() { RestaurantId = restaurants[4].Id, ReviewerId = alice.Id, Rating = 4, Comment = "Fantastic variety across all regions of India. The lamb rogan josh was deeply spiced and the biryani was aromatic. A little pricey but worth it for a special occasion.", CreatedAt = DateTime.UtcNow.AddDays(-6) },

            // Le Petit Bistro
            new() { RestaurantId = restaurants[5].Id, ReviewerId = carol.Id, Rating = 5, Comment = "Transported me straight to Paris. The duck confit was perfectly rendered and the crème brûlée crust shattered exactly as it should. Intimate, romantic setting.", CreatedAt = DateTime.UtcNow.AddDays(-19) },
            new() { RestaurantId = restaurants[5].Id, ReviewerId = bob.Id, Rating = 4, Comment = "Classic French done with real care and skill. The escargot was garlicky and buttery, the wine list is excellent. A bit formal but that's part of the charm.", CreatedAt = DateTime.UtcNow.AddDays(-9) },

            // The Burger Joint
            new() { RestaurantId = restaurants[6].Id, ReviewerId = alice.Id, Rating = 4, Comment = "Genuinely the best burger I've had. The grass-fed beef patty had great flavour and the brioche bun held everything together perfectly. Truffle fries are addictive.", CreatedAt = DateTime.UtcNow.AddDays(-11) },
            new() { RestaurantId = restaurants[6].Id, ReviewerId = carol.Id, Rating = 3, Comment = "Solid burgers but nothing mind-blowing for the price point. The milkshakes are fantastic though — thick and creamy. Good spot for a casual meal.", CreatedAt = DateTime.UtcNow.AddDays(-4) },

            // Thai Orchid
            new() { RestaurantId = restaurants[7].Id, ReviewerId = bob.Id, Rating = 5, Comment = "The green curry is absolutely sensational — perfectly balanced heat, creaminess and freshness. The mango sticky rice is the best dessert I've had anywhere. Authentic flavours throughout.", CreatedAt = DateTime.UtcNow.AddDays(-17) },
            new() { RestaurantId = restaurants[7].Id, ReviewerId = alice.Id, Rating = 5, Comment = "We've been coming here for years and the quality never drops. The pad thai is consistently perfect and the staff are incredibly warm. Our favourite neighbourhood restaurant.", CreatedAt = DateTime.UtcNow.AddDays(-3) },

            // Mediterranean Breeze
            new() { RestaurantId = restaurants[8].Id, ReviewerId = carol.Id, Rating = 4, Comment = "The rooftop views are stunning and the food matches up. Grilled octopus was tender and smoky, the hummus was silky smooth. Great spot for a date night.", CreatedAt = DateTime.UtcNow.AddDays(-13) },
            new() { RestaurantId = restaurants[8].Id, ReviewerId = bob.Id, Rating = 5, Comment = "Fresh, bright and utterly delicious. The mezze platter could feed four and everything was outstanding. The slow-roasted lamb was the highlight. Will be back soon.", CreatedAt = DateTime.UtcNow.AddDays(-6) },

            // Seoul Kitchen
            new() { RestaurantId = restaurants[9].Id, ReviewerId = alice.Id, Rating = 5, Comment = "Korean BBQ doesn't get better than this. The galbi marinade is incredible and cooking at the table is so fun. The banchan spread was generous and delicious.", CreatedAt = DateTime.UtcNow.AddDays(-9) },
            new() { RestaurantId = restaurants[9].Id, ReviewerId = carol.Id, Rating = 4, Comment = "Great BBQ experience. The samgyeopsal was crispy and flavourful. Soju cocktails were creative and refreshing. Gets very smoky though — be prepared for your clothes to smell!", CreatedAt = DateTime.UtcNow.AddDays(-3) },

            // Pho Saigon
            new() { RestaurantId = restaurants[10].Id, ReviewerId = bob.Id, Rating = 5, Comment = "The 24-hour broth is absolutely worth it — deeply rich and complex. Best pho I've had outside of Vietnam. Huge portions and very reasonable prices. A true hidden gem.", CreatedAt = DateTime.UtcNow.AddDays(-7) },
            new() { RestaurantId = restaurants[10].Id, ReviewerId = alice.Id, Rating = 4, Comment = "Consistently good pho and the bánh mì are excellent. It can get very busy at lunch but the queue moves quickly. Great value for money.", CreatedAt = DateTime.UtcNow.AddDays(-2) },

            // Casa Brazuca
            new() { RestaurantId = restaurants[11].Id, ReviewerId = carol.Id, Rating = 4, Comment = "An incredible meat feast! The passadores kept coming with different cuts all evening. The picanha was my favourite. Salad bar is surprisingly impressive too. Come hungry.", CreatedAt = DateTime.UtcNow.AddDays(-5) },
            new() { RestaurantId = restaurants[11].Id, ReviewerId = bob.Id, Rating = 5, Comment = "One of the best dining experiences I've had. Unlimited quality meat, fantastic service and the caipirinhas were spot on. Perfect for celebrating a special occasion.", CreatedAt = DateTime.UtcNow.AddDays(-1) },
        };

        db.Reviews.AddRange(reviews);
        await db.SaveChangesAsync();
    }

    private static async Task<ApplicationUser> GetOrCreateUser(
        UserManager<ApplicationUser> userManager,
        ApplicationUser user,
        string password,
        string role)
    {
        var existing = await userManager.FindByEmailAsync(user.Email!);
        if (existing != null) return existing;

        await userManager.CreateAsync(user, password);
        await userManager.AddToRoleAsync(user, role);
        return user;
    }
}
