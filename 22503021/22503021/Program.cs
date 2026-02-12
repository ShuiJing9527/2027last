using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        Console.Write("数値を入力してください: ");
        string input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input)) {
            Console.WriteLine("入力が空です。");
            return;
        }

        input = input.Trim();

        // 整数判断
        if (!decimal.TryParse(input, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out decimal value)) {
            Console.WriteLine("有効な数値ではありません。");
            return;
        }

        // 非整数判断
        if (value % 1 == 0) {
            Console.WriteLine($"整数です。値: {value}");
        }
        else {
            Console.WriteLine($"非整数です。値: {value}");
        }
    }
}