
using System;

class Program
{
    static void Main()
    {
        double[] values = new double[100];
        int count = 0;
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n1. Додати значення");
            Console.WriteLine("2. Показати масив");
            Console.WriteLine("3. Показати статистику");
            Console.WriteLine("4. Видалити значення");
            Console.WriteLine("0. Вихід");
            Console.Write("Ваш вибір: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Введіть число: ");
                    double value = double.Parse(Console.ReadLine());
                    AddValue(values, ref count, value);
                    break;

                case "2":
                    ShowValues(values, count);
                    break;

                case "3":
                    FindMax(values, count, out double max, out int index);

                    if (count > 0)
                        Console.WriteLine("Максимум: " + max +
                                          ", номер: " + index);
                    else
                        Console.WriteLine("Масив порожній.");
                    break;

                case "4":
                    Console.Write("Номер елемента: ");
                    int number = int.Parse(Console.ReadLine());
                    RemoveAt(values, ref count, number - 1);
                    break;

                case "0":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Неправильний вибір.");
                    break;
            }
        }
    }

    static void AddValue(double[] values, ref int count, double value)
    {
        if (count < values.Length)
        {
            values[count] = value;
            count++;
            Console.WriteLine("Додано.");
        }
        else
            Console.WriteLine("Масив заповнений.");
    }

    static void ShowValues(double[] values, int count)
    {
        if (count == 0)
        {
            Console.WriteLine("Масив порожній.");
            return;
        }

        for (int i = 0; i < count; i++)
            Console.WriteLine((i + 1) + ". " + values[i]);
    }

    static void FindMax(double[] values, int count, out double max, out int index)
    {
        max = 0;
        index = -1;

        if (count == 0) return;

        max = values[0];
        index = 1;

        for (int i = 1; i < count; i++)
        {
            if (values[i] > max)
            {
                max = values[i];
                index = i + 1;
            }
        }
    }

    static void RemoveAt(double[] values, ref int count, int index)
    {
        if (index < 0 || index >= count)
        {
            Console.WriteLine("Неправильний номер.");
            return;
        }

        for (int i = index; i < count - 1; i++)
            values[i] = values[i + 1];

        count--;
        Console.WriteLine("Видалено.");
    }
}
