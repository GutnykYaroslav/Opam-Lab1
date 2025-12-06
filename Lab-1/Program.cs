using System;

namespace opam_lab1;

class Program
{
    static void Main(string[] args)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("=== Ласкаво просимо до Аптеки Здоровя  ===");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("\n=== Меню послуг ===");
        Console.WriteLine("1. Нурофен - 120грн.");
        Console.WriteLine("2. Йод - 40грн.");
        Console.WriteLine("3. Едем - 150грн.");


        double priceNurofen = 120;
        double priceIodine = 40;
        double priceEdem = 150;


        Console.WriteLine("\nНурофен: ");
        int countNurofen = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Йод: ");
        int countIodine = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Едем: ");
        int countEdem = Convert.ToInt32(Console.ReadLine());


        double totalNurofen = priceNurofen * countNurofen;
        double totalIodine = priceIodine * countIodine;
        double totalEdem = priceEdem * countEdem;


        double totalPrice = totalNurofen + totalIodine + totalEdem;

        Random random = new Random();
        double discount = Math.Round(random.NextDouble() * 15, 2);
        double discountAmount = totalPrice * (discount / 100);
        double finalPrice = totalPrice - discountAmount;

        double finalPricePow = Math.Pow(finalPrice, 2);

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\n=== Загальна вартість прийомів ===: {totalPrice:F2} грн.");
        Console.WriteLine($"Ваша знижка: {discount}% що становить {discountAmount:F2} грн.");
        Console.WriteLine($"До сплати після знижки: {finalPrice:F2} грн.");
        Console.WriteLine($"Фінальна ціна в квадраті: {finalPricePow:F2} грн.");
        Console.ResetColor();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\nДякуємо, що обрали Аптеку Здоровя! Бажаємо Вам міцного здоров'я!");

        
    }
}