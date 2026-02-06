namespace PersonalAccount.Domain;

using System;
using System.IO;


public class WelcomeMessage
{
    public void Print()
    {
        string path = "./Data/ladybug";

        // читаем весь файл в одну строку
        string text = File.ReadAllText(path);

        // печатаем в консоль
        Console.WriteLine(text);
        Console.WriteLine("Баба жук приветствует вас!");
    }
}
