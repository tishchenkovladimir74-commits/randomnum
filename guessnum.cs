using System;

Console.Write("Введи минимальное число диапазона: ");
int min = int.Parse(Console.ReadLine());

Console.Write("Введи максимальное число диапазона: ");
int max = int.Parse(Console.ReadLine());

if (min > max)
{
    Console.WriteLine(" Минимум не может быть больше максимума!");
    return;
}

Random rnd = new Random();
Console.WriteLine($"Загаданно число от {min} до {max}.");

//  Метод возвращает true, если угадал, false — если диапазон исчерпан
bool result = randomnum(ref min, ref max, rnd);
if (!result)
{
    Console.WriteLine("Подсказки неправильны.");
}

// метод игры
static bool randomnum(ref int min, ref int max, Random rnd)
{
    while (min <= max)
    {
        int guess = rnd.Next(min, max + 1);
        Console.WriteLine($"Я выбираю: {guess}?");
        Console.Write("Введи > (больше), < (меньше) или = (угадал): ");

        string hint = Console.ReadLine();

        if (hint == "=")
        {
            Console.WriteLine("Я угадал!");
            return true; 
        }
        else if (hint == ">")
        {
            min = guess + 1;
        }
        else if (hint == "<")
        {
            max = guess - 1;
        }
        else
        {
            Console.WriteLine("Введи только >, < или =");
        }
    }
    return false; // Не угадал; подсказки неправильны
}