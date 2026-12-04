using WanderWise.Interfaces;
using WanderWise.Models;

namespace WanderWise.Services
{
    public class PlacesService : IPlaceService
    {
        // Constructor dependecy injection for the repository
        private readonly IPlaceRepository _placeRepo;

        public PlacesService(IPlaceRepository placeRepo)
        {
            _placeRepo = placeRepo;
        }

        public List<Place> GetAllPlaces()
        {
            return _placeRepo.GetAllPlaces();
        }

        public Place? GetPlaceById(int id)
        {
            return _placeRepo.GetPlaceById(id);
        }

        public Place AddPlace(Place place)
        {
            _placeRepo.AddPlace(place);
            return place;
        }
        public bool DeletePlace(int id)
        {
            return _placeRepo.DeletePlace(id);
        }
    }
}
