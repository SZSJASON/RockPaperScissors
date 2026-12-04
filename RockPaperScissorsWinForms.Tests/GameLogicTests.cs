using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace RockPaperScissorsWinForms.Tests
{
    [TestClass]
    public class GameLogicTests
    {
        [DataTestMethod]
        [DataRow(Move.剪刀, Move.剪刀, RoundResult.Draw)]
        [DataRow(Move.石頭, Move.石頭, RoundResult.Draw)]
        [DataRow(Move.布, Move.布, RoundResult.Draw)]
        [DataRow(Move.剪刀, Move.布, RoundResult.Win)]
        [DataRow(Move.石頭, Move.剪刀, RoundResult.Win)]
        [DataRow(Move.布, Move.石頭, RoundResult.Win)]
        [DataRow(Move.剪刀, Move.石頭, RoundResult.Loss)]
        [DataRow(Move.石頭, Move.布, RoundResult.Loss)]
        [DataRow(Move.布, Move.剪刀, RoundResult.Loss)]
        public void DetermineResult_ReturnsExpectedOutcome(
            Move playerMove, Move computerMove, RoundResult expected)
        {
            Assert.AreEqual(expected, GameLogic.DetermineResult(playerMove, computerMove));
        }

        [TestMethod]
        public void DetermineResult_RejectsInvalidPlayerMove()
        {
            Assert.ThrowsException<System.ArgumentOutOfRangeException>(
                () => GameLogic.DetermineResult((Move)99, Move.剪刀));
        }

        [TestMethod]
        public void DetermineResult_RejectsInvalidComputerMove()
        {
            Assert.ThrowsException<System.ArgumentOutOfRangeException>(
                () => GameLogic.DetermineResult(Move.剪刀, (Move)99));
        }
    }
}
