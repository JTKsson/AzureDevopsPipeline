using DataLogicLibrary.DirectionStrategies;
using DataLogicLibrary.DTO;
using DataLogicLibrary.Infrastructure.Enums;

namespace CarSimulator.Tests.DataLogicLibrary.DirectionStrategies
{
    [TestClass]
    public class TurnLeftStrategyTests
    {
        [TestMethod]
        public void CarTurnRight_FromNorth_ToWest()
        {
            //Arrange
            var strategy = new TurnLeftStrategy();
            var currentStatus = new StatusDTO
            {
                CardinalDirection = CardinalDirection.North,
            };

            //Act
            var result = strategy.Execute(currentStatus);

            //Assert
            Assert.AreEqual(result.CardinalDirection, CardinalDirection.West);
        }

        [TestMethod]
        public void CarTurnRight_FromWest_ToSouth()
        {
            //Arrange
            var strategy = new TurnLeftStrategy();
            var currentStatus = new StatusDTO
            {
                CardinalDirection = CardinalDirection.West,
            };

            //Act
            var result = strategy.Execute(currentStatus);

            //Assert
            Assert.AreEqual(result.CardinalDirection, CardinalDirection.South);
        }

        [TestMethod]
        public void CarTurnRight_FromSouth_ToEast()
        {
            //Arrange
            var strategy = new TurnLeftStrategy();
            var currentStatus = new StatusDTO
            {
                CardinalDirection = CardinalDirection.South,
            };

            //Act
            var result = strategy.Execute(currentStatus);

            //Assert
            Assert.AreEqual(result.CardinalDirection, CardinalDirection.East);
        }

        [TestMethod]
        public void CarTurnRight_FromEast_ToNorth()
        {
            //Arrange
            var strategy = new TurnLeftStrategy();
            var currentStatus = new StatusDTO
            {
                CardinalDirection = CardinalDirection.East,
            };

            //Act
            var result = strategy.Execute(currentStatus);

            //Assert
            Assert.AreEqual(result.CardinalDirection, CardinalDirection.North);
        }

        [TestMethod]
        public void CarTurnRight_FromReverse_FromNorth_ToEast()
        {
            var strategy = new TurnLeftStrategy();
            var currentStatus = new StatusDTO
            {
                CardinalDirection = CardinalDirection.North,
                MovementAction = MovementAction.Backward,
            };

            //Act
            var result = strategy.Execute(currentStatus);

            //Assert
            Assert.AreEqual(result.CardinalDirection, CardinalDirection.East);
        }

        [TestMethod]
        public void CarTurnRight_FromReverse_FromSouth_ToWest()
        {
            var strategy = new TurnLeftStrategy();
            var currentStatus = new StatusDTO
            {
                CardinalDirection = CardinalDirection.South,
                MovementAction = MovementAction.Backward,
            };

            //Act
            var result = strategy.Execute(currentStatus);

            //Assert
            Assert.AreEqual(result.CardinalDirection, CardinalDirection.West);
        }

        [TestMethod]
        public void CarTurnRight_FromReverse_FromEast_ToSouth()
        {
            var strategy = new TurnLeftStrategy();
            var currentStatus = new StatusDTO
            {
                CardinalDirection = CardinalDirection.East,
                MovementAction = MovementAction.Backward,
            };

            //Act
            var result = strategy.Execute(currentStatus);

            //Assert
            Assert.AreEqual(result.CardinalDirection, CardinalDirection.South);
        }

        [TestMethod]
        public void CarTurnRight_FromReverse_FromWest_ToNorth()
        {
            var strategy = new TurnLeftStrategy();
            var currentStatus = new StatusDTO
            {
                CardinalDirection = CardinalDirection.West,
                MovementAction = MovementAction.Backward,
            };

            //Act
            var result = strategy.Execute(currentStatus);

            //Assert
            Assert.AreEqual(result.CardinalDirection, CardinalDirection.North);
        }

    }
}
