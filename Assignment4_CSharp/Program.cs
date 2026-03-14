using System;

namespace Assignment4_CSharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ===============================
            // Q1
            // Passing value type by value and by reference
            // ===============================
            int a = 10;
            int b = 10;

            Console.WriteLine("Q1:");
            Console.WriteLine("Before PassByValue: a = " + a);
            PassByValue(a);
            Console.WriteLine("After PassByValue: a = " + a);

            Console.WriteLine("Before PassByReference: b = " + b);
            PassByReference(ref b);
            Console.WriteLine("After PassByReference: b = " + b);

            Console.WriteLine("Value type by value: sends a copy, so original variable does not change.");
            Console.WriteLine("Value type by reference: sends the original variable, so it changes.");
            Console.WriteLine("\n---------------------\n");


            // ===============================
            // Q2
            // Passing reference type by value and by reference
            // ===============================
            Person p1 = new Person();
            p1.Name = "Ali";

            Console.WriteLine("Q2:");
            Console.WriteLine("Before ChangeObjectByValue: " + p1.Name);
            ChangeObjectByValue(p1);
            Console.WriteLine("After ChangeObjectByValue: " + p1.Name);

            ChangeReferenceByValue(p1);
            Console.WriteLine("After ChangeReferenceByValue: " + p1.Name);

            ChangeReferenceByReference(ref p1);
            Console.WriteLine("After ChangeReferenceByReference: " + p1.Name);

            Console.WriteLine("Reference type by value: a copy of the reference is sent.");
            Console.WriteLine("You can change object data, but if you assign a new object inside function, original reference will not change.");
            Console.WriteLine("Reference type by reference: the original reference itself is sent, so assigning a new object changes the caller variable.");
            Console.WriteLine("\n---------------------\n");


            // ===============================
            // Q3
            // Function accepts 4 parameters and returns sum and subtraction
            // ===============================
            Console.WriteLine("Q3:");
            Console.Write("Enter first number: ");
            double n1 = double.Parse(Console.ReadLine());

            Console.Write("Enter second number: ");
            double n2 = double.Parse(Console.ReadLine());

            Console.Write("Enter third number: ");
            double n3 = double.Parse(Console.ReadLine());

            Console.Write("Enter fourth number: ");
            double n4 = double.Parse(Console.ReadLine());

            Calculate(n1, n2, n3, n4, out double sumResult, out double subResult);

            Console.WriteLine("Summation = " + sumResult);
            Console.WriteLine("Subtraction = " + subResult);
            Console.WriteLine("\n---------------------\n");


            // ===============================
            // Q4
            // Sum of digits of a number
            // ===============================
            Console.WriteLine("Q4:");
            Console.Write("Enter a number: ");
            int number = int.Parse(Console.ReadLine());

            int digitsSum = SumDigits(number);
            Console.WriteLine("The sum of the digits of the number " + number + " is: " + digitsSum);
            Console.WriteLine("\n---------------------\n");


            // ===============================
            // Q5
            // IsPrime function
            // ===============================
            Console.WriteLine("Q5:");
            Console.Write("Enter an integer number: ");
            int primeNumber = int.Parse(Console.ReadLine());

            bool isPrimeResult = IsPrime(primeNumber);
            Console.WriteLine("IsPrime = " + isPrimeResult);
            Console.WriteLine("\n---------------------\n");


            // ===============================
            // Q6
            // MinMaxArray using reference parameters
            // ===============================
            Console.WriteLine("Q6:");
            Console.Write("Enter array size: ");
            int size = int.Parse(Console.ReadLine());

            int[] arr = new int[size];

            for (int i = 0; i < size; i++)
            {
                Console.Write("Element " + i + ": ");
                arr[i] = int.Parse(Console.ReadLine());
            }

            int min = 0;
            int max = 0;
            MinMaxArray(arr, ref min, ref max);

            Console.WriteLine("Minimum = " + min);
            Console.WriteLine("Maximum = " + max);
            Console.WriteLine("\n---------------------\n");


            // ===============================
            // Q7
            // Iterative factorial
            // ===============================
            Console.WriteLine("Q7:");
            Console.Write("Enter a number: ");
            int factNumber = int.Parse(Console.ReadLine());

            long factResult = Factorial(factNumber);
            Console.WriteLine("Factorial = " + factResult);
            Console.WriteLine("\n---------------------\n");


            // ===============================
            // Q8
            // ChangeChar function
            // ===============================
            Console.WriteLine("Q8:");
            Console.Write("Enter a string: ");
            string text = Console.ReadLine();

            Console.Write("Enter position (0 based): ");
            int position = int.Parse(Console.ReadLine());

            Console.Write("Enter new character: ");
            char newChar = char.Parse(Console.ReadLine());

            string changedText = ChangeChar(text, position, newChar);
            Console.WriteLine("Updated string: " + changedText);
        }


        // Q1
        static void PassByValue(int x)
        {
            x = 20;
        }

        static void PassByReference(ref int x)
        {
            x = 20;
        }


        // Q2
        static void ChangeObjectByValue(Person person)
        {
            person.Name = "Omar";
        }

        static void ChangeReferenceByValue(Person person)
        {
            person = new Person();
            person.Name = "Mona";
        }

        static void ChangeReferenceByReference(ref Person person)
        {
            person = new Person();
            person.Name = "Sara";
        }


        // Q3
        static void Calculate(double a, double b, double c, double d, out double sum, out double sub)
        {
            sum = a + b + c + d;
            sub = a - b - c - d;
        }


        // Q4
        static int SumDigits(int number)
        {
            number = Math.Abs(number);
            int sum = 0;

            while (number > 0)
            {
                sum += number % 10;
                number /= 10;
            }

            return sum;
        }


        // Q5
        static bool IsPrime(int number)
        {
            if (number < 2)
                return false;

            for (int i = 2; i < number; i++)
            {
                if (number % i == 0)
                    return false;
            }

            return true;
        }


        // Q6
        static void MinMaxArray(int[] arr, ref int min, ref int max)
        {
            min = arr[0];
            max = arr[0];

            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i] < min)
                    min = arr[i];

                if (arr[i] > max)
                    max = arr[i];
            }
        }


        // Q7
        static long Factorial(int number)
        {
            long result = 1;

            for (int i = 1; i <= number; i++)
            {
                result *= i;
            }

            return result;
        }


        // Q8
        static string ChangeChar(string text, int position, char newChar)
        {
            if (position < 0 || position >= text.Length)
                return text;

            char[] chars = text.ToCharArray();
            chars[position] = newChar;

            return new string(chars);
        }
    }


    class Person
    {
        public string Name;
    }
}