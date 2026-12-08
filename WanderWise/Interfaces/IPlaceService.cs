using WanderWise.Models;
namespace WanderWise.Interfaces
{
    public interface IPlaceService
    {
        Task<List<Place>> GetAllPlacesAsync();
        Task<Place?> GetPlaceByIdAsync(int id);
        Task<Place> AddPlaceAsync(Place place);
        Task<bool> DeletePlaceAsync(int id);
    }
}
