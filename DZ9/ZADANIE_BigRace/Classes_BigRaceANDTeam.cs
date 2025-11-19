using System;
using System.Collections.Generic;

namespace DZ9.ZADANIE_BigRace
{
    // Класс команды
    public class Team
    {
        public string Country { get; }
        public int Members { get; }

        public Team(string country)
        {
            Country = country;
            Members = 15;
        }

        public void PlayGame(IGame game)
        {
            Console.WriteLine("Команда " + Country + " (" + Members + " человек):");
            game.Play();
            Console.WriteLine();
        }
    }

    // Класс Большие Гонки
    public class BigRace
    {
        private List<Team> teams;
        private List<IGame> games;

        public BigRace()
        {
            teams = new List<Team>();
            games = new List<IGame>();
        }
        public void AddTeam(Team team)
        {
            teams.Add(team);
        }
        public void AddGame(IGame game)
        {
            games.Add(game);
        }
        public void StartChampionship()
        {
            Console.WriteLine("===============> БОЛЬШИЕ ГОНКИ <===============");
            foreach (var game in games)
            {
                Console.WriteLine("--- Игра: " + game.GetName() + " ---");
                foreach (var team in teams)
                {
                    team.PlayGame(game);
                }
            }
        }
    }
}