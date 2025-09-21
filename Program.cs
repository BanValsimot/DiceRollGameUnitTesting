
using DiceRollGameSolution.Game;

var random = new Random();
var dice = new Dice(random);
var communication = new ConsoleUserImplementation();
var guessingGame = new GuessingGame(dice, communication);

GameResult gameResult = guessingGame.Play();
guessingGame.PrintResult(gameResult);

Console.ReadKey();