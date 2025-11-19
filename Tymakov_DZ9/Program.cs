using System;
using Tymakov_DZ9.DOMASHNEE_10._1;
using Tymakov_DZ9.ZADANIE_10._1;

namespace Tymakov_DZ9
{
    internal class Program
    {
        //--------------------------------------------------------------------------------------------------//
        //               МЕТОД ДЛЯ УПРАЖНЕНИЯ 10.1 -> Демонстрирует принцип подстановки Лисков              //
        //--------------------------------------------------------------------------------------------------//
        static void TestCipher(ICipher cipher, string text)
        {
            string encoded = cipher.Encode(text);
            string decoded = cipher.Decode(encoded);
            Console.WriteLine($"Текст -> {text}");
            Console.WriteLine($"Зашифровано -> {encoded}");
            Console.WriteLine($"Расшифровано -> {decoded}");
            Console.WriteLine($"Корректно ли -> {text == decoded}\n");
        }
        static void Main(string[] args)
        {
            //--------------------------------------------------------------------------------------------------//
            //                                         УПРАЖНЕНИЕ 10.1                                          //
            //--------------------------------------------------------------------------------------------------//
            Console.WriteLine("==========================> УПРАЖНЕНИЕ 10.1 <==========================");
            Console.WriteLine("============================> ШИФРОВАНИЕ <=============================");

            string originalText = "ПРИВЕТ РАБОТА";
            Console.WriteLine($"Исходный текст -> {originalText}\n");

            // Демонстрация ACipher
            ICipher aCipher = new ACipher();
            string encodedA = aCipher.Encode(originalText);
            string decodedA = aCipher.Decode(encodedA);
            Console.WriteLine("ACipher (шифр сдвига):");
            Console.WriteLine("----------------------");
            Console.WriteLine($"Зашифровано -> {encodedA}");
            Console.WriteLine($"Расшифровано -> {decodedA}\n");

            // Демонстрация BCipher
            ICipher bCipher = new BCipher();
            string encodedB = bCipher.Encode(originalText);
            string decodedB = bCipher.Decode(encodedB);
            Console.WriteLine("BCipher (обратный алфавит):");
            Console.WriteLine("---------------------------");
            Console.WriteLine($"Зашифровано -> {encodedB}");
            Console.WriteLine($"Расшифровано -> {decodedB}\n");

            // Демонстрация взаимозаменяемости (принцип LSP)
            Console.WriteLine("Демонстрация взаимозаменяемости(1):");
            Console.WriteLine("-----------------------------------");
            TestCipher(aCipher, "Тест для ACipher");
            Console.WriteLine("Демонстрация взаимозаменяемости(2):");
            Console.WriteLine("-----------------------------------");
            TestCipher(bCipher, "Тест для BCipher");

            //--------------------------------------------------------------------------------------------------//
            //                                     ДОМАШНЕЕ ЗАДАНИЕ 10.1                                        //
            //--------------------------------------------------------------------------------------------------//
            Console.WriteLine("==========================> ДОМАШНЕЕ ЗАДАНИЕ 10.1 <==========================");
            Console.WriteLine("==========================> ГЕОМЕТРИЧЕСКИЕ ФИГУРЫ <==========================");

            // Создание фигур
            Point point = new Point("Синий", true, 10, 20);
            Circle circle = new Circle("Красный", true, 5, 15, 7.5);
            Rectangle rectangle = new Rectangle("Желтый", false, 0, 0, 10, 5);

            // Работа с точкой
            point.Display();
            point.MoveHorizontal(5);
            point.ChangeColor("Зеленый");
            point.Display();

            // Работа с окружностью
            circle.Display();
            circle.MoveVertical(-3);
            Console.WriteLine($"Площадь окружности: {circle.GetArea():F2}\n");

            // Работа с прямоугольником
            rectangle.Display();
            rectangle.MoveHorizontal(10);
            rectangle.MoveVertical(5);
            Console.WriteLine($"Площадь прямоугольника: {rectangle.GetArea():F2}\n");
            //F2 - это формат вывода чисел в C#, который означает:
            //F - Fixed point(фиксированная точка)
            //2 - 2 цифры после запятой
        }
    }
}