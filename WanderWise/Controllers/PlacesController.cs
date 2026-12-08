using Microsoft.AspNetCore.Mvc;
using WanderWise.Models;
using WanderWise.DTO;
using WanderWise.Interfaces;

namespace WanderWise.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlacesController : ControllerBase
    {
       private readonly IPlaceService _placeService;

        public PlacesController(IPlaceService placeService)
        {
            _placeService = placeService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Place>>> GetAllPlaces()
        {
            var places = await _placeService.GetAllPlacesAsync();
            return Ok(places);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Place>> GetPlaceById(int id)
        {
            var place = await _placeService.GetPlaceByIdAsync(id);
            if (place == null)
            {
                return NotFound();
            }
            return Ok(place);
        }

        [HttpPost]
        public async Task<ActionResult<Place>> CreatePlace([FromBody] CreatePlaceRequest request)
        {
            var createdPlace = await _placeService.AddPlaceAsync(new Place
            {
                Name = request.Name,
                Description = request.Description,
                Category = request.Category,
                City = request.City
            });

            return CreatedAtAction(nameof(GetPlaceById), new { id = createdPlace.Id }, createdPlace);

        }
        // client sends create place req, controller maps DTO to model, calls service to add place, service calls repo to add place, repo generates id and adds place to in memory list
        // then returns the created place back to the controller,
        // which returns it to the client with a 201 Created status code and the location of the new resource in the response headers.

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeletePlace(int id)
        {
            var deleted = await _placeService.DeletePlaceAsync(id);
            if (!deleted)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
