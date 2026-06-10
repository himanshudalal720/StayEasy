using CatalogService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CatalogService.Infrastructure.Data;

public static class CatalogDataSeeder
{
    public static async Task SeedAsync(CatalogDbContext context)
    {
        if (await context.Hotels.AnyAsync())
        {
            // Update image URLs for existing hotels that have no image
            await UpdateImagesAsync(context);
            return;
        }

        var hotels = BuildHotels();
        await context.Hotels.AddRangeAsync(hotels);
        await context.SaveChangesAsync();
    }

    private static async Task UpdateImagesAsync(CatalogDbContext context)
    {
        var imageMap = GetImageMap();
        foreach (var (name, url) in imageMap)
        {
            await context.Hotels
                .Where(h => h.Name == name && (h.ImageUrl == null || h.ImageUrl == ""))
                .ExecuteUpdateAsync(s => s.SetProperty(h => h.ImageUrl, url));
        }
    }

    private static Dictionary<string, string> GetImageMap() => new()
    {
        ["The Taj Mahal Palace"]   = "https://images.unsplash.com/photo-1566737236500-c8ac43014a67?w=800&q=80",
        ["The Leela Palace"]       = "https://images.unsplash.com/photo-1551882547-ff40c63fe5fa?w=800&q=80",
        ["ITC Grand Chola"]        = "https://images.unsplash.com/photo-1542314831-068cd1dbfeeb?w=800&q=80",
        ["The Oberoi Udaivilas"]   = "https://images.unsplash.com/photo-1571896349842-33c89424de2d?w=800&q=80",
        ["Taj Lake Palace"]        = "https://images.unsplash.com/photo-1520250497591-112f2f40a3f4?w=800&q=80",
        ["Rambagh Palace"]         = "https://images.unsplash.com/photo-1584132967334-10e028bd69f7?w=800&q=80",
        ["The Oberoi Amarvilas"]   = "https://images.unsplash.com/photo-1564501049412-61c2a3083791?w=800&q=80",
        ["Taj Falaknuma Palace"]   = "https://images.unsplash.com/photo-1578683010236-d716f9a3f461?w=800&q=80",
        ["The Oberoi"]             = "https://images.unsplash.com/photo-1455587734955-081b22074882?w=800&q=80",
        ["ITC Maurya"]             = "https://images.unsplash.com/photo-1496417263034-38ec4f0b665a?w=800&q=80",
        ["The Imperial"]           = "https://images.unsplash.com/photo-1445019980597-93fa8acb246c?w=800&q=80",
        ["Taj Coromandel"]         = "https://images.unsplash.com/photo-1611892440504-42a792e24d32?w=800&q=80",
        ["JW Marriott Hotel"]      = "https://images.unsplash.com/photo-1618773928121-c32242e63f39?w=800&q=80",
        ["The Leela Kovalam"]      = "https://images.unsplash.com/photo-1540541338537-1220059af4dc?w=800&q=80",
    };

