using System;

namespace lesson2

{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Shelf<Book>> bookShelves = new List<Shelf<Book>> {
            new Shelf<Book>
            {  NumberShelf = 1,
               NumberRow = 1,
               Weight = 4 ,
               Items=new List<Book> {
             new Book { Name="Book" , Id=1111 , Price=100 , BookName="Magic"  , Type="Old" },
            new Book { Name="Book" , Id=2222 , Price=120 , BookName="Hello"  , Type="Kids" }
            }},

            new Shelf<Book>
            {
                NumberShelf = 2,
                NumberRow = 1,
                Weight = 3,
                Items = new List<Book> {
             new Book { Name="Book" , Id=3333 , Price=150 , BookName="House"  , Type="Kids" },
            new Book { Name="Book" , Id=4444 , Price=200 , BookName="Park"  , Type="Teenagers" },
            new Book { Name="Book" , Id=6666 , Price=110 , BookName="Fun"  , Type="Old" }
            }},

            new Shelf<Book>
            {
                NumberShelf = 3,
                NumberRow = 2,
                Weight = 2,
                Items = new List<Book> {
             new Book { Name="Book" , Id=5555 , Price=90 , BookName="Amazing"  , Type="Kids" },
            }}
            };

            var fullShelves =
                from b in bookShelves
                where b.Items.Count==b.Weight
                select b;


            var kidsBooks =
                from shelf in bookShelves
                where shelf.Items.Any(book=> book.Type=="Kids")
                select shelf;



            var expensiveBooks =
                from shelf in bookShelves
                where shelf.Items.Any(book=>book.Price>130)
                select shelf;



            var multipleBooks =
               from s in bookShelves
               where s.Items.Count > 1
               select s;


            var letterBooks =
               from s in bookShelves
               where s.Items.Any(b => b.BookName.StartsWith(""))
               select s;
       

            Console.WriteLine("full shelves:");
            foreach (var shelf in fullShelves)
                Console.WriteLine($"Shelf #{shelf.NumberShelf}, Row {shelf.NumberRow}");


            Console.WriteLine("\nkids books:");
            foreach (var shelf in kidsBooks)
                Console.WriteLine($"Shelf #{shelf.NumberShelf}, Row {shelf.NumberRow}");



            Console.WriteLine("\nexpensive books:");
            foreach (var shelf in expensiveBooks)
                Console.WriteLine($"Shelf #{shelf.NumberShelf}, Row {shelf.NumberRow}");


            Console.WriteLine("\nmultiple books:");
            foreach (var shelf in multipleBooks)
                Console.WriteLine($"Shelf #{shelf.NumberShelf}, Row {shelf.NumberRow}");


            Console.WriteLine("\nbegins with letter 'H':");
            foreach (var shelf in letterBooks)
                Console.WriteLine($"Shelf #{shelf.NumberShelf}, Row {shelf.NumberRow}");
           

        }
    }

    }  