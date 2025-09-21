
using DiceRollGameUnitTesting;
using System.Reflection;

namespace DiceRollGameSolution.Game
{
    public class GuessingGame
    {
        //mocks for dependancies
        private readonly IDice _dice;
        private readonly IUserCommunication _userCommunication;
        private static readonly int InitialTries = int.Parse(Resource.NumberOfTries);

        public GuessingGame(IDice dice, IUserCommunication userCommunication)
        {
            _dice = dice;
            _userCommunication = userCommunication;
        }

        public GameResult Play()
        {
            //return a number
            var diceRollResult = _dice.Roll();
            _userCommunication.ShowMessage(
                string.Format(Resource.DiceRolledMessage, InitialTries));

            var triesLeft = InitialTries;

            while (triesLeft > 0)
            {
                var guess = _userCommunication.ReadInteger(
                    Resource.EnterNumberMessage);
                if (guess == diceRollResult)
                {
                    return GameResult.Victory;
                }
                _userCommunication.ShowMessage(Resource.WrongNumberMessage);
                --triesLeft;

                if (triesLeft > 0)
                {
                    _userCommunication.ShowMessage
                        ($"Wrong number. {triesLeft} tries left.");
                }
            }
            return GameResult.Loss;
        }
        public void PrintResult(GameResult gameResult)
        {
            string message = gameResult == GameResult.Victory
                ? Resource.WinMessage
                : Resource.LoseMessage;

            _userCommunication.ShowMessage(message);
        }
    }
}
