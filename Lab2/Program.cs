using System;

namespace Lab2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Task1
            /*
              Console.WriteLine("1) Cüt və ya Tək");
              Console.Write("Ədəd daxil edin: ");
              int number1 = int.Parse(Console.ReadLine());
              if (number1 % 2 == 0)
                  Console.WriteLine("Bu ədəd cütdür.");
              else
                  Console.WriteLine("Bu ədəd təkdir.");
              Console.WriteLine("-------------------------");
            */
            #endregion
            #region Task2
            /*
            Console.WriteLine("2) İki ədədin böyüyünü tapın");
            Console.Write("Birinci tam ədədi daxil edin: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("İkinci tam ədədi daxil edin: ");
            int b = int.Parse(Console.ReadLine());

            if (a > b)
                Console.WriteLine("Daha böyük ədəd: " + a);
            else if (b > a)
                Console.WriteLine("Daha böyük ədəd: " + b);
            else
                Console.WriteLine("Ədədlər bərabərdir.");
            Console.WriteLine("-------------------------");
            */
            #endregion
            #region Task3
            /*
             Console.WriteLine("3) Müsbət, Mənfi və ya Sıfır");
            Console.Write("Ədəd daxil edin: ");
            int number2 = int.Parse(Console.ReadLine());
            if (number2 > 0)
            Console.WriteLine("Müsbət");
            else if (number2 < 0)
            Console.WriteLine("Mənfi");
            else
            Console.WriteLine("Sıfır");
            Console.WriteLine("-------------------------");
            */
            #endregion
            #region Task4
            /*
            Console.WriteLine("4) 1-dən N-ə qədər ədədləri yazdırın");
            Console.Write("N daxil edin: ");
            int n1 = int.Parse(Console.ReadLine());
            for (int i = 1; i <= n1; i++)
            {
            Console.Write(i + " ");
            }
            Console.WriteLine();
            Console.WriteLine("-------------------------");
            */
            #endregion
            #region Task5
            /*
            Console.WriteLine("5) İlk N ədədin cəmini hesablayın");
Console.Write("N daxil edin: ");
int n2 = int.Parse(Console.ReadLine());
int sumN = 0;
for (int i = 1; i <= n2; i++)
{
sumN += i;
}
Console.WriteLine("Cəm: " + sumN);
Console.WriteLine("-------------------------");
*/
            #endregion
            #region Task6
            /*
               Console.WriteLine("6) Vurma cədvəli");
   Console.Write("Ədəd daxil edin: ");
   int multNum = int.Parse(Console.ReadLine());
   for (int i = 1; i <= 10; i++)
   {
   Console.WriteLine(multNum + " * " + i + " = " + (multNum * i));
   }
   Console.WriteLine("-------------------------");
   */
            #endregion
            #region Task7
            /*
                 Console.WriteLine("7) Ədədin rəqəmlərinin sayını tapın");
     Console.Write("Tam ədəd daxil edin: ");
     int digitNum = int.Parse(Console.ReadLine());
     int temp = Math.Abs(digitNum);
     int digitCount = 0;

     if (temp == 0)
     {
     digitCount = 1;
     }
     else
     {
     while (temp > 0)
     {
     temp /= 10;
     digitCount++;
     }
     }
     Console.WriteLine("Rəqəmlərin sayı: " + digitCount);
     Console.WriteLine("-------------------------");
     */
            #endregion
            #region Task8
            /*
                Console.WriteLine("8) Ədədi tərsinə çevirin");
    Console.Write("Tam ədəd daxil edin: ");
    int original = int.Parse(Console.ReadLine());
    int sign = original < 0 ? -1 : 1;
    int reverseNumber = 0;
    int value = Math.Abs(original);

    while (value > 0)
    {
    int qaliq = value % 10;
    reverseNumber = reverseNumber * 10 + qaliq;
    value /= 10;
    }
    reverseNumber *= sign;
    Console.WriteLine("Tərsi: " + reverseNumber);
    Console.WriteLine("-------------------------");
    */
            #endregion
            #region Task9
            /*
                      Console.WriteLine("9) Faktorial hesablayan proqram");
          Console.Write("N daxil edin: ");
          int nFact = int.Parse(Console.ReadLine());
          long fakt = 1;
          for (int i = 1; i <= nFact; i++)
          {
          fakt *= i;
          }
          Console.WriteLine(nFact + "! = " + fakt);
          Console.WriteLine("-------------------------");
          */
            #endregion
            #region Task10
            /*
                        Console.WriteLine("10) 1-dən N-ə qədər cüt və tək ədədlərin cəmi");
            Console.Write("N daxil edin: ");
            int n3 = int.Parse(Console.ReadLine());
            int evenSum = 0;
            int oddSum = 0;

            for (int i = 1; i <= n3; i++)
            {
            if (i % 2 == 0)
            evenSum += i;
            else
            oddSum += i;
            }

            Console.WriteLine("Cüt ədədlərin cəmi: " + evenSum);
            Console.WriteLine("Tək ədədlərin cəmi: " + oddSum);
            Console.WriteLine("-------------------------");
            */
            #endregion
            #region Task11
            /*
                    Console.WriteLine("11) Rəqəmlərin tərsini müqayisə et (Palindrom)");
        Console.Write("Ədəd daxil edin: ");
        int palNum = int.Parse(Console.ReadLine());
        int palTemp = Math.Abs(palNum);
        int palReverse = 0;
        int palCopy = palTemp;

        while (palTemp > 0)
        {
        int q = palTemp % 10;
        palReverse = palReverse * 10 + q;
        palTemp /= 10;
        }

        if (palCopy == palReverse)
        Console.WriteLine("Palindrom ədəddir.");
        else
        Console.WriteLine("Palindrom deyil.");
        Console.WriteLine("-------------------------");
        */
            #endregion
            #region Task12
            /*
                        Console.WriteLine("12) Sait və samit sayını tapın");
            Console.Write("Söz daxil edin: ");
            string word = Console.ReadLine();

            int vowelCount = 0;
            int consonantCount = 0;
            string vowels = "aeiouəıöü";

            foreach (char ch in word)
            {
            char lower = char.ToLower(ch);
            if (vowels.Contains(lower))
            {
            vowelCount++;
            }
            else if (char.IsLetter(lower))
            {
            consonantCount++;
            }
            }

            Console.WriteLine("Saitlərin sayı: " + vowelCount);
            Console.WriteLine("Samitlərin sayı: " + consonantCount);
            Console.WriteLine("-------------------------");
            */
            #endregion
            #region Task13
            /*
                        Console.WriteLine("13) 1-dən N-ə qədər həm 3-ə, həm də 5-ə bölünən ədədlər");
            Console.Write("N daxil edin: ");
            int n4 = int.Parse(Console.ReadLine());
            for (int i = 1; i <= n4; i++)
            {
            if (i % 3 == 0 && i % 5 == 0)
            {
            Console.Write(i + " ");
            }
            }
            Console.WriteLine();
            Console.WriteLine("-------------------------");
            */
            #endregion
            #region Task 14
            /*
                        Console.WriteLine("14) İlk və son rəqəmi dəyişdirin");
            Console.Write("Ən azı iki rəqəmli tam ədəd daxil edin: ");
            int swapNum = int.Parse(Console.ReadLine());
            int absSwap = Math.Abs(swapNum);

            if (absSwap < 10)
            {
            Console.WriteLine("Bir rəqəmli ədəd – dəyişiklik yoxdur: " + swapNum);
            }
            else
            {
            int lastDigit = absSwap % 10;

            int pow = 1;
            int tempSwap = absSwap;
            while (tempSwap >= 10)
            {
            tempSwap /= 10;
            pow *= 10;
            }
            int firstDigit = tempSwap;

            int middle = absSwap % pow;          // sonuncu rəqəm də daxil
            int middleWithoutLast = middle / 10; // ortadakı rəqəmlər

            int newAbs = lastDigit * pow + middleWithoutLast * 10 + firstDigit;

            if (swapNum < 0)
            newAbs = -newAbs;

            Console.WriteLine("Yeni ədəd: " + newAbs);
            }
            Console.WriteLine("-------------------------");
            */
            #endregion
            #region Task15
            /*
            Console.WriteLine("15) Sadə parol yoxlamaq");
Console.Write("Parolu daxil edin: ");
string password = Console.ReadLine();

if (password == "secret123")
Console.WriteLine("Giriş icazə verildi.");
else
Console.WriteLine("Yanlış parol.");
Console.WriteLine("-------------------------");
*/
            #endregion
            #region Task16
            /*
                        Console.WriteLine("16) Ədəd tapma oyunu (1-20)");
            Random rnd = new Random();
            int secret = rnd.Next(1, 21);
            int guess = 0;

            while (guess != secret)
            {
            Console.Write("Təxmininiz: ");
            guess = int.Parse(Console.ReadLine());

            if (guess > secret)
            Console.WriteLine("Çox böyükdür.");
            else if (guess < secret)
            Console.WriteLine("Çox kiçikdir.");
            else
            Console.WriteLine("Düz tapdınız!");
            }
            Console.WriteLine("-------------------------");
            */
            #endregion
            #region Task17
            /*
                        Console.WriteLine("17) Sadə ədəd (prime) yoxlama");
            Console.Write("Ədəd daxil edin: ");
            int primeNum = int.Parse(Console.ReadLine());

            bool isPrime = true;

            if (primeNum <= 1)
            {
            isPrime = false;
            }
            else
            {
            for (int i = 2; i * i <= primeNum; i++)
            {
            if (primeNum % i == 0)
            {
            isPrime = false;
            break;
            }
            }
            }

            if (isPrime)
            Console.WriteLine("Sadə ədəddir.");
            else
            Console.WriteLine("Sadə ədəd deyil.");
            Console.WriteLine("-------------------------");
            */
            #endregion
            #region Task18
            /*
                       Console.WriteLine("18) Üçbucaq şəklində ulduz patterni");
           Console.Write("Sətir sayı (məs: 5) daxil edin: ");
           int lines = int.Parse(Console.ReadLine());

           for (int i = 1; i <= lines; i++)
           {
           for (int j = 1; j <= i; j++)
           {
           Console.Write("*");
           }
           Console.WriteLine();
           }

           Console.WriteLine("Bütün tapşırıqlar bitdi. Çıxmaq üçün hər hansı düyməni basın.");
           Console.ReadKey();
            */
            #endregion
        }
}
}