using System;

namespace Tymakov_DZ9.DOMASHNEE_10._1
{
    // Интерфейс для основных операций
    public interface IFigure
    {
        void MoveHorizontal(int distance);
        void MoveVertical(int distance);
        void ChangeColor(string newColor);
        bool IsVisible();
        void Display();
    }

    // Абстрактный базовый класс
    public abstract class Figure : IFigure
    {
        protected string color;
        protected bool visible;
        protected int x, y;
        public Figure(string color, bool visible, int x, int y)
        {
            this.color = color;
            this.visible = visible;
            this.x = x;
            this.y = y;
        }

        // Виртуальные методы - могут быть переопределены в потомках (virtual)
        public virtual void MoveHorizontal(int distance)
        {
            x += distance;
            Console.WriteLine($"Перемещено по горизонтали на {distance}. Новая позиция: ({x}, {y})");
        }
        public virtual void MoveVertical(int distance)
        {
            y += distance;
            Console.WriteLine($"Перемещено по вертикали на {distance}. Новая позиция: ({x}, {y})");
        }
        public virtual void ChangeColor(string newColor)
        {
            color = newColor;
            Console.WriteLine($"Цвет изменен на: {newColor}");
        }
        public bool IsVisible()
        {
            return visible;
        }

        // Абстрактный метод - должен быть реализован в потомках
        public abstract void Display();

        // Виртуальный метод для вычисления площади (будет переопределен в фигурах с площадью)
        public virtual double GetArea()
        {
            return 0;
        }
    }

    // Класс Point (точка)
    public class Point : Figure
    {
        public Point(string color, bool visible, int x, int y) : base(color, visible, x, y)
        {
        }

        public override void Display()
        {
            Console.WriteLine($"Точка: Цвет={color}, Видимость={visible}, Позиция=({x},{y})");
        }
    }

    // Класс Circle (окружность)
    public class Circle : Point
    {
        private double radius;

        public Circle(string color, bool visible, int x, int y, double radius) : base(color, visible, x, y)
        {
            this.radius = radius;
        }
        public override double GetArea()
        {
            return Math.PI * radius * radius;
        }
        public override void Display()
        {
            Console.WriteLine($"Окружность: Цвет = {color}, Видимость = {visible}, " + $"Позиция = ({x},{y}), Радиус = {radius}, Площадь = {GetArea():F2}");
        }
    }

    // Класс Rectangle (прямоугольник)
    public class Rectangle : Point
    {
        private double width, height;

        public Rectangle(string color, bool visible, int x, int y, double width, double height) : base(color, visible, x, y)
        {
            this.width = width;
            this.height = height;
        }
        public override double GetArea()
        {
            return width * height;
        }
        public override void Display()
        {
            Console.WriteLine($"Прямоугольник: Цвет = {color}, Видимость = {visible}, " + $"Позиция = ({x},{y}), Ширина = {width}, Высота = {height}, " + $"Площадь = {GetArea():F2}");
            //GetArea() - это метод для вычисления площади геометрической фигуры.
        }
    }
}