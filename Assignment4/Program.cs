using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment4
{
    internal class Program
    {
        #region Question3
        // static void WelcomeMessage()
        //{
        //  Console.WriteLine("Welcome to the library!");
        //}
        #endregion
        #region Question4
        //static void PrintBookTitle(string title)
        //{
        //    Console.WriteLine("Book title: " + title);
        // }
        #endregion
        #region Question5
        //  static void AddBonusPages(int pages)
        //{
        //     pages += 50;
        // }
        #endregion
        #region Question6
        // static void ApplyDiscount(double[] prices)
        //{
        //  prices[0] -= 5;
        //Console.WriteLine(prices[0]);
        //  }
        #endregion
        #region Question7
        //static void AddBonusPagespyref(ref int pages)
        //{
        // pages += 50;
        //  }
        #endregion
        #region question8
        //Write a method ReplaceArray(ref double[] prices) that replaces prices entirely with a
        //new array { 10.0, 12.5, 15.0 }. Call it with your prices array and print prices.Lengt afterward.


        #endregion
        #region question9
        /// <summary>
        // static bool TryGetPrice(string title, out double price)
        //  {
        //  if (title == "clean code")
        //  {
        //   price = 25.5;
        //   return true;
        /// }
        // else
        //{
        // price = 0;
        // return false;

        //} }
        #endregion
        #region Question10
        //static void PrintBookInfo(string title, int pages = 300)
        //{
        //    Console.WriteLine("Title: " + title);
        //    Console.WriteLine("Pages: " + pages);
        //}
        #endregion
        #region Question11
        //static void PrintBookInfo(string title, int pages)
        //{
   
        //    Console.WriteLine("Title: " + title);
        //   Console.WriteLine("Pages: " + pages);
        //}
        #endregion
        #region Question12
        //static void PrintAllTitles(params string[] titles)
        //{
        //                foreach (var title in titles)
        //    {
        //        Console.WriteLine(title);
        //    }
        
        //}
        #endregion
        static void Main(string[] args)
        {

            #region Question1
            //Create a one-dimensional array double[] prices with the values 25.5, 40.0, 33.75. Print
            // the second price(index 1).
            //double[] prices = { 25.5, 40.0, 33.75 };
            // Console.WriteLine(prices[1]);

            #endregion
            #region Question2
            //Create a 2x2 multidimensional array int[,] shelfCopies where shelf 0 has 3, 5 copies and
            // shelf 1 has 1, 4 copies.Print the number of copies on shelf 1, slot 0.
            // int[,] shelfCopies = { { 3, 5 }, { 1, 4 } };
            //Console.WriteLine(shelfCopies[1, 0]);
            #endregion
            #region question3
            //Write a method called PrintWelcomeMessage that takes no parameters and prints
            // "Welcome to the Library!".Call it from Main.
            //WelcomeMessage();
            #endregion
            #region Question4
            //Write a method PrintBookTitle(string title) that prints "Book title: " + title. Call it with
            //
            //"Clean Code".
            //PrintBookTitle("Clean Code");

            #endregion
            #region Question5
            //Write a method AddBonusPages(int pages) that adds 50 to pages. Call it with a variable
            //int pages = 400; and print pages afterward. What do you expect to see, and why?
            // int pages = 400;
            // AddBonusPages(pages);
            //Console.WriteLine(pages);
            //I expect to see 400 because the method AddBonusPages does not modify the original variable pages, it only modifies a copy
            #endregion
            #region Question6
            //Write a method ApplyDiscount(double[] prices) that subtracts 5 from prices[0]. Call it with double[] prices = { 25.5, 40.0 };
            //and print prices[0] afterward.What do you expect tosee, and why?
            // double[] prices = { 25.5, 40.0 };
            //ApplyDiscount(prices);
            //Console.WriteLine(prices[0]);==20.0
            #endregion
            #region Question7
            //Rewrite the method from question 5 as AddBonusPagesByRef(ref int pages) using ref.
            //Call it and print pages afterward. How is the result different from question 5 ?
            //int pages = 400;
            //AddBonusPagespyref(ref pages);
            //Console.WriteLine(pages);//=====450
            //I expect to see 
            #endregion
            #region Question8
            //Write a method ReplaceArray(ref double[] prices) that replaces prices entirely with a
            // new array { 10.0, 12.5, 15.0 }.Call it with your prices array and print prices.Length afterward.

            #endregion

            #region Question9
            //Write a method bool TryGetPrice(string title, out double price) that returns true and sets
            // price to 25.5 if title is "Clean Code", otherwise returns false and sets price to 0.Call itWrite a method bool TryGetPrice(string title, out double price) that returns true and sets
            // price to 25.5 if title is "Clean Code", otherwise returns false and sets price to 0.Call itWrite a method bool TryGetPrice(string title, out double price) that returns true and sets
            // Console.WriteLine(TryGetPrice("clean code", out double price));
            #endregion
            #region Question10
            //Write a method PrintBookInfo(string title, int pages = 300) where pages is optional. Call
            //it once with only a title, and once passing both a title and pages.
            //PrintBookInfo("khaled magdy");
            //PrintBookInfo("clean code", 2005);


            #endregion
            #region Question11
            //Using the PrintBookInfo method from the question above, call it by naming the parameters, passing pages before title.
            // PrintBookInfo(pages: 2005, title: "Clean Code");
            #endregion
            #region Question12 
            //Write a method PrintAllTitles(params string[] titles) that prints each title on its own line .Call it with three book titles.
            //PrintAllTitles("khaled", "magdy", "wahip");
            #endregion
        }

    }
}
