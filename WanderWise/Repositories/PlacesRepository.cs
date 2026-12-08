using WanderWise.Data;
using WanderWise.Interfaces;
using WanderWise.Migrations;
using WanderWise.Models;
using Microsoft.EntityFrameworkCore;

namespace WanderWise.Repositories
{
    public class PlacesRepository : IPlaceRepository
    {
        private readonly ApplicationDbContext _context;

        public PlacesRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Place> AddPlaceAsync(Place place)
        {
            await _context.Places.AddAsync(place);
            await _context.SaveChangesAsync();

            return place; // Return the added place after saving changes
        }

        public async Task<bool> DeletePlaceAsync(int id)
        {
            var place = await _context.Places.FindAsync(id);
            if (place == null)
            {
                return false; // Place not found
            }
            _context.Places.Remove(place);
            await _context.SaveChangesAsync(); // Save changes to the database after removing the place
            return true; // Place deleted successfully
        }
        

        public Task<List<Place>> GetAllPlacesAsync()
        {
            return _context.Places.ToListAsync();
            // Why we don't use await here is because we are returning the Task<List<Place>> directly, and the caller can await it if needed.
            // This allows for better performance and flexibility in handling asynchronous operations.
        }

        public Task<Place?> GetPlaceByIdAsync(int id)
        {
            return _context.Places.FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}