    private static List<Hotel> BuildHotels()
    {
        var images = GetImageMap();

        return new List<Hotel>
        {
            CreateHotel("The Taj Mahal Palace", "Mumbai", "Maharashtra",
                "An iconic luxury hotel overlooking the Gateway of India, blending Moorish, Oriental and Florentine styles.",
                "Apollo Bunder, Colaba", 18.9217, 72.8330, 5,
                images["The Taj Mahal Palace"],
                new[] { "Standard", "Deluxe Sea View", "Presidential Suite" },
                new[] { 8500m, 15000m, 85000m },
                new[] { "WiFi", "Pool", "Spa", "Gym", "Restaurant", "Bar" }),

            CreateHotel("The Leela Palace", "New Delhi", "Delhi",
                "A palatial luxury hotel in the heart of New Delhi, inspired by the grandeur of Lutyens' Delhi.",
                "Diplomatic Enclave, Chanakyapuri", 28.5933, 77.1681, 5,
                images["The Leela Palace"],
                new[] { "Deluxe Room", "Premier Room", "Royal Suite" },
                new[] { 12000m, 18000m, 95000m },
                new[] { "WiFi", "Pool", "Spa", "Gym", "Concierge", "Valet Parking" }),

            CreateHotel("ITC Grand Chola", "Chennai", "Tamil Nadu",
                "A magnificent tribute to the Chola dynasty, this luxury hotel is a masterpiece of South Indian architecture.",
                "Mount Road, Guindy", 13.0108, 80.2206, 5,
                images["ITC Grand Chola"],
                new[] { "Executive Room", "ITC One Room", "Grand Suite" },
                new[] { 9000m, 14000m, 70000m },
                new[] { "WiFi", "Pool", "Spa", "Gym", "Restaurant", "Business Center" }),

            CreateHotel("The Oberoi Udaivilas", "Udaipur", "Rajasthan",
                "Set on the banks of Lake Pichola, this palatial hotel offers breathtaking views of the Aravalli hills.",
                "Haridasji Ki Magri, Mulla Talai", 24.5765, 73.6837, 5,
                images["The Oberoi Udaivilas"],
                new[] { "Premier Room", "Luxury Room", "Kohinoor Suite" },
                new[] { 35000m, 55000m, 200000m },
                new[] { "WiFi", "Pool", "Spa", "Gym", "Boat Rides", "Yoga" }),

            CreateHotel("Taj Lake Palace", "Udaipur", "Rajasthan",
                "A floating marble palace in the middle of Lake Pichola, one of the most romantic hotels in the world.",
                "Lake Pichola", 24.5756, 73.6806, 5,
                images["Taj Lake Palace"],
                new[] { "Luxury Room", "Grand Royal Suite", "Royal Suite" },
                new[] { 30000m, 60000m, 180000m },
                new[] { "WiFi", "Pool", "Spa", "Boat Transfer", "Cultural Shows", "Restaurant" }),

            CreateHotel("Rambagh Palace", "Jaipur", "Rajasthan",
                "Once the residence of the Maharaja of Jaipur, this jewel of Jaipur is set in 47 acres of lush gardens.",
                "Bhawani Singh Road", 26.8985, 75.8058, 5,
                images["Rambagh Palace"],
                new[] { "Luxury Room", "Palace Room", "Grand Presidential Suite" },
                new[] { 20000m, 35000m, 150000m },
                new[] { "WiFi", "Pool", "Spa", "Gym", "Polo", "Heritage Walk" }),

            CreateHotel("The Oberoi Amarvilas", "Agra", "Uttar Pradesh",
                "Every room offers an unobstructed view of the Taj Mahal, just 600 metres away.",
                "Taj East Gate Road", 27.1680, 78.0490, 5,
                images["The Oberoi Amarvilas"],
                new[] { "Premier Room", "Luxury Room", "Kohinoor Suite" },
                new[] { 28000m, 45000m, 175000m },
                new[] { "WiFi", "Pool", "Spa", "Gym", "Taj View Terrace", "Restaurant" }),

            CreateHotel("The Leela Palace", "Bengaluru", "Karnataka",
                "A grand palace hotel in the heart of Bengaluru's business district, blending royal heritage with modern luxury.",
                "23 Airport Road, Kodihalli", 12.9600, 77.6483, 5,
                images["The Leela Palace"],
                new[] { "Deluxe Room", "Club Room", "Royal Suite" },
                new[] { 10000m, 16000m, 80000m },
                new[] { "WiFi", "Pool", "Spa", "Gym", "Restaurant", "Lounge" }),

            CreateHotel("Taj Falaknuma Palace", "Hyderabad", "Telangana",
                "Perched 2000 feet above Hyderabad, this palace was once the residence of the Nizam of Hyderabad.",
                "Engine Bowli, Falaknuma", 17.3316, 78.4678, 5,
                images["Taj Falaknuma Palace"],
                new[] { "Luxury Room", "Palace Suite", "Nizam Suite" },
                new[] { 25000m, 50000m, 160000m },
                new[] { "WiFi", "Pool", "Spa", "Horse Carriage", "Vintage Cars", "Billiards" }),

            CreateHotel("The Oberoi", "Mumbai", "Maharashtra",
                "An iconic address on Nariman Point offering stunning views of the Arabian Sea and Marine Drive.",
                "Nariman Point", 18.9270, 72.8205, 5,
                images["The Oberoi"],
                new[] { "Premier Room", "Luxury Room", "Kohinoor Suite" },
                new[] { 18000m, 28000m, 120000m },
                new[] { "WiFi", "Pool", "Spa", "Gym", "Sea View", "Restaurant" }),

            CreateHotel("ITC Maurya", "New Delhi", "Delhi",
                "A landmark luxury hotel in New Delhi, home to the legendary Bukhara restaurant.",
                "Sardar Patel Marg, Diplomatic Enclave", 28.5975, 77.1734, 5,
                images["ITC Maurya"],
                new[] { "Executive Room", "ITC One Room", "Presidential Suite" },
                new[] { 11000m, 17000m, 90000m },
                new[] { "WiFi", "Pool", "Spa", "Gym", "Bukhara Restaurant", "Business Center" }),

            CreateHotel("The Imperial", "New Delhi", "Delhi",
                "A heritage hotel built in 1931, The Imperial is a living museum of colonial-era grandeur.",
                "Janpath Lane, Connaught Place", 28.6286, 77.2195, 5,
                images["The Imperial"],
                new[] { "Classic Room", "Imperial Room", "Maharaja Suite" },
                new[] { 13000m, 20000m, 100000m },
                new[] { "WiFi", "Pool", "Spa", "Gym", "Art Gallery", "Heritage Walk" }),

            CreateHotel("Taj Coromandel", "Chennai", "Tamil Nadu",
                "A landmark luxury hotel in the heart of Chennai, known for its impeccable service and fine dining.",
                "37 Mahatma Gandhi Road, Nungambakkam", 13.0569, 80.2520, 5,
                images["Taj Coromandel"],
                new[] { "Superior Room", "Deluxe Room", "Presidential Suite" },
                new[] { 8000m, 12000m, 65000m },
                new[] { "WiFi", "Pool", "Spa", "Gym", "Restaurant", "Bar" }),

            CreateHotel("JW Marriott Hotel", "Bengaluru", "Karnataka",
                "A contemporary luxury hotel in the heart of Bengaluru, offering world-class amenities and dining.",
                "24/1 Vittal Mallya Road", 12.9716, 77.5946, 5,
                images["JW Marriott Hotel"],
                new[] { "Deluxe Room", "Executive Room", "Presidential Suite" },
                new[] { 9500m, 14500m, 75000m },
                new[] { "WiFi", "Pool", "Spa", "Gym", "Restaurant", "Rooftop Bar" }),

            CreateHotel("The Leela Kovalam", "Kovalam", "Kerala",
                "A cliff-top resort overlooking the Arabian Sea, offering a perfect blend of luxury and Kerala's natural beauty.",
                "Kovalam Beach Road", 8.4006, 76.9784, 5,
                images["The Leela Kovalam"],
                new[] { "Sea View Room", "Pool Villa", "Presidential Suite" },
                new[] { 12000m, 25000m, 90000m },
                new[] { "WiFi", "Pool", "Spa", "Ayurveda", "Beach Access", "Water Sports" }),
        };
    }

