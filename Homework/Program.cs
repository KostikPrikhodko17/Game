using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homework
{
    class Kazino
    {
        public Kazino(string question, string responseOptions, string currentAnswer)
        {
            Question = question;
            ResponseOptions = responseOptions;
            CurrentAnswer = currentAnswer;
        }
        public string Question;
        public string ResponseOptions;
        public string CurrentAnswer;
    }
    class Program
    {
        static void Main(string[] args)
        {
            InfoKazino();
            Console.WriteLine("\n");
            
            Kazino[] kazinos = new Kazino[4];
            kazinos[0] = new Kazino("Зимой и летом одним цветом?", "1. Елка. 2.Дуб. 3. Дом. 4. Камень.", "1");
            kazinos[1] = new Kazino("Сидит дед, во сто шуб одет, кто его раздевает тот слезы проливает?", "1. Морковь. 2. Костик. 3. Штора. 4. Лук.","4");
            kazinos[2] = new Kazino("Что говорят, когда что-то просят?", "1. Отдай. 2. Живо отдай. 3. Пожайлуста. 4. Тебя побить?", "3");
            kazinos[3] = new Kazino("Кто всегда говорил о смыле?", "1. Аристотель. 2. Александр Македонский. 3. Александр Петрович. 4. Саня.", "3");
            
            int income = WiningMoney(kazinos);

            if (income > 0)
            {
                Console.WriteLine($"Чтобы вывести : {income}$ свяжитесь с нашим менеджером.");
            }
        }

        static int WiningMoney(Kazino[] kazinos)
        {
            int item = 0;
            int wining = 100;
            for (int i = 0; i < kazinos.Length; i++)
            {
                if (i > 0)
                {
                    wining = wining * 2;
                }
                if (kazinos[i] == kazinos[item])
                {
                    Console.WriteLine("\n" + kazinos[i].Question + "\n" + kazinos[i].ResponseOptions);
                    string answer = Console.ReadLine();
                    if (answer == kazinos[i].CurrentAnswer)
                    {
                        Console.WriteLine($"Поздравляем! Ваш выйгрыш: {wining}$");
                        if (i == kazinos.Length - 1)
                        {
                            break;
                        }
                        Console.WriteLine("Хотите продолжить игру чтобы удвоить выйгрыш? \n1. Да. 2. Нет.");
                        string continuePlay = Console.ReadLine();
                        if (continuePlay == "2")
                        {
                            break;
                        }
                        Console.Clear();
                    }
                    else
                    {
                        wining = 0;
                        Console.WriteLine("Проигрыш! Вы уходите ни с чем.");
                        break;
                    }
                }
                item++;
            }
            return wining;
        }

        static void InfoKazino()
        {
            Console.WriteLine("\nДобро пожаловать в казино WindingMoney.\nВ этом казино вас ждет только выйгрыш!\nПравила: Вам предстоит ответить на вопросы, если ответ верный вам начислят деньги. Если не верный вы потеряте все!");
        }
    }
}