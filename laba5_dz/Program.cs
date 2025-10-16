using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba5_dz
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            ////задание 2
            //void GreetUser(string name) => Console.WriteLine($"Привет, {name}! Добро пожаловать в программу!");
            //Console.Write("Введите имя: ");
            //string a = Console.ReadLine();
            //GreetUser(a);
            ////задание 3
            //void AddNumbers(int num1, int num2) => Console.WriteLine(num2 + num1);
            //AddNumbers(1, 2);
            ////задание 4
            //bool IsEven(int num)
            //{
            //    if (num % 2 == 0)
            //    {
            //        return true;
            //    }
            //    else
            //    {
            //        return false;
            //    }
            //}
            //Console.WriteLine(IsEven(4));
            ////задание 5
            //int FindMax(int[] numbers)
            //{
            //    int max = numbers[0];
            //    foreach (int number in numbers)
            //    {
            //        if (number > max) { max = number; }
            //    }
            //    return max;
            //}
            //int[] numbers = [1, 2, 3, 4, 5];
            //Console.WriteLine(FindMax(numbers));
            ////задание 6
            //int ConvertCelsiusToFahrenheit(int temp)
            //{
            //    return temp * (9 / 5) + 32;
            //}
            //Console.WriteLine(ConvertCelsiusToFahrenheit(20));
            ////задание 7

            //int CountVowels(string stroka)
            //{
            //    int count = 0;
            //    string alphabet = "aeiou";
            //    foreach (var c in stroka.Split())
            //    {
            //        foreach (var c1 in c)
            //        {
            //            foreach (var c2 in alphabet)
            //            {
            //                if (c1 == c2) { count += 1; }
            //            }
            //        }
            //    }
            //    return count;
            //}
            //Console.WriteLine(CountVowels("Hello world!"));
            ////задание 8
            //void GeneratePassword(int length)
            //{
            //    string res = "";
            //    Random random = new Random();
            //    for (int i = 0; i < length; i++)
            //    {
            //        int num = random.Next(0, 100);
            //        if (num % 2 == 0) { res += num.ToString(); }
            //        else
            //        {
            //            int parol = random.Next(1, 26);
            //            char[] strparol = ['a','b','c','d','e','f','g','h','i','j','k','l','m',
            //       'n','o','p','q','r','s','t','u','v','w','x','y','z'];
            //            res += strparol[parol];

            //        }
            //    }
            //    Console.WriteLine(res);

            //}
            //GeneratePassword(7);
            ////задание 9
            //void IsPalindrome(string stroka)
            //{
            //    List<string> s1 = [];
            //    List<string> s2 = [];
            //    bool a = true;

            //    foreach (var c in stroka.Split())
            //    {
            //        foreach (var c1 in c)
            //        {
            //            s1.Add(c1.ToString());
            //        }
            //    }
            //    for (int i = s1.Count - 1; i >= 0; i--)
            //    {
            //        s2.Add(s1[i]);
            //    }
            //    for (int i = 0; i < s1.Count; i++)
            //    {
            //        if (s1[i] != s2[i])
            //        {
            //            a = false;
            //        }
            //        break;
            //    }
            //    if (a) { Console.WriteLine("true"); }

            //}
            //IsPalindrome("радар");
            ////задание 10
            //string[] ReverseArray(string stroka)
            //{
            //    List<string> s1 = [];
            //    List<string> s2 = [];
            //    foreach (var c in stroka.Split())
            //    {
            //        foreach (var c1 in c)
            //        {
            //            s1.Add(c1.ToString());
            //        }
            //    }
            //    for (int i = s1.Count - 1; i >= 0; i--)
            //    {
            //        s2.Add(s1[i]);
            //    }
            //    foreach (string a in s2) { Console.Write(a); }
            //    return s2.ToArray();
            //}
            //Console.WriteLine(ReverseArray("hfjf344"));
            ////задание 11
            //void Summa(int a, int b) { Console.WriteLine(a + b); }
            //void Minus(int a, int b) { Console.WriteLine(a - b); }
            //void Proizv(int a, int b) { Console.WriteLine(a * b); }
            //void Delen(int a, int b) { Console.WriteLine(a / b); }
            //void Menu(int a, int b, char operain)
            //{
            //    switch (operain)
            //    {
            //        case '+': Summa(a, b); break;
            //        case '-': Minus(a, b); break;
            //        case '*': Proizv(a, b); break;
            //        case '/': Delen(a, b); break;
            //    }
            //}
            //Menu(3, 5, '+');
            //задание 12
            bool IsPrime(int num)
            {
                if (num <= 1) { return false; }
                for (int i = 2; i < num; i++)
                {
                    if (num % i == 0) { return false; }
                }
                return true;
            }
            Console.WriteLine(IsPrime(13));
            void IPrintPrimesUpTo(int n)
            {
                bool a = true;
                for (int i = 2; i < n; i++)
                {
                    a = true;
                    for (int j = 2; j < i; j++)
                    {
                        if (i % j == 0) { a = false; break; }
                    }
                    if (a)
                    {
                        Console.WriteLine(i);
                    }

                }
            }
            Console.WriteLine(IsPrime(13));
            IPrintPrimesUpTo(20);
        }
    }
}
