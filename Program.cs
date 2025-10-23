using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp11
{
    internal class Program
    {
        static void Main()
        {
            Book book1 = new Book("Война и мир", 1200);
            Book book2 = new Book("1984");
            Book book3 = new Book();

            book1.Read();
            book2.Read();
            book3.Read();

            book3.Pages = 0;

            Console.ReadLine();
        }
    }
}

