using System.Reflection;
using System.Runtime.InteropServices.Java;
using System.Security.Cryptography.X509Certificates;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace C50_GSat_Basics04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region question 1
            //Create a one - dimensional array double[] prices with the values 25.5, 40.0, 33.75.Print
            //    the second price(index 1).
            double[] prices = { 25.5, 40.0, 33.75 };
            Console.WriteLine(prices[1]);

            #endregion

            #region Question 2
            //Create a 2x2 multidimensional array int[,] shelfCopies where shelf 0 has 3, 5 copies and
            //    shelf 1 has 1, 4 copies.Print the number of copies on shelf 1, slot 0
            int[,] shelfCopies = new int[2, 2] { { 3, 5 }, { 1, 4 } };
            Console.WriteLine(shelfCopies[1, 0]);


            #endregion

            #region Question3
            //Write a method called PrintWelcomeMessage that takes no parameters and prints
            //    "Welcome to the Library!".Call it from Main.
            static  void PrintWelcomeMessage()
            {
                Console.WriteLine("Welcome to the Library!");

            }
            PrintWelcomeMessage();
            #endregion

            #region Question 4
            //Write a method PrintBookTitle(string title) that prints "Book title: " + title. Call it with
            //    "Clean Code".
             static void PrintBookTitle(string title)
            {
                Console.WriteLine("Book title: " + title);
            }
            PrintBookTitle("Clean Code");
            #endregion

            #region Question 5
            //Write a method AddBonusPages(int pages) that adds 50 to pages. Call it with a variable
            //    int pages = 400; and print pages afterward. What do you expect to see, and why?
            //passing by value 

            static void AddBonusPages(int pages)
            {
                pages += 50;
                Console.WriteLine(  pages);
            };
            int pages = 400;
            AddBonusPages(pages);
            Console.WriteLine(AddBonusPages);



            #endregion

            #region Question6
            //Write a method ApplyDiscount(double[] prices) that subtracts 5 from prices[0].Call it
            //    with double[] prices = { 25.5, 40.0 }; and print prices[0] afterward.What do you expect to
            //    see, and why
            static void ApplyDiscount(double[] prices)
            {
                prices[0] -= 5.0;
            }
            double[] price = { 25.5, 40.0 };
            ApplyDiscount(price);
            Console.WriteLine(price[0]);
            #endregion

            #region Question 7
            //Rewrite the method from question 5 as AddBonusPagesByRef(ref int pages) using ref.
            //    Call it and print pages afterward. How is the result different from question 5 ?
            static void AddBonusPagesByRef(ref int pages)
            {
                pages += 50;
            }
            int pagess = 400;
            AddBonusPagesByRef(ref pagess);
            Console.WriteLine(pagess);





            #endregion

            #region Question 8 
            //Write a method ReplaceArray(ref double[] prices) that replaces prices entirely with a
            //    new array { 10.0, 12.5, 15.0 }.Call it with your prices array and print prices.Length
            //    afterward.

            static void ReplaceArray(ref double[]prices)
            {
                prices = new double[] { 15.0, 12.5, 10.0 };
            }
            ReplaceArray(ref prices);
            Console.WriteLine(prices.Length);
            #endregion 

            #region Question9
            //Write a method bool TryGetPrice(string title, out double price) that returns true and sets
            //    price to 25.5 if title is "Clean Code", otherwise returns false and sets price to 0.Call it
            //    2and print the price if found
            static bool TryGetPrice(string title, out double pricess)
            {
                if (title == "Clean Code")
                {
                    pricess = 25.5;
                    return true;
                }
                else
                {
                    pricess = 0;
                    return false;
                }

            }
            double pricess;

            if (TryGetPrice("Clean Code", out pricess))
            {
                Console.WriteLine(pricess);
            }


            #endregion

            #region Question10
           // Write a method PrintBookInfo(string title, int pages = 300) where pages is optional.Call
           //it once with only a title, and once passing both a title and pages.
           static void PrintBookInfo(string title, int pages = 300)
            {
                Console.WriteLine($"booktittle:{title},pages:{pages}");
            }
            PrintBookInfo("c#");
            PrintBookInfo("oop");

            #endregion

            #region Question11
            //Using the PrintBookInfo method from the question above, call it by naming the
            //    parameters, passing pages before title.
            PrintBookInfo(pages: 400, title: "Java");
            #endregion

            #region Question 12 
            //Write a method PrintAllTitles(params string[] titles) that prints each title on its own line.
            //                Call it with three book titles.
            static void PrintAllTitles(params string[] titles)
            {
                foreach (string title in titles)
                {
                    Console.WriteLine($"Book title: {title}");
                }
            }
            PrintAllTitles("C# ", "python ", "Java ");



            #endregion

        }
    }
}
