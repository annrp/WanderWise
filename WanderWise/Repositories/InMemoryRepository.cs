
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

        public void AddPlace(Place place)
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
        }

        public bool DeletePlace(int id)
        {
            var place = _places.FirstOrDefault(p => p.Id == id);
            if (place == null)
            {
                return false;
            }
            _places.Remove(place);
            return true;
        }

        public List<Place> GetAllPlaces()
        {
           return _places.ToList();
        }

        public Place? GetPlaceById(int id)
        {
            var place = _places.FirstOrDefault(p => p.Id == id);
            if (place == null)
            {
                return null;
            }
            return place;
        }
    }
}
