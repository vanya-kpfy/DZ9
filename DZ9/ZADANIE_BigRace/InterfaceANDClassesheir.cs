using System;

namespace DZ9.ZADANIE_BigRace
{
    // Интерфейс для всех игр
    public interface IGame
    {
        void Play();
        string GetName();
    }

    // Конкретные реализации игр
    public class BeachGame : IGame
    {
        public string GetName()
        {
            return "Пляж";
        }
        public void Play()
        {
            Console.WriteLine("Команда играет в игру 'Пляж'");
        }
    }

    public class MousetrapGame : IGame
    {
        public string GetName()
        {
            return "Мышеловка";
        }
        public void Play()
        {
            Console.WriteLine("Команда играет в игру 'Мышеловка'");
        }
    }

    public class SeaGame : IGame
    {
        public string GetName()
        {
            return "Море";
        }
        public void Play()
        {
            Console.WriteLine("Команда играет в игру 'Море'");
        }
    }

    public class FishingGame : IGame
    {
        public string GetName()
        {
            return "Рыбалка";
        }
        public void Play()
        {
            Console.WriteLine("Команда играет в игру 'Рыбалка'");
        }
    }

    public class PostmenGame : IGame
    {
        public string GetName()
        {
            return "Почтальоны";
        }
        public void Play()
        {
            Console.WriteLine("Команда играет в игру 'Почтальоны'");
        }
    }

    public class HillGame : IGame
    {
        public string GetName()
        {
            return "Горка";
        }
        public void Play()
        {
            Console.WriteLine("Команда играет в игру 'Горка'");
        }
    }

    // Новая игра (расширение функционала)
    public class MyCustomGame : IGame
    {
        public string GetName()
        {
            return "Конструктор";
        }
        public void Play()
        {
            Console.WriteLine("Команда играет в игру 'Конструктор'");
        }
    }
}