using System;

class Program
{
    static void PrintWelcomeMessage()
    {
        Console.WriteLine("Welcome to the Library!");
    }
    static void PrintBookTitle(string title)
    {
        Console.WriteLine("Book title: " + title);
    }

    static void AddBonusPages(int pages)
    {
        pages += 50;
    }
    static void ApplyDiscount(double[] prices)
    {
        prices[0] -= 5;
    }
    static void AddBonusPagesByRef(ref int pages)
    {  
        pages += 50;
    }
    static void ReplaceArray(ref double[] prices)

    {
        prices = new double[] { 10.0, 12.5, 15.0 };
    }
    static void PrintBookInfo(string title, int pages = 300)
    {
        Console.WriteLine("Title: " + title + ",Pages: " + pages);
    }
   
        static void Main(string[] args)
        {
        {
            //Q1
            {
                double[] prices = { 25.5, 40.0, 33.75 };
                Console.WriteLine(prices[1]);
            }
            //Q2
            int[,] shelfCopies = { { 3, 5 }, { 1, 4 } };
            Console.WriteLine(shelfCopies[1, 0]);
            //Q3
            PrintWelcomeMessage();
            //Q4
            PrintBookTitle("Clean Code");
            //Q5 
            // int is passed by value
            int pages = 400;
            AddBonusPages(pages);
            Console.WriteLine(pages);
            {  //Q6
                // 20.5 because the array ref is passed the original changes
            double[] prices = { 25.5, 40.0 };
            ApplyDiscount(prices);
            Console.WriteLine(prices[0]);
            //Q7 
            //450 ref changes the original variable
            pages = 400;
            AddBonusPagesByRef(ref pages);
            Console.WriteLine(pages);
            //Q8 
            ReplaceArray(ref prices);
            Console.WriteLine(prices.Length);
        }
            //Q9
            PrintBookInfo("Clean Code");
            PrintBookInfo("Refactoring", 450);
            //Q10
            PrintBookInfo(pages: 500, title: "C# Basics");
            }

    }
















}
