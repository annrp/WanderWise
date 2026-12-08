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

        public Task<List<Place>> GetAllPlacesAsync()
        {
            return  _placeRepo.GetAllPlacesAsync();
        }

        public Task<Place?> GetPlaceByIdAsync(int id)
        {
            return _placeRepo.GetPlaceByIdAsync(id);
        }

        public Task<Place> AddPlaceAsync(Place place)
        {
            return _placeRepo.AddPlaceAsync(place);
        }
        public Task<bool> DeletePlaceAsync(int id)
        {
            return _placeRepo.DeletePlaceAsync(id);
        }
    }
}
