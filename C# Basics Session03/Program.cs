using System.Diagnostics.Metrics;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace C__Basics_Session03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region q1
            //string title = "clean code";
            //string upperTitle = title.ToUpper();
            //Console.WriteLine(title);
            //Console.WriteLine(upperTitle);
            #endregion

            // /*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*

            #region q2
            //string title01 = "clean code" , title02 = "clean code";
            //Console.WriteLine(ReferenceEquals(title01, title02));
            #endregion

            // /*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/

            #region q3
            //StringBuilder sb = new StringBuilder();
            //sb.Append("Book List");
            //Console.WriteLine(sb);
            //sb.Append(" - Updated");
            //Console.WriteLine(sb);
            #endregion


            // /*/*/*/*/*/*/*/*/*/*/*/*/**/*/*/*/*/*/*/

            #region q4 
            //StringBuilder sb = new StringBuilder();
            //sb.Append("Book List");
            //Console.WriteLine(sb);
            //sb.Append(" - Updated");
            //Console.WriteLine(sb);
            //sb.Replace("Book List", "New");
            //Console.WriteLine(sb);
            #endregion

            // /*/*/*/*/*/*/*/*/*/*/*/*/**/*/*/*/*/*/*/

            #region q5
            //string title = "Clean Code";
            //int pages = 464;
            //string result = "Book: " + title + ", Pages: " + pages;
            //Console.WriteLine(result);
            #endregion

            // /*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*

            #region q6
            //string title = "Clean Code";
            //int pages = 464;
            //string result = $"Book: {title}, Pages: {pages}";
            //Console.WriteLine(result);
            #endregion

            // /*/*/*/*/*/*/*/*/*/*/*//*/*/*/

            #region q7
            //string title = "Clean Code";
            //int pages = 464;
            //string result = string.Format("Book: {0}, Pages: {1}", title, pages);
            //Console.WriteLine(result);
            #endregion

            // /*/*/*/*/*/*/*/*/*//*/*/*/*/*/*/*/*/

            #region q8
            //int pages = 464;
            //if (pages > 300)
            // Console.WriteLine("long book.");
            //else 
            //    Console.WriteLine("short book.");
            #endregion

            // /*/*/*/*/*/*/*/*/*//*/*/*/*/*/*/*/*/

            #region q9
            //int pages = 464;
            //bool isAvailable = true;
            //if (pages > 300 && isAvailable)
            //    Console.WriteLine("You can borrow this book");
            //else
            //    Console.WriteLine("You cannot borrow this book");

            #endregion

            // /*/*/*/*/*/*/*/*/*//*/*/*/*/*/*/*/*/

            #region q10

            //string title = "Refactoring";
            //switch (title)
            //{
            //    case "Clean Code":
            //        Console.WriteLine("Great choice!");
            //        break;
            //    case "Refactoring":
            //        Console.WriteLine("Nice pick!");
            //        break;
            //    default:
            //        Console.WriteLine("Never heard of it");
            //        break;
            //}
            #endregion

            // /*/*/*/*/*/*/*/*/*//*/*/*/*/*/*/*/*/

            #region q11

            //int pages = 464;

            //string sizeLabel = pages > 300 ? "Long Book" : "Short Book";

            #endregion

            // /*/*/*/*/*/*/*/*/*//*/*/*/*/*/*/*/*/

            #region q12
            //         string[] books = {
            // "Clean Code",
            // "The Pragmatic Programmer",
            // "Refactoring"
            //};
            //         int counter = 1;
            //         for (int i = 0; i < books.Length; i++)
            //         {
            //             Console.WriteLine($"{counter}. {books[i]}");
            //             counter++;
            //         }

            #endregion

            // /*/*/*/*/*/*/*/*/*//*/*/*/*/*/*/*/*/

            #region q13
            //string[] books = {
            // "Clean Code",
            // "The Pragmatic Programmer",
            // "Refactoring"
            //};
            //int counter = 0;
            //while (counter < books.Length)
            //{
            //    Console.WriteLine($"{counter + 1}. {books[counter]}");
            //    counter++;
            //}
            #endregion

            // /*/*/*/*/*/*/*/*/*//*/*/*/*/*/*/*/*/

            #region q14
            //int Counter = 1;
            //do
            //{
            //    Console.WriteLine("Checking book...");
            //    Counter ++;
            //}
            //while (Counter <= 3);
            #endregion

            // /*/*/*/*/*/*/*/*/*//*/*/*/*/*/*/*/*/

            #region q15
            //string[] books = {
            // "Clean Code",
            // "The Pragmatic Programmer",
            // "Refactoring"
            // };
            //int counter = 1;
            //foreach (string  item in books)
            //{
            //    Console.WriteLine($"{counter}. {item}");
            //    counter++;
            //}

            #endregion

            // /*/*/*/*/*/*/*/*/*//*/*/*/*/*/*/*/*/

            #region q16
            //string[] books = {
            // "Clean Code",
            // "The Pragmatic Programmer",
            // "Refactoring",
            // "Design Patterns",
            // "Code Complete"
            // };
            //int counter = 1;
            //foreach (string item in books)
            //{
            //    Console.WriteLine($"{counter}. {item}");
            //    counter++;
            //    if(item == "Refactoring") break;
            //}
            #endregion

            // /*/*/*/*/*/*/*/*/*//*/*/*/*/*/*/*/*/

            #region q17

            //string[] books = {
            // "Clean Code",
            // "The Pragmatic Programmer",
            // "Refactoring",
            // "Design Patterns",
            // "Code Complete"
            // };
            //int counter = 1;
            //foreach (string item in books)
            //{
            //    if (item == "The Pragmatic Programmer") continue;
            //    Console.WriteLine($"{counter}. {item}");
            //    counter++;
            //}

            #endregion

            // /*/*/*/*/*/*/*/*/*//*/*/*/*/*/*/*/*/

            #region q18
            PrintFirstBook(new string[] {
                "Clean Code",
                 "The Pragmatic Programmer",
                 "Refactoring",
                 "Design Patterns",
                 "Code Complete"
                 });

            void PrintFirstBook(string[] books)
            {
                if (books.Length == 0)
                {
                    return;
                } else
                {
                    Console.WriteLine($"First book: {books[0]}");
                }
            }
            #endregion
        }
       
    }

}
