

using System.Diagnostics.Metrics;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;

public static class Solutions
{
  /// <summary>
  /// Finds the sum of the odd squares from the fisrt
  /// 296,000 square numbers
  /// </summary>
  public static void Solution0()
  {
    long sum = 0;

    for (long i=1; i < 296000; i+=2)
    {
      sum += i*i;
    }

    Console.WriteLine($"Solution Zero: {sum}");
  }

  /// <summary>
  /// Christian Goldbachs other conjecture
  /// </summary>
  public static void Solution46()
  {
    long currentNumber = 1;

    List<long> seenNumbers = new();
    List<long> primeNumbers = new();
    List<long> squareNumbers = new();

    long answer = 0;
    bool foundAnswer = false;

    // while the answer has not been found
    while (!foundAnswer)
    {
      bool currentNumberIsPrime = true;

      foreach (long number in seenNumbers)
      {
        // if a number is divisible by something that is not 1
        if ((currentNumber % number) == 0 && number != 1)
        {
          currentNumberIsPrime = false;
        }
        // dont let it record 1 as prime
        if (currentNumber == 1)
        {
          currentNumberIsPrime = false;
        }
      }

      if (currentNumberIsPrime || currentNumber == 2)
      {
        primeNumbers.Add(currentNumber);
      }
      else if ((currentNumber % 2) != 0)
      {
        bool metCondition = false;

        foreach (long prime in primeNumbers)
        {
          foreach (long square in squareNumbers)
          {
            if ((prime + square*2) == currentNumber)
            {
              metCondition = true;
            }
          }
        }

        if (!metCondition)
        {
          foundAnswer = true;
          answer = currentNumber;
        }
      }

      Console.WriteLine($"Current number: {currentNumber}, foundAnswer: {foundAnswer}");

      seenNumbers.Add(currentNumber);
      squareNumbers.Add(currentNumber*currentNumber);
      currentNumber++;
    }

    Console.WriteLine($"The first odd composite number which is not constructable from a prime and double a square is: {answer}.");
  }

  /// <summary>
  /// Triagnular, pentagonal and hexagonal numbers
  /// </summary>
  public static void Solution45()
  {
    // start at 144 because asking for next after 143
    int hexagonalIndex = 144;
    long answer = 0;

    bool foundSolution = false;

    while(!foundSolution)
    {
      long currentHexagonal = CalculateHexagonal(hexagonalIndex);

      bool isTriangle = CheckIfTriangle(currentHexagonal);

      bool isPentagon = CheckIfPentagonal(currentHexagonal);

      if (isPentagon && isTriangle)
      {
        answer = currentHexagonal;
        foundSolution = true;
      }
      else
      {
        hexagonalIndex++;
      }
    }

    Console.WriteLine($"Hexagon index: {hexagonalIndex}");
    Console.WriteLine($"Number: {answer}");
  }

  /// <summary>
  /// Helper function to check if input number is a traingle
  /// </summary>
  /// <param name="number"></param>
  /// <returns></returns>
  public static bool CheckIfTriangle(long number)
  {
    bool isTriangle = false;

    double n = (Math.Sqrt(1 + 8*number) - 1)/2;

    if ((n % 1) == 0)
    {
      isTriangle = true;
      Console.WriteLine($"Triangle index: {n}");
    }

    return isTriangle;
  }

  /// <summary>
  /// Helper function to check if input number is a pentagon
  /// </summary>
  /// <param name="number"></param>
  /// <returns></returns>
  public static bool CheckIfPentagonal(long number)
  {
    bool isPentagonal = false;

    double n = (1 + Math.Sqrt(1 + 24*number))/6;

    if ((n % 1) == 0)
    {
      isPentagonal = true;
      Console.WriteLine($"Pentagon index: {n}");
    }

    return isPentagonal;
  }

  /// <summary>
  /// Helper function to calculate hexagonal number
  /// </summary>
  /// <param name="n"></param>
  /// <returns></returns>
  public static long CalculateHexagonal(int n)
  {
    return n*(2*n - 1);
  }

  /// <summary>
  /// Largest exponent
  /// </summary>
  public static void Solution99()
  {
    List<long> bases = new();
    List<long> exponents = new();

    int indexOfBiggest = 0;

    string path = @"C:\Users\tracy\OneDrive\Documents\2026\2027\Project Euler\base_and_exponent_pairs.txt";

    foreach (string line in File.ReadAllLines(path))
    {
        string[] parts = line.Split(',');

        bases.Add(long.Parse(parts[0]));
        exponents.Add(long.Parse(parts[1]));
    }

    double largestLogarithm = 0;

    for (int i=0; i < bases.Count(); i++)
    {
      double baseExponentLogarithm = CalculateLogarithm(bases[i], exponents[i]);

      if (baseExponentLogarithm > largestLogarithm)
      {
        largestLogarithm = baseExponentLogarithm;
        indexOfBiggest = i;
      }
    }

    Console.WriteLine($"Largest pair was line number: {indexOfBiggest+1}");
  }

