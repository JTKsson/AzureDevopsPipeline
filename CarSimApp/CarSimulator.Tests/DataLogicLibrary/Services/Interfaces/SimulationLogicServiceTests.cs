using DataLogicLibrary.DTO;
using DataLogicLibrary.Services;

namespace CarSimulator.Tests.DataLogicLibrary.Services.Interfaces
{
    [TestClass]
    public class SimulationLogicServiceTests
    {        
        [TestMethod]
        public void GasValueDecrease_WhenTurningLeft()
        {
            //Arrange
            var service = new SimulationLogicService(null, _ => null);
            var userInput = 1;
            var currentStatus = new StatusDTO
            {
                GasValue = 20,
            };

            //Act
            var result = service.DecreaseStatusValues(userInput, new StatusDTO
            {
                GasValue = currentStatus.GasValue,
            });

            //Assert
            Assert.IsTrue(result.GasValue < currentStatus.GasValue);
        }
        [TestMethod]
        public void GasValueDecrease_WhenTurningRight()
        {
            //Arrange
            var service = new SimulationLogicService(null, _ => null);
            var userInput = 2;
            var currentStatus = new StatusDTO
            {
                GasValue = 20,
            };

            //Act
            var result = service.DecreaseStatusValues(userInput, new StatusDTO
            {
                GasValue = currentStatus.GasValue,
            });

            //Assert
            Assert.IsTrue(result.GasValue < currentStatus.GasValue);
        }
        [TestMethod]
        public void GasValueDecrease_WhenDrivingForward()
        {
            //Arrange
            var service = new SimulationLogicService(null, _ => null);
            var userInput = 3;
            var currentStatus = new StatusDTO
            {
                GasValue = 20,
            };

            //Act
            var result = service.DecreaseStatusValues(userInput, new StatusDTO
            {
                GasValue = currentStatus.GasValue,
            });

            //Assert
            Assert.IsTrue(result.GasValue < currentStatus.GasValue);
        }
        [TestMethod]
        public void GasValueDecrease_WhenReversing()
        {
            //Arrange
            var service = new SimulationLogicService(null, _ => null);
            var userInput = 4;
            var currentStatus = new StatusDTO
            {
                GasValue = 20,
            };

            //Act
            var result = service.DecreaseStatusValues(userInput, new StatusDTO
            {
                GasValue = currentStatus.GasValue,
            });

            //Assert
            Assert.IsTrue(result.GasValue < currentStatus.GasValue);
        }
    }
}
