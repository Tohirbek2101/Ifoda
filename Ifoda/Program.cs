using System;
int choose;
do
{
    Console.WriteLine("Ifodani kiriting (masalan: 2+7-2 yoki 2 + 7 - 2):");
    Console.WriteLine("Eslatma: Faqat bir xonali sonlar kiritiladi");
    string input = Console.ReadLine();

    input = input.Replace(" ", "");

    int result = 0;
    char sign = '+';

    for (int i = 0; i < input.Length; i++)
    {
        char c = input[i];

        if (char.IsDigit(c))
        {
            int number = c - '0';

            if (sign == '+')
                result += number;
            else if (sign == '-')
                result -= number;
        }
        else
        {
            sign = c;
        }
    }

    Console.WriteLine("Natija: " + result);
    Console.WriteLine("Dasturni davom ettirishni xoxlaysizmi?");
    Console.WriteLine("1. Ha");
    Console.WriteLine("2. Yo'q");
    choose=int.Parse(Console.ReadLine());
} while (choose==1);
Console.WriteLine("Dastur yakunlandi...");
