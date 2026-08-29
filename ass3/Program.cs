using System.ComponentModel;
using System.Runtime.Intrinsics.X86;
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
        }
    }
}
