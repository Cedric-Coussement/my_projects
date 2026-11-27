using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibJe_Coussement_Cedric_Final
{
    internal class Book:ILendable
    {
        
      
        public int Id { get; private set; }
        /*1*/public string Title
        {
            get
            {
                return title;
            }
            set
            {
                if (value == null || value == "")
                {
                    throw new EmptyValueException("Titel mag niet leeg zijn.");

                }
                else
                {
                    title = value;
                }
            }
        }
         /*2*/public string Author
        {
            get
            {
                return author;
            }
            set
            {
                if (value == null ||  value == "" )
                {
                    throw new EmptyValueException("Auteur mag niet leeg zijn.");

                }
                else
                {
                    author = value;
                }
            }
        }
        /*3*/public string Isbn
        {
            get { return isbn; }
            set
            {
                if (value == null)
                {
                    throw new InvalidIsbnException("ISBN mag niet null zijn.");
                }

                if (value == "")
                {
                    throw new InvalidIsbnException("ISBN mag niet leeg zijn.");
                }

                if (value.Length != 13)
                {
                    throw new InvalidIsbnException("ISBN moet exact 13 karakters hebben.");
                }

                isbn = value;
            }
        }
        /*4*/ public Language Languages
        {
            get
            {
                return languages;
            }
            set
            {
                languages = value;
            }
        }
        /*5*/public uint PageCount
        {
            get
            {
                return pageCount;
            }
            set
            {
                pageCount = value;
            }
        }
        /*6*/public Genre Genre
        {
            get
            {
                return genre;
            }
            set
            {
                genre = value;
                this.BorrowDays = 0;
            }
        }
        /*7*/public string Publisher
        {
            get
            {
                return publisher;
            }
            set
            {
                if (value == null || value == "")
                {
                    throw new EmptyValueException("Uitgever mag niet leeg zijn.");

                }
                else
                {
                    publisher = value;
                }
            }
        }
        /*8*/ public DateTime DateOfRelease
        {
            get
            {
                return dateOfRelease;
            }
            set
            {
                dateOfRelease = value;
            }
        }

        public bool IsAvailable { get; set; }
        public DateTime BorrowingDate { get; set; }
      
        public int BorrowDays {
            get
            {
                return borrowDays;



            }
            set
            {
                if (genre == Genre.Schoolboek)
                {
                    borrowDays = 10;
                }
                else
                {
                    borrowDays = 20;
                }
            }

         
          
        }

        private static int nextId = 1;
        private string title;
        private string author;
        private string isbn;
        private Language languages;
        private uint pageCount;
        private Genre genre;
        private string publisher;
        private DateTime dateOfRelease;
        private int borrowDays;
        public Book(string titel, string author, string isbn, Language languages, uint pageCount, Genre genre, string publisher, DateTime dateOfRelease, Library library)
        {
            this.Id = nextId++;
            this.Title = titel;
            this.Author = author;
            this.Isbn = isbn;
            this.Languages = languages;
            this.PageCount= pageCount;
            this.Genre = genre;
            this.Publisher = publisher;
            this.DateOfRelease = dateOfRelease;
            this.IsAvailable = true;
           
           // library.AddBook(this);
        }
        public Book(string titel, string author, string isbn, Language language, uint pageCount, Genre genre, string publisher, Library library) : this
(
titel,
author,
isbn,
language,
pageCount,
genre,
publisher,
DateTime.Now,
library

)
        { }
        public Book(string titel, string author, string isbn,  Language language,uint pageCount, Genre genre, Library library) : this
(
titel,
author,
isbn,
language,
pageCount,
Genre.Default,
"Uitgever is nog niet ingevuld.",
DateTime.Now,
library

)
        { }

        public Book(string titel, string author, string isbn,Language language, uint pageCount, Library library) : this
  (
  titel,
  author,
  isbn,
language,
pageCount,
  Genre.Default,
  "Uitgever is nog niet ingevuld.",
  DateTime.Now,
  library

  )
        { }
        public Book(string titel, string author,string isbn, Language language, Library library) : this
    (
    titel,
    author,
    isbn,
language,
0,
    Genre.Default,
    "Uitgever is nog niet ingevuld.",
    DateTime.Now,
    library

    )
        { }
        public Book(string titel, string author, string isbn, Library library) : this
  (
  titel,
  author,
  isbn,
  Language.nederlands,
  0,
  Genre.Default,
  "Uitgever is nog niet ingevuld.",
  DateTime.Now,
  library

  )
        { }
        public Book(string titel, string author, Library library) : this
        (
        titel,
        author,
        "0000000000000",
        Language.nederlands,
        0,
        Genre.Default,
        "Uitgever is nog niet ingevuld.",
        DateTime.Now,
        library

        )
        { }
        public Book(string titel,Library library) : this
            (
              titel,
            "Auteur is nog niet ingevuld.",
            "0000000000000",
            Language.nederlands,
            0,
            Genre.Default,
            "Uitgever is nog niet ingevuld.",
            DateTime.Now,
            library

            )
        { }
    
        public void ShowOverview()
        {
            Console.WriteLine($"" +
                $"Id:\t\t{Id}" +
                $"\nTitel\t\t{Title}" +
                $"\nAuteur:\t\t{Author}" +
                $"\nIsbnnummer:\t{Isbn}" +
                $"\nTaal:\t\t{Languages}" +
                $"\nUitgever:\t{Publisher}");
            if (Genre==Genre.Default)
            {
                Console.WriteLine("Genre:\t\tHeeft nog geen genre gekregen.");
            }
            else
            {
                Console.WriteLine($"Genre:\t\t{Genre}");
            }
            if (PageCount==0)
            {
                Console.WriteLine("Aantal paginas:\tis nog niet ingevuld"); ;
            }
            else
            {
                Console.WriteLine($"Aantal paginas:\t{PageCount}");
            }
            if (DateOfRelease.ToString("d") == DateTime.Now.ToString("d"))
            {
                Console.WriteLine("Jaar van uitkomst is nog niet ingevuld");
            }
            else
            {
                Console.WriteLine($"Uitgekomen op:\t{DateOfRelease.ToString("d")}");
            }



            if (IsAvailable)
            {

                Console.WriteLine($"\nBeschikbaar:\t{Title} is  beschikbaar");
            }
            else
            {
                Console.WriteLine($"\nBeschikbaar:\t{Title} is momenteel uitgeleend.");
                Console.WriteLine($"beschikbaar over:{BorrowDays} dagen.");
                Console.WriteLine($"Uitgeleent tot:\t{BorrowingDate.AddDays(BorrowDays).ToString("d")}");
            }
            Console.WriteLine();
           
        }

        public void Borrow()
        {
            if (IsAvailable)
            {
                BorrowingDate = DateTime.Now;
                IsAvailable = false;

                DateTime deadline = BorrowingDate.AddDays(BorrowDays);

                Console.WriteLine($"Boek '{Title}' werd uitgeleend op {BorrowingDate.ToString("d")}.");
                Console.WriteLine($"Het moet terug binnen zijn op: {deadline.ToString("d")}");
            }
            else
            {
                Console.WriteLine("Dit boek is momenteel niet beschikbaar.");
            }
            Console.WriteLine();
        }

        public void Return()
        {
            if (!IsAvailable)
            {
                DateTime deadline = BorrowingDate.AddDays(BorrowDays);

                if (DateTime.Now > deadline)
                {
                    Console.WriteLine($"Boek '{Title}' is te laat binnengebracht!");
                }
                else
                {
                    Console.WriteLine($"Boek '{Title}' is op tijd teruggebracht.");
                }

                IsAvailable = true;
            }
            else
            {
                Console.WriteLine("Dit boek is niet uitgeleend.");
            }
            Console.WriteLine();

        }

    }
}
