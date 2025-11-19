using DZ9.ZADANIE_BigRace;
using System;

namespace DZ9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BigRace race = new BigRace();

            // Создаем команды
            race.AddTeam(new Team("Россия"));
            race.AddTeam(new Team("Франция"));
            race.AddTeam(new Team("Китай"));
            race.AddTeam(new Team("Казахстан"));

            // Добавляем игры
            race.AddGame(new BeachGame());
            race.AddGame(new MousetrapGame());
            race.AddGame(new SeaGame());
            race.AddGame(new FishingGame());
            race.AddGame(new PostmenGame());
            race.AddGame(new HillGame());

            // Добавляем новую игру без изменения класса BigRace
            race.AddGame(new MyCustomGame());

            // Запускаем чемпионат
            race.StartChampionship();
        }
    }
}