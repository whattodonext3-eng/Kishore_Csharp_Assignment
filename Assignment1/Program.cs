namespace Assignment1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("C# BASIC PROGRAMS");
            Console.WriteLine("=================\n");

            OddOrEven();
            PrimeNumber();
            Factorial();
            Fibonacci();
            ReverseNumber();
            Palindrome();
        }

        static void OddOrEven()
        {
            Console.WriteLine("\nEVEN OR ODD PROGRAM");
            Console.WriteLine("------------------");

            Console.Write("Enter a number: ");
            int n = int.Parse(Console.ReadLine());

            if (n % 2 == 0)
                Console.WriteLine("Result: Even");
            else
                Console.WriteLine("Result: Odd");
            Console.WriteLine();

        }

        static void PrimeNumber()
        {
            Console.WriteLine("\nPRIME NUMBER OR NOT");
            Console.WriteLine("------------------");

            Console.Write("Enter a number: ");
            int n = int.Parse(Console.ReadLine());

            bool isPrime = n > 1;

            for (int i = 2; i <= Math.Sqrt(n); i++)
            {
                if (n % i == 0)
                {
                    isPrime = false;
                    break;
                }
            }

            Console.WriteLine(isPrime ? "Result: Prime" : "Result: Not Prime");
            Console.WriteLine();
        }

        static void Factorial()
        {
            Console.WriteLine("\nFACTORIAL NUMBER");
            Console.WriteLine("----------------");

            Console.Write("Enter a number: ");
            int n = int.Parse(Console.ReadLine());

            long fact = 1;
            for (int i = 1; i <= n; i++)
            {
                fact *= i;
            }

            Console.WriteLine($"Factorial of {n} is: {fact}");
            Console.WriteLine();
        }

        static void Fibonacci()
        {
            Console.WriteLine("\nFIBONACCI SERIES");
            Console.WriteLine("----------------");

            Console.Write("Enter number of terms: ");
            int n = int.Parse(Console.ReadLine());

            int a = 0, b = 1;

            Console.Write("Series: ");
            for (int i = 1; i <= n; i++)
            {
                Console.Write(a + " ");
                int next = a + b;
                a = b;
                b = next;
            }
            Console.WriteLine();
            Console.WriteLine();
        }

        static void ReverseNumber()
        {
            Console.WriteLine("\nREVERSE NUMBER");
            Console.WriteLine("----------------");

            Console.Write("Enter a number: ");
            int num = int.Parse(Console.ReadLine());

            int reverse = 0;
            while (num != 0)
            {
                int digit = num % 10;
                reverse = reverse * 10 + digit;
                num /= 10;
            }

            Console.WriteLine("Reversed number: " + reverse);
        }

        static void Palindrome()
        {
            Console.WriteLine("\nPALINDROME CHECK");
            Console.WriteLine("----------------");

            Console.Write("Enter a number: ");
            int num = int.Parse(Console.ReadLine());

            int original = num;
            int reverse = 0;

            while (num != 0)
            {
                int digit = num % 10;
                reverse = reverse * 10 + digit;
                num /= 10;
            }

            if (original == reverse)
                Console.WriteLine("Result: Palindrome Number");
            else
                Console.WriteLine("Result: Not a Palindrome Number");
            Console.WriteLine();
        }
    }
}