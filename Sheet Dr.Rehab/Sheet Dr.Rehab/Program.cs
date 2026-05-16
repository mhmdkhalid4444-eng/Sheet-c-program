namespace Sheet_Dr.Rehab
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 : Positive, Negative, or Zero

            //Console.Write("Enter number: ");
            //int num1 = int.Parse(Console.ReadLine());

            //if (num1 > 0)
            //    Console.WriteLine("Positive");
            //else if (num1 < 0)
            //    Console.WriteLine("Negative");
            //else
            //    Console.WriteLine("Zero");

            #endregion


            #region Q2 : Day Name

            //Console.Write("\nEnter day number (1-7): ");
            //int day = int.Parse(Console.ReadLine());

            //switch (day)
            //{
            //    case 1:
            //        Console.WriteLine("Sunday");
            //        break;

            //    case 2:
            //        Console.WriteLine("Monday");
            //        break;

            //    case 3:
            //        Console.WriteLine("Tuesday");
            //        break;

            //    case 4:
            //        Console.WriteLine("Wednesday");
            //        break;

            //    case 5:
            //        Console.WriteLine("Thursday");
            //        break;

            //    case 6:
            //        Console.WriteLine("Friday");
            //        break;

            //    case 7:
            //        Console.WriteLine("Saturday");
            //        break;

            //    default:
            //        Console.WriteLine("Invalid Day");
            //        break;
            //}

            #endregion


            #region Q3 : Multiplication Table

            //Console.Write("\nEnter number for multiplication table: ");
            //int tableNum = int.Parse(Console.ReadLine());

            //for (int i = 1; i <= 12; i++)
            //{
            //    Console.WriteLine($"{tableNum} x {i} = {tableNum * i}");
            //}

            #endregion


            #region Q4 : Strictly Identical Arrays

            //int[] arr1 = { 1, 2, 3 };
            //int[] arr2 = { 1, 2, 3 };

            //bool identical = true;

            //if (arr1.Length != arr2.Length)
            //{
            //    identical = false;
            //}
            //else
            //{
            //    for (int i = 0; i < arr1.Length; i++)
            //    {
            //        if (arr1[i] != arr2[i])
            //        {
            //            identical = false;
            //            break;
            //        }
            //    }
            //}

            //Console.WriteLine($"\nStrictly Identical = {identical}");

            #endregion


            #region Q5 : Same Elements Regardless of Order

            //int[] array1 = { 3, 1, 2 };
            //int[] array2 = { 2, 3, 1 };

            //Array.Sort(array1);
            //Array.Sort(array2);

            //bool same = true;

            //for (int i = 0; i < array1.Length; i++)
            //{
            //    if (array1[i] != array2[i])
            //    {
            //        same = false;
            //        break;
            //    }
            //}

            //Console.WriteLine($"Same Elements = {same}");

            #endregion


            #region Q6 : Prime Number Check

            //Console.Write("\nEnter number to check prime: ");
            //int primeNum = int.Parse(Console.ReadLine());

            //if (IsPrime(primeNum))
            //    Console.WriteLine("Prime");
            //else
            //    Console.WriteLine("Not Prime");

            //#endregion


            //#region Q7 : Prime Numbers from 1 to 50

            //Console.WriteLine("\nPrime Numbers from 1 to 50:");

            //for (int i = 1; i <= 50; i++)
            //{
            //    if (IsPrime(i))
            //    {
            //        Console.Write(i + " ");
            //    }
            //}

            //Console.WriteLine();

            #endregion


            #region Q8 : Count Occurrences

            //int[] numbers = { 1, 2, 2, 3, 1, 4, 2 };

            //Dictionary<int, int> counts = new Dictionary<int, int>();

            //foreach (int num in numbers)
            //{
            //    if (counts.ContainsKey(num))
            //        counts[num]++;
            //    else
            //        counts[num] = 1;
            //}

            //Console.WriteLine("\nOccurrences:");

            //foreach (var item in counts)
            //{
            //    Console.WriteLine($"{item.Key} occurs {item.Value} times");
            //}

            #endregion


            #region Q9 : Grade System

            //Console.Write("\nEnter score: ");
            //int score = int.Parse(Console.ReadLine());

            //if (score >= 90)
            //    Console.WriteLine("Grade A");
            //else if (score >= 80)
            //    Console.WriteLine("Grade B");
            //else if (score >= 70)
            //    Console.WriteLine("Grade C");
            //else if (score >= 60)
            //    Console.WriteLine("Grade D");
            //else
            //    Console.WriteLine("Grade F");

            #endregion


            #region Q10 : Fibonacci Sequence

            //Console.WriteLine("\nFibonacci Sequence:");

            //int first = 0;
            //int second = 1;

            //Console.Write(first + " " + second + " ");

            //for (int i = 3; i <= 10; i++)
            //{
            //    int next = first + second;

            //    Console.Write(next + " ");

            //    first = second;
            //    second = next;
            //}

            //Console.WriteLine();

            #endregion


            #region Q11 : Second Largest Element

            //int[] secondLargestArray = { 5, 8, 2, 10, 7 };

            //Array.Sort(secondLargestArray);

            //int secondLargest = secondLargestArray[secondLargestArray.Length - 2];

            //Console.WriteLine($"\nSecond Largest = {secondLargest}");

            #endregion


            #region Q12 : Merge Two Sorted Arrays

            //int[] sorted1 = { 1, 3, 5 };
            //int[] sorted2 = { 2, 4, 6 };

            //int[] merged = new int[sorted1.Length + sorted2.Length];

            //sorted1.CopyTo(merged, 0);
            //sorted2.CopyTo(merged, sorted1.Length);

            //Array.Sort(merged);

            //Console.WriteLine("\nMerged Array:");

            //foreach (int num in merged)
            //{
            //    Console.Write(num + " ");
            //}

            //Console.WriteLine();

            #endregion


            #region Q13 : Pairs Sum Equals Target

            //int[] pairArray = { 1, 2, 3, 4, 5, 6 };

            //int target = 7;

            //Console.WriteLine("\nPairs:");

            //for (int i = 0; i < pairArray.Length; i++)
            //{
            //    for (int j = i + 1; j < pairArray.Length; j++)
            //    {
            //        if (pairArray[i] + pairArray[j] == target)
            //        {
            //            Console.WriteLine($"{pairArray[i]} + {pairArray[j]} = {target}");
            //        }
            //    }
            //}

            #endregion


            #region Q14 : Unique Elements

            //int[] duplicateArray = { 1, 2, 2, 3, 4, 4, 5 };

            //HashSet<int> unique = new HashSet<int>(duplicateArray);

            //Console.WriteLine("\nUnique Elements:");

            //foreach (int num in unique)
            //{
            //    Console.Write(num + " ");
            //}

            //Console.WriteLine();

            #endregion


            #region Challenge 1 : Are Arrays Identical

            //int[] a1 = { 1, 2, 3 };
            //int[] a2 = { 3, 2, 1 };

            //Console.WriteLine($"\nAre Arrays Identical = {AreArraysIdentical(a1, a2)}");

            #endregion


            #region Challenge 2 : Count Integer Occurrences

            //Console.WriteLine("\nInteger Occurrences:");

            //CountIntegerOccurrences("2 5 6 5 4 3");

            #endregion


            #region Challenge 3 : Diamond Pattern

            //Console.WriteLine("\nDiamond Pattern:");

            //PrintDiamondPattern(5);

            #endregion


            #region Challenge 4 : String Rotation

            //string s1 = "waterbottle";
            //string s2 = "erbottlewat";

            //Console.WriteLine($"\nIs Rotation = {IsRotation(s1, s2)}");

            #endregion

        }


        #region Helper Methods

        //static bool IsPrime(int num)
        //{
        //    if (num <= 1)
        //        return false;

        //    for (int i = 2; i <= Math.Sqrt(num); i++)
        //    {
        //        if (num % i == 0)
        //            return false;
        //    }

        //    return true;
        //}


        //static bool AreArraysIdentical(int[] array1, int[] array2)
        //{
        //    if (array1.Length != array2.Length)
        //        return false;

        //    Array.Sort(array1);
        //    Array.Sort(array2);

        //    for (int i = 0; i < array1.Length; i++)
        //    {
        //        if (array1[i] != array2[i])
        //            return false;
        //    }

        //    return true;
        //}


        //static void CountIntegerOccurrences(string input)
        //{
        //    string[] nums = input.Split(' ');

        //    Dictionary<string, int> counts =
        //        new Dictionary<string, int>();

        //    foreach (string num in nums)
        //    {
        //        if (counts.ContainsKey(num))
        //            counts[num]++;
        //        else
        //            counts[num] = 1;
        //    }

        //    foreach (var item in counts)
        //    {
        //        Console.WriteLine($"{item.Key} occurs {item.Value} time(s)");
        //    }
        //}


        //static void PrintDiamondPattern(int n)
        //{
        //    for (int i = 1; i <= n; i++)
        //    {
        //        Console.WriteLine(new string('*', i));
        //    }

        //    for (int i = n - 1; i >= 1; i--)
        //    {
        //        Console.WriteLine(new string('*', i));
        //    }
        //}


        //static bool IsRotation(string s1, string s2)
        //{
        //    if (s1.Length != s2.Length)
        //        return false;

        //    string combined = s1 + s1;

        //    return combined.Contains(s2);
        //}

        #endregion
    }
}

