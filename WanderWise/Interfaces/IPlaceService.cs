using WanderWise.Models;
namespace WanderWise.Interfaces
{
    public interface IPlaceService
    {
        List<Place> GetAllPlaces();
        Place? GetPlaceById(int id);
        Place AddPlace(Place place);
        bool DeletePlace(int id);
    }
}
