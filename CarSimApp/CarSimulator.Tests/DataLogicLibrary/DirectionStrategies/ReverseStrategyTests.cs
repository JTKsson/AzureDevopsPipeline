using DataLogicLibrary.DirectionStrategies;
using DataLogicLibrary.DTO;
using DataLogicLibrary.Infrastructure.Enums;

namespace CarSimulator.Tests.DataLogicLibrary.DirectionStrategies
{
    [TestClass]
    public class ReverseStrategyTests
    {
        [TestMethod]
        public void CarReverse_FromNorth_ToSouth()
        {
            //Arrange
            var service = new ReverseStrategy();
            var currentStatus = new StatusDTO
            {
                CardinalDirection = CardinalDirection.North,
            };

            //Act
            var result = service.Execute(currentStatus);

            //Assert
            Assert.AreEqual(result.CardinalDirection, CardinalDirection.South);
        }

        [TestMethod]
        public void CarReverse_FromSouth_ToNorth()
        {
            //Arrange
            var service = new ReverseStrategy();
            var currentStatus = new StatusDTO
            {
                CardinalDirection = CardinalDirection.South,
            };

            //Act
            var result = service.Execute(currentStatus);

            //Assert
            Assert.AreEqual(result.CardinalDirection, CardinalDirection.North);
        }

        [TestMethod]
        public void CarReverse_FromEast_ToWest()
        {
            //Arrange
            var service = new ReverseStrategy();
            var currentStatus = new StatusDTO
            {
                CardinalDirection = CardinalDirection.East,
            };

            //Act
            var result = service.Execute(currentStatus);

            //Assert
            Assert.AreEqual(result.CardinalDirection, CardinalDirection.West);
        }
        [TestMethod]
        public void CarReverse_FromWest_ToEast()
        {
            //Arrange
            var service = new ReverseStrategy();
            var currentStatus = new StatusDTO
            {
                CardinalDirection = CardinalDirection.West,
            };

            //Act
            var result = service.Execute(currentStatus);

            //Assert
            Assert.AreEqual(result.CardinalDirection, CardinalDirection.East);
        }
    }
}
