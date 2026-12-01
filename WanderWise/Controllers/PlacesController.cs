using Microsoft.AspNetCore.Mvc;
using WanderWise.Models;

namespace WanderWise.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlacesController : ControllerBase
    {
        private readonly List<Place> _places = new()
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

        [HttpGet]
        public ActionResult<IEnumerable<Place>> GetAllPlaces()
        {
            return Ok(_places);
        }

        [HttpGet("{id}")]
        public ActionResult<Place> GetPlaceById(int id)
        {
            var place = _places.FirstOrDefault(p => p.Id == id);
            if(place == null)
            {
                return NotFound();
            }
            return Ok(place);
        }
    }
}
