using System;
using System.Globalization;

namespace Praktos3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Комплексное консольное приложение.\n");

            Task1_PullUps();
            Console.WriteLine(new string('-', 50));

            Task2_QuadraticEquations();
            Console.WriteLine(new string('-', 50));

            Task3_Factorials();
            Console.WriteLine(new string('-', 50));

            Task4_DigitSums();
            Console.WriteLine(new string('-', 50));

            Task5_LongestWord();

            Console.WriteLine("\nРабота программы завершена. Нажмите любую клавишу для выхода.");
            Console.ReadKey();
        }

        static void Task1_PullUps()
        {
            Console.WriteLine("1. Зачёт по подтягиванию");
            int n = ReadInt("Введите количество студентов в группе (N): ");

            if (n <= 0)
            {
                Console.WriteLine("Ошибка: количество студентов должно быть натуральным числом.");
                return;
            }

            int count3 = 0, count4 = 0, count5 = 0, countFail = 0;
            int maxPullUps = int.MinValue;
            int minPullUps = int.MaxValue;

            for (int i = 1; i <= n; i++)
            {
                int pulls = ReadInt($"Сколько раз подтянулся студент №{i}: ");

                if (pulls >= 16)
                    count5++;
                else if (pulls >= 14)
                    count4++;
                else if (pulls >= 12)
                    count3++;
                else
                    countFail++;

                if (pulls > maxPullUps) maxPullUps = pulls;
                if (pulls < minPullUps) minPullUps = pulls;
            }

            Console.WriteLine($"\nНа «5» сдали: {count5} чел.");
            Console.WriteLine($"На «4» сдали: {count4} чел.");
            Console.WriteLine($"На «3» сдали: {count3} чел.");
            Console.WriteLine($"Не сдали: {countFail} чел.");
            Console.WriteLine($"Максимум подтягиваний: {maxPullUps}.");
            Console.WriteLine($"Минимум подтягиваний: {minPullUps}.");
        }

        static void Task2_QuadraticEquations()
        {
            Console.WriteLine("2. Корни квадратного уравнения (5 уравнений)");

            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine($"\nУравнение №{i}: a*x^2 + b*x + c = 0");
                double a = ReadDouble("Введите коэффициент a: ");
                double b = ReadDouble("Введите коэффициент b: ");
                double c = ReadDouble("Введите коэффициент c: ");

                double x1, x2;
                int roots = SolveQuadratic(a, b, c, out x1, out x2);

                if (roots == 2)
                    Console.WriteLine($"Два корня: x1 = {x1:F4}, x2 = {x2:F4}");
                else if (roots == 1)
                    Console.WriteLine($"Один корень: x = {x1:F4}");
                else
                    Console.WriteLine("Действительных корней нет.");
            }
        }

        static int SolveQuadratic(double a, double b, double c, out double x1, out double x2)
        {
            x1 = double.NaN;
            x2 = double.NaN;

            if (a == 0)
            {
                if (b == 0)
                    return 0;

                x1 = -c / b;
                return 1;
            }

            double d = b * b - 4.0 * a * c;

            if (d > 0)
            {
                double sqrtD = Math.Sqrt(d);
                x1 = (-b + sqrtD) / (2.0 * a);
                x2 = (-b - sqrtD) / (2.0 * a);
                return 2;
            }
            if (d == 0)
            {
                x1 = -b / (2.0 * a);
                return 1;
            }
            return 0;
        }

        static void Task3_Factorials()
        {
            Console.WriteLine("3. Факториалы десяти чисел");
            Console.WriteLine("Введите 10 целых чисел (от 0 до 20):");

            for (int i = 1; i <= 10; i++)
            {
                int number = ReadInt($"Число №{i}: ");

                if (number < 0)
                {
                    Console.WriteLine("Факториал не определен для отрицательных чисел.");
                }
                else if (number > 20)
                {
                    Console.WriteLine("Слишком большое число: результат не поместится в ulong (введите число до 20).");
                }
                else
                {
                    ulong factorial = Factorial(number);
                    Console.WriteLine($"{number}! = {factorial}");
                }
            }
        }

        static ulong Factorial(int n)
        {
            ulong result = 1;
            for (int i = 2; i <= n; i++)
                result *= (ulong)i;
            return result;
        }

        static void Task4_DigitSums()
        {
            Console.WriteLine("4. Сумма цифр пяти чисел");

            for (int i = 1; i <= 5; i++)
            {
                long number = ReadLong($"Введите число №{i}: ");

                long sum;
                DigitSum(number, out sum);

                Console.WriteLine($"Сумма цифр числа {number}: {sum}");
            }
        }

        static void DigitSum(long n, out long s)
        {
            s = 0;
            n = Math.Abs(n);

            while (n > 0)
            {
                s += n % 10;
                n /= 10;
            }
        }

        static void Task5_LongestWord()
        {
            Console.WriteLine("5. Самое длинное слово в предложении");
            Console.Write("Введите предложение: ");
            string sentence = Console.ReadLine() ?? string.Empty;

            string longest = FindLongestWord(sentence);

            if (longest == string.Empty)
                Console.WriteLine("Предложение не содержит слов.");
            else
                Console.WriteLine($"Самое длинное слово: {longest}");
        }

        static string FindLongestWord(string sentence)
        {
            if (string.IsNullOrWhiteSpace(sentence))
                return string.Empty;

            string[] words = sentence.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            string longest = string.Empty;
            foreach (string word in words)
            {
                if (word.Length > longest.Length)
                    longest = word;
            }
            return longest;
        }

        static double ReadDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double result))
                    return result;

                Console.WriteLine("Некорректный ввод. Пожалуйста, введите число (разделитель - точка).");
            }
        }

        static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (int.TryParse(input, out int result))
                    return result;

                Console.WriteLine("Некорректный ввод. Пожалуйста, введите целое число.");
            }
        }

        static long ReadLong(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (long.TryParse(input, out long result))
                    return result;

                Console.WriteLine("Некорректный ввод. Пожалуйста, введите целое число.");
            }
        }
    }
}