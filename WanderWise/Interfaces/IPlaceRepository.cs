using WanderWise.Models;

namespace WanderWise.Interfaces
{
    public interface IPlaceRepository
    {
        List<Place> GetAllPlaces();
        Place? GetPlaceById(int id);
        void AddPlace(Place place);
        bool DeletePlace(int id);
    }
}
