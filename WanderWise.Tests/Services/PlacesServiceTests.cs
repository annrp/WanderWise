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
        public void GetAllPlaces_ReturnsListOfPlaces()
        {
            // Arrange
            var places = new List<Place>
            {
                new Place { Id = 1, Name = "Place 1", Description = "Description 1", Category = "Category 1", City = "City 1" },
                new Place { Id = 2, Name = "Place 2", Description = "Description 2", Category = "Category 2", City = "City 2" }
            };

            _mockRepository.Setup(mockRepo => mockRepo.GetAllPlaces()).Returns(places);

            //Act
            var result = _placesService.GetAllPlaces();

            //Assert
            _mockRepository.Verify(mockRepo => mockRepo.GetAllPlaces(), Times.Once);
            Assert.Equal(2, result.Count);
            Assert.Equal("Place 1", result[0].Name);
            Assert.Equal("Place 2", result[1].Name);
        }

        [Fact]
        public void GetPlaceById_ReturnsPlace_IfExists()
        {
            //Arrange
            var place = new Place { Id = 1, Name = "Place 1", Description = "Description 1", Category = "Category 1", City = "City 1" };
            _mockRepository.Setup(repo => repo.GetPlaceById(1)).Returns(place);

            //Act
            var result = _placesService.GetPlaceById(1);

            //Assert
            _mockRepository.Verify(repo => repo.GetPlaceById(1), Times.Once);
            Assert.NotNull(result);
            Assert.Equal("Place 1", result.Name);
        }

        [Fact]
        public void GetPlaceById_ReturnsNull_IfPlaceNotExists()
        {
            //Arrange
            _mockRepository.Setup(repo => repo.GetPlaceById(9)).Returns((Place?)null);
            //Act
            var result = _placesService.GetPlaceById(9);
            //Assert
            _mockRepository.Verify(repo => repo.GetPlaceById(9), Times.Once);
            Assert.Null(result);
        }

        [Fact]
        public void AddPlace_AddsNewPlace()
        {
            //Arrange
            var newPlace = new Place { Id = 3, Name = "Paris", Description = "Description 3", Category = "Category 3", City = "City 3" };
            //Act
            var result =_placesService.AddPlace(newPlace);
            //Assert
            _mockRepository.Verify(repo => repo.AddPlace(newPlace), Times.Once);
            Assert.Same(newPlace, result);

        }

        [Fact]
        public void DeletePlace_ReturnsTrue_IfDeleted()
        {
            //Arrange
            _mockRepository.Setup(re => re.DeletePlace(1)).Returns(true);

            //Act
            var result = _placesService.DeletePlace(1);

            //Assert
            _mockRepository.Verify(repo => repo.DeletePlace(1), Times.Once);
            Assert.True(result);
        }

        [Fact]
        public void DeletePlace_ReturnsFalse_IfNotExists()
        {
            //Arrange
            _mockRepository.Setup(re => re.DeletePlace(9)).Returns(false);
            //Act
            var result = _placesService.DeletePlace(9);
            //Assert
            _mockRepository.Verify(repo => repo.DeletePlace(9), Times.Once);
            Assert.False(result);
        }
    }
}
