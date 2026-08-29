using System.ComponentModel;
using System.Reflection;
using System.Runtime.Intrinsics.X86;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ass3
{

    internal class Program
    {

        static void Main(string[] args)
        {
            #region Q1
            // Create a one - dimensional array double[] prices with the values 25.5, 40.0, 33.75.Print the second price(index 1).
            // double[] arr01 = { 25.5,40.0,33.75};
            //Console.WriteLine("The middle element of the array is: " + arr01[1]); 
            #endregion
            #region Q2
            //Create a 2x2 multidimensional array int[,] shelfCopies where shelf 0 has 3, 5 copies and
            // shelf 1 has 1, 4 copies.Print the number of copies on shelf 1, slot 0.

            //int[,] shelfcopies = new int[2, 2];
            //shelfcopies[0, 0] = 3;
            //shelfcopies[0, 1] = 5;
            //shelfcopies[1, 0] = 1;
            //shelfcopies[1, 1] = 4;
            //Console.WriteLine(shelfcopies[1, 0]);
            #endregion
            #region Q3
            //Write a method called PrintWelcomeMessage that takes no parameters and prints
            //"Welcome to the Library!".Call it from Main.

            //static void printwelcomemessage()
            //{
            //    Console.WriteLine("welcome to the library");
            //}
            //printwelcomemessage();
            #endregion
            #region Q4
            //Write a method PrintBookTitle(string title) that prints "Book title: " + title. Call it with
            //"Clean Code".

            //static void printbooktitle(string title)
            //{
            //    Console.WriteLine("Book title:" + title);
            //}
            //printbooktitle("clean code");
            #endregion
            #region Q5
            //Write a method AddBonusPages(int pages) that adds 50 to pages. Call it with a variable
            //int pages = 400; and print pages afterward. What do you expect to see, and why?

            //static void addbounspages(int pages)
            //{
            //    pages += 50;
            //}
            //int pages = 400;
            //addbounspages(pages);
            //Console.WriteLine(pages);
            #endregion
            #region Q6
            // Write a method ApplyDiscount(double[] prices) that subtracts 5 from prices[0].Call it
            //with double[] prices = { 25.5, 40.0 }; and print prices[0] afterward.What do you expect to
            //see, and why?

            //static void applydiscount(double[] prices)
            //{
            //    prices[0] -= 5;
            //}
            //double[] prices = [25.5, 40.0];
            //applydiscount(prices);
            //Console.WriteLine(prices[0]);
            #endregion
            #region Q7
            //Rewrite the method from question 5 as AddBonusPagesByRef(ref int pages) using ref.
            //Call it and print pages afterward. How is the result different from question 5 ?

            //static void addbounspages(ref int pages)
            //{
            //    pages += 50;
            //}
            //int pages = 400;
            //addbounspages(ref pages);
            //Console.WriteLine(pages);
            #endregion
            #region Q8
            //Write a method ReplaceArray(ref double[] prices) that replaces prices entirely with a
            // new array { 10.0, 12.5, 15.0 }.Call it with your prices array and print prices.Length afterward.

            //static void replacearray(ref double[]prices)
            //{
            //    prices =new double[3] { 10.0, 12.5, 15.0 };
            //}
            //double[] prices = [25.5, 40.0];
            //replacearray(ref prices);
            //Console.WriteLine(prices.Length);
            #endregion
            #region Q9
            /*
            Write a method bool TryGetPrice(string title, out double price) that returns true and sets
            price to 25.5 if title is "Clean Code", otherwise returns false and sets price to 0.Call it and
            print the price if found

             //static bool trytogetprices(string title,out double prices)
        //{
        //    if (title == "clean code")
        //    {
        //        prices = 25.5;
        //        return true;
        //    }
        //    else
        //    {
        //        prices = 0;
        //        return false;
        //    }
        //}
             // double prices;
            //bool gettingprices= trytogetprices("clean code", out prices);
            // Console.WriteLine(gettingprices);
            // Console.WriteLine(prices);
            */
            #endregion
            #region Q10
            // Write a method PrintBookInfo(string title, int pages = 300) where pages is optional.Callit once with only a title, and once passing both a title and pages.

            //static void printbookinfo(string title,int pages=400)
            //{
            //    Console.WriteLine($"the title of the book:{title}");
            //    Console.WriteLine($"the number of pages:{pages}");
            //}
            //printbookinfo("clean code");
            //printbookinfo("clean code", 600);

            #endregion
            #region Q11
            // 
            //Using the PrintBookInfo method from the question above, call it by naming the
            //parameters, passing pages before title.

            //static void printbookinfo(int pages, string title)
            //{
            //    Console.WriteLine($"the title of the book:{title}");
            //    Console.WriteLine($"the number of pages:{pages}");
            //}
            //printbookinfo(pages: 600, title: "clean code");
            #endregion
            #region Q12
            // Write a method PrintAllTitles(params string[] titles) that prints each title on its own line.
            //   Call it with three book titles.

            //static void printalltitles(params string[]titles)
            ////{
            ////    foreach(string title in titles)
            ////    {
            ////        Console.WriteLine(title);
            ////    }
            ////}
            //  //printalltitles("clean code", "refactoring", "updated","no title");
            #endregion
        }
    }

    }
