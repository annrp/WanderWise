using Moq;
using WanderWise.Interfaces;
using WanderWise.Models;
using WanderWise.Services;

namespace WanderWise.Tests.Services
{
    public class PlacesServiceTests
    {
        private readonly Mock<IPlaceRepository> _mockRepository;
        private readonly PlacesService _placesService;

        public PlacesServiceTests()
        {
            _mockRepository = new Mock<IPlaceRepository>();
            _placesService = new PlacesService(_mockRepository.Object); // injecting the mock repository into the service via constructor
        }

        [Fact]
        public async Task GetAllPlaces_ReturnsListOfPlaces()
        {
            // Arrange
            var places = new List<Place>
            {
                new Place { Id = 1, Name = "Place 1", Description = "Description 1", Category = "Category 1", City = "City 1" },
                new Place { Id = 2, Name = "Place 2", Description = "Description 2", Category = "Category 2", City = "City 2" }
            };

            _mockRepository.Setup(mockRepo => mockRepo.GetAllPlacesAsync()).ReturnsAsync(places);

            //Act
            var result = await _placesService.GetAllPlacesAsync();

            //Assert
            _mockRepository.Verify(mockRepo => mockRepo.GetAllPlacesAsync(), Times.Once);
            Assert.Equal(2, result.Count);
            Assert.Equal("Place 1", result[0].Name);
            Assert.Equal("Place 2", result[1].Name);
        }

        [Fact]
        public async Task GetPlaceById_ReturnsPlace_IfExists()
        {
            //Arrange
            var place = new Place { Id = 1, Name = "Place 1", Description = "Description 1", Category = "Category 1", City = "City 1" };
            _mockRepository.Setup(repo => repo.GetPlaceByIdAsync(1)).ReturnsAsync(place);

            //Act
            var result = await _placesService.GetPlaceByIdAsync(1);

            //Assert
            _mockRepository.Verify(repo => repo.GetPlaceByIdAsync(1), Times.Once);
            Assert.NotNull(result);
            Assert.Equal("Place 1", result.Name);
        }

        [Fact]
        public async Task GetPlaceById_ReturnsNull_IfPlaceNotExists()
        {
            //Arrange
            _mockRepository.Setup(repo => repo.GetPlaceByIdAsync(9)).ReturnsAsync((Place?)null);
            //Act
            var result = await _placesService.GetPlaceByIdAsync(9);
            //Assert
            _mockRepository.Verify(repo => repo.GetPlaceByIdAsync(9), Times.Once);
            Assert.Null(result);
        }

        [Fact]
        public async Task AddPlace_AddsNewPlace()
        {
            //Arrange
            var newPlace = new Place { Id = 3, Name = "Paris", Description = "Description 3", Category = "Category 3", City = "City 3" };
            _mockRepository.Setup(repo => repo.AddPlaceAsync(newPlace)).ReturnsAsync(newPlace);
            //Act
            var result = await _placesService.AddPlaceAsync(newPlace);
            //Assert
            _mockRepository.Verify(repo => repo.AddPlaceAsync(newPlace), Times.Once);
            Assert.Same(newPlace, result);

        }

        [Fact]
        public async Task DeletePlace_ReturnsTrue_IfDeleted()
        {
            //Arrange
            _mockRepository.Setup(re => re.DeletePlaceAsync(1)).ReturnsAsync(true);

            //Act
            var result = await _placesService.DeletePlaceAsync(1);

            //Assert
            _mockRepository.Verify(repo => repo.DeletePlaceAsync(1), Times.Once);
            Assert.True(result);
        }

        [Fact]
        public async Task DeletePlace_ReturnsFalse_IfNotExists()
        {
            //Arrange
            _mockRepository.Setup(re => re.DeletePlaceAsync(9)).ReturnsAsync(false);
            //Act
            var result = await _placesService.DeletePlaceAsync(9);
            //Assert
            _mockRepository.Verify(repo => repo.DeletePlaceAsync(9), Times.Once);
            Assert.False(result);
        }
    }
}
