using System;

namespace Tymakov_DZ9.ZADANIE_10._1
{
    // Интерфейс определяет контракт для всех шифровальщиков (паттерн Strategy)
    public interface ICipher
    {
        string Encode(string text);
        string Decode(string text);
    }

    // Класс ACipher - шифрование сдвигом на 1 позицию
    public class ACipher : ICipher
    {
        public string Encode(string text)
        {
            return ShiftText(text, 1);
        }
        public string Decode(string text)
        {
            return ShiftText(text, -1);
        }
        private string ShiftText(string text, int shift)
        {
            char[] result = new char[text.Length];
            for (int i = 0; i < text.Length; i++)
            {
                char currChar = text[i];
                if (char.IsLetter(currChar))
                {
                    char baseChar = char.IsUpper(currChar) ? 'А' : 'а';
                    int alphabetSize = 32; // количество букв в русском алфавите
                    int shiftedPos = (currChar - baseChar + shift + alphabetSize) % alphabetSize;
                    result[i] = (char)(baseChar + shiftedPos);
                }
                else
                {
                    result[i] = currChar;
                }
            }
            return new string(result);
        }
    }

    // Класс BCipher - шифрование заменой на симметричную позицию
    public class BCipher : ICipher
    {
        public string Encode(string text)
        {
            return ReverseText(text);
        }
        public string Decode(string text)
        {
            return ReverseText(text); // Декодирование идентично кодированию
        }
        private string ReverseText(string text)
        {
            char[] result = new char[text.Length];
            for (int i = 0; i < text.Length; i++)
            {
                char currChar = text[i];
                if (char.IsLetter(currChar))
                {
                    char baseChar = char.IsUpper(currChar) ? 'А' : 'а';
                    int alphabetSize = 32;
                    int currentPos = currChar - baseChar;
                    int reversedPos = alphabetSize - 1 - currentPos;
                    result[i] = (char)(baseChar + reversedPos);
                }
                else
                {
                    result[i] = currChar;
                }
            }
            return new string(result);
        }
    }
}