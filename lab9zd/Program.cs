using System;

class Program
{
    static void Main()
    {
        int[] codes = new int[100];
        string[] names = new string[100];
        string[] makers = new string[100];
        int[] forms = new int[100];
        int[] quantities = new int[100];
        double[] prices = new double[100];
        int[] terms = new int[100];
        bool[] recipes = new bool[100];

        int count = 0;

        Console.Write("Назва ліків: ");
        string name = Console.ReadLine();

        Console.Write("Виробник: ");
        string maker = Console.ReadLine();

        Console.Write("Кількість: ");
        int quantity = int.Parse(Console.ReadLine());

        Console.Write("Ціна: ");
        double price = double.Parse(Console.ReadLine());

        AddMedicine(codes, names, makers, forms, quantities,
            prices, terms, recipes, ref count,
            name, maker, quantity, price);

        Console.WriteLine("Ліки додано!");
    }

    static void AddMedicine(int[] codes, string[] names,
        string[] makers, int[] forms, int[] quantities,
        double[] prices, int[] terms, bool[] recipes,
        ref int count, string name, string maker,
        int quantity, double price)
    {
        if (count >= 100) return;

        codes[count] = count + 1;
        names[count] = name;
        makers[count] = maker;
        quantities[count] = quantity;
        prices[count] = price;

        count++;
    }
}