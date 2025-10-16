using System;
Random random = new Random();
int secretNumber = random.Next(1, 101);

int userGuess = 0;
int attempts = 0;
Console.WriteLine("Я загадал число от 1 до 100. Попробуйте угадать!У тебя 4 попытки!!! ");

while (userGuess != secretNumber)
{

    Console.Write("Ваша догадка: ");
    userGuess = Convert.ToInt32(Console.ReadLine());
    attempts++;

    if (userGuess < secretNumber)
    {
        Console.WriteLine("Загаданное число больше.");
    }
    else if (userGuess > secretNumber)
    {
        Console.WriteLine("Загаданное число меньше.");
    }
    Console.WriteLine($"Попытка :{attempts}");
    if (attempts == 4)
    {
        Console.WriteLine("Вы превысили число попыток...ПРОИГРАЛ");
        break;
    }
    if (userGuess == secretNumber)
    {
        Console.WriteLine($"Поздравляю! Вы угадали число {secretNumber} за {attempts} попыток.");
        Console.ReadLine();
    }

}



   