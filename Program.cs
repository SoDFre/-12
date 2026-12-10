//*********************************************************************
//* Практическая работа № 12                                          *
//* Выполнил: Семенов Р.В., группа 2-ИСПд                             *
//* Задание: изучение методов создания собственных функций            *
//*********************************************************************
using System;
using System.Numerics;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Практическая_работа_12
{
    internal class Program
    {
        static void HandleError(Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(ex.Message);
        }
        static string Function(string text)
        {
            string result = "";
            for (int i = 0; i < text.Length; i++)
            {
                char symbol = text[i];
                if (symbol >= 'a' && symbol <= 'z')
                {
                    result += (char)(symbol - 32);
                }
                else
                {
                    result += symbol;
                }
            }
            return result;
        }
        static void Main()
        {
            string answer = "да";
            do
            {
                try
                {
                    Console.Title = "Практическая работа 12";
                    Console.BackgroundColor = ConsoleColor.DarkGray;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.Clear();
                    Console.WriteLine("Привет, пользователь! Данная программа предназанчена для перевода" +
                        " латинских букв из нижнего регистра - в верхний. Киррилица же, если такова присутсвует" +
                        " в веденном тексте, остается прежней, т.е. той, что вы написали.");
                    Console.Write("Введи текст: ");
                    string text = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(text)) //isNullOrWhiteSpace

                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("ОШИБКА: Строка пустая! Вернись ко мне с заполненной. :с");
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine("Хочешь попробовать ещё раз? (да/нет)");
                        answer = Console.ReadLine().ToLower();
                        if (answer == "да")
                        {
                            continue;
                        }
                        return;
                    }
                    string result = Function(text);
                    Console.Write("Результат: " + result);
                    Console.ReadLine();
                }
                catch (Exception ex)
                {
                    HandleError(ex);
                    Console.ForegroundColor = ConsoleColor.Black;
                }
                Console.WriteLine("Хочешь попробовать программу ещё раз? (да/нет)");
                answer = Console.ReadLine().ToLower();
            }
            while (answer == "да");
            {
                if (answer != "нет")
                {
                    Console.WriteLine("Кажется, ты и отвечать не хочешь...правильно. Программа настолько плоха?" +
                        " Придется закрыть.");
                }

                Console.Write("Удачи! Жду в следующий раз!");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(@"
                            OOOOOOOOOOO                 
                        OOOOOOOOOOOOOOOOOOO             
                      OOOOOO  OOOOOOO  OOOOOOO          
                    OOOOOO      OOOO      OOOOOO        
                  OOOOOOO  (•)  OOOO  (•)  OOOOOOO      
                 OOOOOOOO       OOOO       OOOOOOOO     
                OOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOO    
                OOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOO    
                OOOOOOOO   ################   OOOOOO    
                OOOOOOOO   ################   OOOOO  
                OOOOOOOO    ############    OOOOOO     
                 OOOOOOO0                   OOOOO    
                  OOOOOO##################OOOOO       
                    OOOO##################OOO         
                        OOOOOOOOOOOOOOOOOOO             
                            OOOOOOOOOOO    ");
                Console.ReadLine();
            }
        }
    }
}
