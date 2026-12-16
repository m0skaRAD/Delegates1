namespace Delegates1
{
    internal class Program
    {
        public delegate void Message(string message);

        static void PrintUpper(string text)
        {
            Console.WriteLine(text.ToUpper());
        }

        static void PrintLower(string text)
        {
            Console.WriteLine(text.ToLower());
        }

        static void PrintWithPrefix(string text)
        {
            Console.WriteLine($"[INFO]: {text}");
        }

        public delegate int Math(int a, int b);

        static int Add(int a, int b)
        {
            return a + b;
        }

        static int Subtract(int a, int b)
        {
            return a - b;
        }

        static int Multiply(int a, int b)
        {
            return a * b;
        }
        static bool IsEven(int number)
        {
            return number % 2 == 0;
        }

        static bool IsOdd(int number)
        {
            return number % 2 != 0;
        }

        static bool IsPrime(int number)
        {
            if (number < 2)
            {
                return false;
            }

            for (int i = 2; i * i <= number; i++)
            {
                if (number % i == 0)
                {
                    return false;
                }
            }

            return true;
        }

        static bool IsFibonacci(int number)
        {
            if (number < 0)
            {
                return false;
            }

            int a = 0;
            int b = 1;

            while (a < number)
            {
                int temp = a + b;
                a = b;
                b = temp;
            }

            return a == number;
        }

        static void WriteLogToFile(string action, string info)
        {
            string line = $"{DateTime.Now} {action} {info}";
            Console.WriteLine(line);
            File.AppendAllText("log.txt", line + Environment.NewLine);
        }

        static void Main(string[] args)
        {
            Message msg = PrintUpper;
            msg("Hello World");

            msg = PrintLower;
            msg("Hello World");

            msg = PrintWithPrefix;
            msg("Hello World");


            Math mat;

            mat = Add;
            Console.WriteLine(mat(10, 4));

            mat = Subtract;
            Console.WriteLine(mat(10, 4));

            mat = Multiply;
            Console.WriteLine(mat(10, 4));


            Predicate<int> check;
            int Number = 13;

            check = IsEven;
            Console.WriteLine(check(Number));

            check = IsOdd;
            Console.WriteLine(check(Number));

            check = IsPrime;
            Console.WriteLine(check(Number));

            check = IsFibonacci;
            Console.WriteLine(check(Number));

            Math mat1;

            mat1 = Add;
            Console.WriteLine(mat1?.Invoke(10, 4));

            mat1 = Subtract;
            Console.WriteLine(mat1?.Invoke(10, 4));

            mat1 = Multiply;
            Console.WriteLine(mat1?.Invoke(10, 4));

            TrackedList<string> list = new TrackedList<string>();
            list.OnCollectionChanged += WriteLogToFile;

            list.Add("A");
            list.Add("B");
            list.Update(0, "C");
            list.Remove("B");
        }
    }
}
