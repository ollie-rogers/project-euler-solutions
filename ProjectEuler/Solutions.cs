

using System.Diagnostics.Metrics;
using System.Globalization;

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
}