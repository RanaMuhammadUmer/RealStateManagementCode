using RealStateManagement.Domain.Entities.Common.Enums;
using RealStateManagement.Domain.Entities.RealState;
using RealStateManagement.Infrastructure.Common.Persistence;

namespace RealStateManagement.Infrastructure.Common.Seeder
{
    public class PropertySeeder
    {
        private readonly RealStateManagementDbContext _context;

        private readonly Random _random = new();

        private readonly string[] _descriptions =
        {
            "A stunning property with modern design and spacious layout.",
            "Perfect family home located near schools and parks.",
            "Luxury apartment with breathtaking city views.",
            "Cozy house with a large backyard and garden.",
            "Recently renovated property with top-notch amenities.",
            "Affordable home in a quiet neighborhood.",
            "Spacious property ideal for entertaining guests.",
            "Modern kitchen and updated bathrooms included."
        };
        public PropertySeeder(RealStateManagementDbContext context)
        {
            _context = context;
        }

        public async Task SeedPropertiesAsync()
        {
            if (_context.Properties.Any())
                return;

            var properties = Enumerable.Range(1, 35).Select(i => new Property
            (
                 title: $"Beautiful Property {i}",
                 description: _descriptions[_random.Next(_descriptions.Length)],
                 address: $"{i + 100} Main St, City, State {i + 10000}",
                 type: _random.NextDouble() > 0.5 ? PropertyType.Sale : PropertyType.Rent,
                price: _random.Next(200000, 1200000), // 200k - 1.2M
                bedRoom: (sbyte)_random.Next(1, 6), // 1-5
                bathRoom: (sbyte)_random.Next(1, 5), // 1-4
                carSpot: (sbyte)_random.Next(0, 3) // 0-2
            )).ToList();

            _context.Properties.AddRange(properties);
            await _context.SaveChangesAsync();
        }
    }
}
