namespace dz1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1
            //Console.WriteLine("Enter number from 1 to 100: ");
            //int number = Convert.ToInt32(Console.ReadLine());
            //if (number < 1 || number > 100)
            //{
            //    Console.WriteLine("Error!");
            //    return;
            //}
            //if (number % 3 == 0 && number % 5 == 0)
            //{
            //    Console.WriteLine("Fizz Buzz");
            //    return;
            //}
            //if (number % 3 == 0)
            //{
            //    Console.WriteLine("Fizz");
            //}
            //else if (number % 5 == 0)
            //{
            //    Console.WriteLine("Buzz");
            //}
            //else Console.WriteLine(number);



            // 2
            //Console.WriteLine("Enter number: ");
            //int number = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("Enter percentage: ");
            //int percentage = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine($"Result: {(number * percentage / 100)}");


            // 3
            //Console.WriteLine("Enter number for number 1: ");
            //int number1 = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("Enter number for number 2: ");
            //int number2 = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("Enter number for number 3: ");
            //int number3 = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("Enter number for number 4: ");
            //int number4 = Convert.ToInt32(Console.ReadLine());
            //string numbers = Convert.ToString(number1);
            //numbers += Convert.ToString(number2);
            //numbers += Convert.ToString(number3);
            //numbers += Convert.ToString(number4);

            //int result = Convert.ToInt32(numbers);
            //Console.WriteLine($"Result: {result}");


            // 4
            //Console.WriteLine("Enter 6 digit number: ");
            //int number = Convert.ToInt32(Console.ReadLine());
            //if(number < 100000 || number > 999999)
            //{
            //    Console.WriteLine("Error! The number must be between 100000 and 999999");
            //    return; 
            //}
            //Console.WriteLine("Enter index from 1 to 6: ");
            //int index1 = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("Enter index from 1 to 6: ");
            //int index2 = Convert.ToInt32(Console.ReadLine());
            //if(index1 < 1 || index1 > 6 || index2 < 1 || index2 > 6)
            //{
            //    Console.WriteLine("Error");
            //    return;
            //}
            //string numberStr = Convert.ToString(number);

            //char[] result = numberStr.ToCharArray();
            //char temp = result[index1 - 1];
            //result[index1 - 1] = result[index2 - 1];
            //result[index2 - 1] = temp;
            //result.ToString();
            //string resultStr = new string(result);
            //Console.WriteLine($"Result: {resultStr}");


            // 6
            //Console.WriteLine("Enter temperature");
            //double temperature = Convert.ToDouble(Console.ReadLine());
            //Console.WriteLine("Do you want to convert it to Celsius or to Fahrenheit? Enter C or F");
            //char choice = Convert.ToChar(Console.ReadLine());
            //if(choice == 'C')
            //{
            //    Console.WriteLine($"Result {(temperature - 32) * 5 / 9}");
            //    return;
            //}
            //else if (choice == 'F')
            //{
            //    Console.WriteLine($"Result {(temperature * 9 / 5) + 32}");
            //    return;
            //}
            //else
            //{
            //    Console.WriteLine("Error!");
            //    return;
            //}



            // 8
            //Console.WriteLine("Enter number");
            //int number = Convert.ToInt32(Console.ReadLine());
            //string numberStr = Convert.ToString(number);
            //char[] chars = numberStr.ToCharArray();
            //int count = 1;
            //int result = 0;
            //int digitsInNumber = 0;
            //for (int i = 0; i < numberStr.Length; ++i) ++digitsInNumber;
            //for (int i = 0; i < numberStr.Length; ++i)
            //{
            //    for (int j = 0; j < digitsInNumber; ++j)
            //    {
            //        count *= chars[i] - '0';
            //    }
            //    result += count;
            //    count = 1;
            //}
            //if (number == result)
            //{
            //    Console.WriteLine("Narcissistic number");
            //}

        }
    }
}
