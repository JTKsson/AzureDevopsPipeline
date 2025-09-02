using APIServiceLibrary.DTO;
using APIServiceLibrary.Services;

namespace CarSimulator.Tests.APIServiceLibrary.Services
{
    [TestClass]
    public class APIServiceTests
    {
        [TestMethod]
        public async Task Driver_FirstName_IsNotNull()
        {
            //Arrange
            var service = new APIService();
            //Act
            var result = await service.GetOneDriver();
            //Assert
            var driver = result.Results[0];
            Assert.IsNotNull(driver.Name.First);
        }

        [TestMethod]
        public async Task Driver_LastName_IsNotNull()
        {
            var service = new APIService();
            //Act
            var result = await service.GetOneDriver();
            //Assert
            var driver = result.Results[0];
            Assert.IsNotNull(driver.Name.Last);
        }

        [TestMethod]
        public async Task Driver_Title_IsNotNull()
        {
            //Arrange
            var service = new APIService();
            //Act
            var result = await service.GetOneDriver();
            //Assert
            var driver = result.Results[0];
            Assert.IsNotNull(driver.Name.Title);
        }

        [TestMethod]
        public async Task Driver_City_IsNotNull()
        {
            //Arrange
            var service = new APIService();
            //Act
            var result = await service.GetOneDriver();
            //Assert
            var driver = result.Results[0];
            Assert.IsNotNull(driver.Location.City);
        }

        [TestMethod]
        public async Task Driver_Country_IsNotNull()
        {
            //Arrange
            var service = new APIService();
            //Act
            var result = await service.GetOneDriver();
            //Assert
            var driver = result.Results[0];
            Assert.IsNotNull(driver.Location.Country);
        }
    }
}
