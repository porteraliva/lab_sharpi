// среди всех четырехзначных номеров машин, определите количество номеров, содержащих три или более одинаковых цифр
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        const int min = 3; 
        string nomera;
        Console.WriteLine("Enter numbers of cars ");
        nomera = (Console.ReadLine()); // Входная строка.
        HashSet<string> set = new HashSet<string>(); // Вспомогательное результирующее множество.
        for (int length = nomera.Length / 2; length >= min; length--) // Проверяем все длины от половины строки (больше нет смысла) до минимальной необходимой длины.
            for (int start = 0; start < nomera.Length - length; start++) // Проверяем все вмещающиеся позиции в заданную проверочную длину.
                if (nomera.IndexOf(nomera.Substring(start, length), start + length + 1) != -1) // Если есть повторы.
                {
                    set.Add(nomera.Substring(start, length)); // Добавляем найденное в результирующие множество.
                    nomera = nomera.Replace(nomera.Substring(start, length), string.Empty); // Убираем из входной строки все повторы.
                    if (start >= nomera.Length - length) break; // Корректирование позиции.
                }
        string[] result = new string[set.Count]; // Создаем результирующий массив строк.
        set.CopyTo(result); // Заполняем его найденными значениями.
        foreach (string value in result) // Выводим результат на консоль.
            Console.WriteLine("repeating numbers " + value);
    }
}