using System;

class Program
{
    static void Main()
    {
        int[] codes = new int[100];
        string[] names = new string[100];
        string[] makers = new string[100];
        int[] quantities = new int[100];
        double[] prices = new double[100];

        int count = 0;

        AddMedicine(codes, names, makers, quantities,
            prices, ref count, "Парацетамол", "Дарниця", 20, 45);
        AddMedicine(codes, names, makers, quantities,
            prices, ref count, "Ібупрофен", "Фармак", 15, 60);

        ShowMedicines(codes, names, makers,
            quantities, prices, count);
    }

    static void AddMedicine(int[] codes, string[] names,
        string[] makers, int[] quantities, double[] prices,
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

    static void ShowMedicines(int[] codes, string[] names,
        string[] makers, int[] quantities,
        double[] prices, int count)
    {
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine(
                codes[i] + ". " + names[i] +
                " | " + makers[i] +
                " | Кількість: " + quantities[i] +
                " | Ціна: " + prices[i]);
        }
    }
}