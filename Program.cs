namespace Module11hw
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //    string primePath = "./prime.txt";
            //    string fibPath = "./fibonacci.txt";

            //    int primeCount = 0;
            //    int fibCount = 0;

            //    using (FileStream primeStream = new FileStream(primePath
            //                                                , FileMode.OpenOrCreate
            //                                                , FileAccess.ReadWrite
            //                                                , FileShare.None))
            //    {
            //        using (StreamWriter writer = new StreamWriter(primeStream))
            //        {
            //            for (int i = 1; i <= 100; i++)
            //            {
            //                if (IsPrime(i))
            //                {
            //                    writer.WriteLine(i);
            //                    primeCount++;
            //                }
            //            }
            //        }
            //    }

            //    using (FileStream fibStream = new FileStream(fibPath
            //                                              , FileMode.OpenOrCreate
            //                                              , FileAccess.ReadWrite
            //                                              , FileShare.None))
            //    {
            //        using (StreamWriter writer = new StreamWriter(fibStream))
            //        {
            //            for (int i = 1; i <= 100; i++)
            //            {
            //                if (IsFibonacci(i))
            //                {
            //                    writer.WriteLine(i);
            //                    fibCount++;
            //                }
            //            }
            //        }
            //    }

            //    Console.WriteLine("prime nums: " + primeCount);
            //    Console.WriteLine("fibonacci nums: " + fibCount);
            //}

            //static bool IsPrime(int value)
            //{
            //    if (value < 2)
            //    {
            //        return false;
            //    }

            //    for (int i = 2; i < value; i++)
            //    {
            //        if (value % i == 0)
            //        {
            //            return false;
            //        }
            //    }

            //    return true;
            //}

            //static bool IsFibonacci(int value)
            //{
            //    if (value == 0 || value == 1)
            //    {
            //        return true;
            //    }

            //    int num1 = 0;
            //    int num2 = 1;
            //    int num3 = 1;

            //    while (num3 < value)
            //    {
            //        num3 = num1 + num2;
            //        num1 = num2;
            //        num2 = num3;
            //    }

            //    if (num3 == value)
            //    {
            //        return true;
            //    }

            //    return false;

            string inputPath = "./numbers.txt";

            string positivePath = "./positive.txt";
            string negativePath = "./negative.txt";
            string twoDigitPath = "./two_digit.txt";
            string fiveDigitPath = "./five_digit.txt";

            int positiveCount = 0;
            int negativeCount = 0;
            int twoDigitCount = 0;
            int fiveDigitCount = 0;

            using (FileStream inputStream = new FileStream(inputPath
                                                        , FileMode.OpenOrCreate
                                                        , FileAccess.ReadWrite
                                                        , FileShare.None))
            {
                using (StreamReader reader = new StreamReader(inputStream))
                {
                    using (FileStream positiveStream = new FileStream(positivePath
                                                                    , FileMode.OpenOrCreate
                                                                    , FileAccess.ReadWrite
                                                                    , FileShare.None))
                    {
                        using (StreamWriter positiveWriter = new StreamWriter(positiveStream))
                        {
                            using (FileStream negativeStream = new FileStream(negativePath
                                                                            , FileMode.OpenOrCreate
                                                                            , FileAccess.ReadWrite
                                                                            , FileShare.None))
                            {
                                using (StreamWriter negativeWriter = new StreamWriter(negativeStream))
                                {
                                    using (FileStream twoDigitStream = new FileStream(twoDigitPath
                                                                                    , FileMode.OpenOrCreate
                                                                                    , FileAccess.ReadWrite
                                                                                    , FileShare.None))
                                    {
                                        using (StreamWriter twoDigitWriter = new StreamWriter(twoDigitStream))
                                        {
                                            using (FileStream fiveDigitStream = new FileStream(fiveDigitPath
                                                                                            , FileMode.OpenOrCreate
                                                                                            , FileAccess.ReadWrite
                                                                                            , FileShare.None))
                                            {
                                                using (StreamWriter fiveDigitWriter = new StreamWriter(fiveDigitStream))
                                                {
                                                    string line;

                                                    while ((line = reader.ReadLine()) != null)
                                                    {
                                                        int value = int.Parse(line);

                                                        if (value > 0)
                                                        {
                                                            positiveWriter.WriteLine(value);
                                                            positiveCount++;
                                                        }

                                                        if (value < 0)
                                                        {
                                                            negativeWriter.WriteLine(value);
                                                            negativeCount++;
                                                        }

                                                        if (IsTwoDigit(value))
                                                        {
                                                            twoDigitWriter.WriteLine(value);
                                                            twoDigitCount++;
                                                        }

                                                        if (IsFiveDigit(value))
                                                        {
                                                            fiveDigitWriter.WriteLine(value);
                                                            fiveDigitCount++;
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            Console.WriteLine("positive nums: " + positiveCount);
            Console.WriteLine("negative nums: " + negativeCount);
            Console.WriteLine("two-digit nums: " + twoDigitCount);
            Console.WriteLine("five-digit nums: " + fiveDigitCount);
        }

        static bool IsTwoDigit(int value)
        {
            int abs = value;

            if (abs < 0)
            {
                abs = abs * -1;
            }

            if (abs >= 10 && abs <= 99)
            {
                return true;
            }

            return false;
        }

        static bool IsFiveDigit(int value)
        {
            int abs = value;

            if (abs < 0)
            {
                abs = abs * -1;
            }

            if (abs >= 10000 && abs <= 99999)
            {
                return true;
            }

            return false;
        }
    }
}