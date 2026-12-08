
using WanderWise.Interfaces;
using WanderWise.Models;

namespace WanderWise.Repositories
{
    public class InMemoryRepository : IPlaceRepository
    {
        private static readonly List<Place> _places = new()
        {
            new Place
            {
                Id = 1,
                Name = "Paris",
                Description = "The capital city of France, known for its art, fashion, and culture.",
                Category = "City",
                City = "Paris"
            },
            new Place
            {
                Id = 2,
                Name = "Grand Canyon",
                Description = "A natural wonder in Arizona, USA, known for its breathtaking views and hiking trails.",
                Category = "Natural Wonder",
                City = "Grand Canyon"
            },
            new Place
            {
                Id = 3,
                Name = "Old Montreal",
                Description = "A historic city in Quebec, Canada, known for its French colonial architecture and vibrant culture.",
                Category = "City",
                City = "Montreal"
            }

        };

        public Task<Place> AddPlaceAsync(Place place)
        {
            var id = _places.Count == 0? 1 : _places.Max(p => p.Id) + 1;
            var newPlace = new Place
            {
                Id = id,
                Name = place.Name,
                Description = place.Description,
                Category = place.Category,
                City = place.City
            };
            _places.Add(newPlace);
            return Task.FromResult(newPlace);
        }

        public Task<bool> DeletePlaceAsync(int id)
        {
            var place = _places.FirstOrDefault(p => p.Id == id);
            if (place == null)
            {
                return Task.FromResult(false);
            }
            _places.Remove(place);
            return Task.FromResult(true);
        }

        public Task<List<Place>> GetAllPlacesAsync()
        {
            return Task.FromResult(_places.ToList());
        }

        public Task<Place?> GetPlaceByIdAsync(int id)
        {
            var place = _places.FirstOrDefault(p => p.Id == id);

            return Task.FromResult(place);
        }
    }
}