    private static Hotel CreateHotel(
        string name, string city, string state, string description,
        string address, double lat, double lng, int stars,
        string imageUrl,
        string[] roomNames, decimal[] prices, string[] amenityNames)
    {
        var hotel = new Hotel
        {
            HotelId     = Guid.NewGuid(),
            Name        = name,
            City        = city,
            State       = state,
            Country     = "India",
            Description = description,
            Address     = address,
            Latitude    = lat,
            Longitude   = lng,
            StarRating  = stars,
            ImageUrl    = imageUrl,
            IsActive    = true,
            CreatedAt   = DateTime.UtcNow
        };

        for (int i = 0; i < roomNames.Length; i++)
        {
            hotel.RoomTypes.Add(new RoomType
            {
                RoomTypeId    = Guid.NewGuid(),
                HotelId       = hotel.HotelId,
                Name          = roomNames[i],
                Description   = $"{roomNames[i]} at {name} — luxurious comfort with premium amenities.",
                PricePerNight = prices[i],
                MaxOccupancy  = i == roomNames.Length - 1 ? 4 : 2,
                TotalRooms    = i == roomNames.Length - 1 ? 2 : 20,
                IsAvailable   = true
            });
        }

        foreach (var a in amenityNames)
        {
            hotel.Amenities.Add(new Amenity
            {
                AmenityId = Guid.NewGuid(),
                HotelId   = hotel.HotelId,
                Name      = a
            });
        }

        return hotel;
    }
}