  /// <summary>
  /// Helper function to calculate the natural logarithm of a base exponent pair
  /// </summary>
  /// <param name="baseNum"></param>
  /// <param name="exponent"></param>
  /// <returns></returns>
  public static double CalculateLogarithm(double baseNum, double exponent)
  {
    return exponent*Math.Log(baseNum);
  }

  /// <summary>
  /// Digit factorial chains
  /// </summary>
  public static void Solution74()
  {
    Dictionary<long, int> chainLengths = new Dictionary<long, int>
    {
      {169, 3},
      {363601, 3},
      {1454, 3},
      {45361, 2},
      {45362, 2},
      {871, 2},
      {872, 2},
      {145, 1},
      {2, 1},
      {40585, 1}
    };

    List<long> sixtyTerms = new();

    long startingNumber = 69;

    while (startingNumber < 1000000)
    {
      bool repeating = false;

      List<long> currentChain = new();

      long currentNumber = startingNumber;

      while (!repeating)
      {
        if (chainLengths.Keys.Contains(currentNumber))
        {
          AddToChainLengths(currentChain, currentNumber, chainLengths);

          if ((currentChain.Count() + chainLengths[currentNumber]) == 60)
          {
            sixtyTerms.Add(startingNumber);
          }

          repeating = true;
        } else
        {
          currentChain.Add(currentNumber);
          currentNumber = FindNextNumber(currentNumber);
        }
      }

      if (startingNumber % 1000 == 0)
      {
        Console.WriteLine(startingNumber);
      }
      startingNumber++;
    } 

    Console.WriteLine($"There were {sixtyTerms.Count()} digital factorial chains with a starting number below 1 million which reach 60 non repeating terms:");
    foreach (long ogNumber in sixtyTerms)
    {
      Console.WriteLine($"{ogNumber}");
    }
  }

  /// <summary>
  /// Finds the next number in sequence by finding the sum of the factorial of its digits
  /// </summary>
  /// <param name="number"></param>
  /// <returns></returns>
  public static long FindNextNumber(long number)
  {
    List<int> digits = number.ToString().Select(x => x - '0').ToList();
    long total = 0;

    foreach (int digit in digits)
    {
      total += Factorial(digit);
    }

    return total;
  }

  /// <summary>
  /// Calculates the factorial of a number
  /// </summary>
  /// <param name="number"></param>
  /// <returns></returns>
  public static int Factorial(int number)
  {
    int total = 1;

    for (int i=2; i <= number; i++)
    {
      total = total*i;
    }

    return total;
  }

  /// <summary>
  /// Finds the chain lengths of all numbers in the current chain and
  /// adds to the chain lengths dictionary
  /// </summary>
  /// <param name="currentChain"></param>
  /// <param name="currentNumber"></param>
  public static void AddToChainLengths(List<long> currentChain, long loopingNumber, Dictionary<long, int> chainLengths)
  {
    int loopLength = chainLengths[loopingNumber];
    int indexInChain = 0;

    foreach (long number in currentChain)
    {
      int distanceToEnd = currentChain.Count() - indexInChain + loopLength;

      chainLengths.Add(number, distanceToEnd);

      indexInChain++;
    }
  }

  /// <summary>
  /// Power digit sum
  /// </summary>
  public static void Solution16()
  {
    int sumOfDigits = 0;

    BigInteger number = BigInteger.Pow(2, 1000);

    Console.WriteLine(number);

    string stringifiedNumber = number.ToString();

    List<int> digits = stringifiedNumber.Select(c => c - '0').ToList();

    foreach (int digit in digits)
    {
      sumOfDigits += digit;
    }

    Console.WriteLine($"Sum of digits is: {sumOfDigits}");
  }

  /// <summary>
  /// Counting Sundays
  /// </summary>
  public static void Solution19()
  {
    int numFirstOfMonthSundays = 0;

    Dictionary<int, int> monthLengths = new()
    {
      { 1, 31 },
      { 2, 28 },
      { 3, 31 },
      { 4, 30 },
      { 5, 31 },
      { 6, 30 },
      { 7, 31 },
      { 8, 31 },
      { 9, 30 },
      { 10, 31 },
      { 11, 30 },
      { 12, 31 },
    };

    // tracks the day of the month of each sunday
    int sundayTracker = 6;

    for (int year = 1901; year <= 2000; year++)
    {
      bool isLeap = IsLeapYear(year);

      for (int month = 1; month <= 12; month++)
      {
        int monthLength = 0;

        if (month == 2 && isLeap)
        {
          monthLength = 29;
        }
        else
        {
          monthLength = monthLengths[month];
        }

        while(sundayTracker <= monthLength) 
        {
          if (sundayTracker == 1)
          {
            numFirstOfMonthSundays++;
          }

          sundayTracker += 7;
        }

        sundayTracker -= monthLength;
      }
    }

    Console.WriteLine($"Number of sundays on a first of the month: {numFirstOfMonthSundays}");
  }

  /// <summary>
  /// Helper function to work out whether a year is a leap year
  /// </summary>
  /// <param name="year"></param>
  /// <returns></returns>
  public static bool IsLeapYear(int year)
  {
    if (year % 4 == 0 && (year % 100 != 0 || year % 400 == 0))
    {
      return true;
    }

    return false;
  }
}