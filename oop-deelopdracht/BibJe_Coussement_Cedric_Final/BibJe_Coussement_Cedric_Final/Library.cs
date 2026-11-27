using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace BibJe_Coussement_Cedric_Final
{
    internal class Library
    {
        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                if (value != null && value != "")
                {
                    name = value;
                }
            }
        }
        private string name;
        private List<Book> LibraryBooks = new List<Book>();
        public Dictionary<DateTime, ReadingRoomItem> AllReadingRoom { get; } = new Dictionary<DateTime, ReadingRoomItem>();

        public Library(string name)
        {
            this.Name = name;
        }
        public void AddNewsPaper()
        {
            Console.WriteLine("Wat is de naam van de krant?");
            string title = Console.ReadLine();
            Console.WriteLine("Wat is de datum van de krant?(bijv 10/08/1992)");
            DateTime date = Convert.ToDateTime(Console.ReadLine());
            Console.WriteLine("Wat is de naam van de uitgeverij?");
            string publisher = Console.ReadLine();
            NewsPaper paper = new NewsPaper(title, publisher, date);
            AllReadingRoom.Add(DateTime.Now,paper);
            Console.WriteLine($"Krant {title} is toegevoegd aan de leeszaal!\n");
        }
        public void AddMagazine()
        {
            Console.WriteLine("Wat is de naam van het maandblad?");
            string title = Console.ReadLine();
            Console.WriteLine("Wat is de maand van het maandblad?");
            byte month = Convert.ToByte(Console.ReadLine());
            Console.WriteLine("Wat is het jaar van het maandblad?");
            uint year = Convert.ToUInt32(Console.ReadLine());
            Console.WriteLine("Wat is de uitgever van het maandblad?");
            string publisher = Console.ReadLine();
            Magazine newMagazine = new Magazine(title, publisher, month, year);
            AllReadingRoom.Add(DateTime.Now, newMagazine);
        }
        public void UploadingNewsPaper()
        {
            if (File.Exists("Newspaper.csv"))
            {
                // Console.WriteLine("NewsPaper path gevonden");
                string[] lines = File.ReadAllLines("Newspaper.csv");
                NewsPaper[] newNewspaper = new NewsPaper[lines.Length];
                for (int i = 0; i < lines.Length; i++)
                {
                    string[] column = lines[i].Split(",");
                    newNewspaper[i] = new NewsPaper(column[0], column[1], DateTime.Parse(column[2]));
                    AllReadingRoom.Add(DateTime.Now, newNewspaper[i]);

                }
            }
        }
        public void UploadingMagazines()
        {
            try
            {
                if (File.Exists("Magazines.csv"))
                {
                    string[] lines = File.ReadAllLines("Magazines.csv");
                    Magazine[] newMagazine = new Magazine[lines.Length];

                    for (int i = 0; i < lines.Length; i++)
                    {
                        string[] column = lines[i].Split(",");
                        newMagazine[i] = new Magazine(column[0], column[1], Convert.ToByte(column[2]), Convert.ToUInt32(column[3]));
                        AllReadingRoom.Add(DateTime.Now, newMagazine[i]);
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

        }
        public void ReadingCsvFileIn()
        {
            try
            {
                Console.WriteLine("Geef het path van het csv bestand in.");
                string csvPath = Console.ReadLine().Replace("\"", "");
                if (File.Exists(csvPath))
                {

                    string[] lines = File.ReadAllLines(csvPath);
                    Book[] newBook = new Book[lines.Length];
                    for (int i = 0; i < lines.Length; i++)
                    {
                        string[] column = lines[i].Split(",");
                        newBook[i] = new Book(column[0], column[1], this);
                        this.AddBook(newBook[i]);

                        if (i < 5)
                        {
                            if (i < 1)
                            {
                                Console.WriteLine($"De volgende boeken zijn toegevoegd aan {Name}:");
                            }
                            System.Threading.Thread.Sleep(1000);


                        }
                        newBook[i].ShowOverview();
                    }
                }
                else
                {
                    Console.WriteLine("Csv file is niet gevonden");
                }
            }
            catch (Exception e)
            {

                Console.WriteLine(e.Message); ;
            }
            Console.WriteLine();
        }
        public void AddingMagazineOrNewsPaper()
        {
            Console.WriteLine("" +
                "Wat wil je toevoegen aan de leeszaal?" +
                "\n1.Een maandblad" +
                "\n2Een krant");
            int userchoice = 0;
            try
            {
                 userchoice = Convert.ToInt32(Console.ReadLine());
            }
            catch (Exception e)
            {

                Console.WriteLine(e.Message) ;
            }
            switch (userchoice)
            {
                case 1:
                    AddMagazine();
                    break;
                case 2:
                    AddNewsPaper();
                    break;
                default:
                    Console.WriteLine("Onbekende keuze");
                    break;
            }
           
        }
        public void ShowAllMagazines()
        {
            Console.WriteLine("Alle maandbladen in de leeszaal:");
            foreach(var item in AllReadingRoom)
            {

                if (item.Value.Categorie == "Maandblad")
                {
                    Magazine magazine = (Magazine)item.Value;
                    Console.WriteLine($"{magazine.Title} van {magazine.Month}/{magazine.Year} van uitgeverij {magazine.Publisher}");


                }
            }
            Console.WriteLine();
        }
        public void ShowAllNewsPapers()
        {
            Console.WriteLine($"Alle kranten in de leeszaal:");
            foreach (var item in AllReadingRoom)
            {
                if (item.Value.Categorie == "Krant") { 
                    NewsPaper paper = (NewsPaper)item.Value;
                Console.WriteLine($"{paper.Title} van {paper.Date.ToString("d")} van uitgeverij {paper.Publisher}");
            }
            }
            Console.WriteLine();
        }
        public void AcquisitionsReadingRoomToday()
        {
            Console.WriteLine($"Aanwinsten in de leeszaal van {DateTime.Now.ToString("d")}");
            foreach (var items in AllReadingRoom)
            {
                ReadingRoomItem item = items.Value;
                Console.WriteLine($"{item.Title} met id {item.Identification}");
            }
            Console.WriteLine();

        }
        public void AddBook(Book book)
        {
            LibraryBooks.Add(book);
        }

        public void AddingBookStepByStep()
        {
            string bookTitle = "";
            string bookAuthor = "";
            string isbnNumber = "";
           Language bookLanguage  = Language.nederlands;
           Genre bookGenre = Genre.Schoolboek;
            uint pageCount = 0;
            string bookPublisher = "";
            DateTime bookRelease = new DateTime();
            bool keepGoing = true;
            string input = "";
            bool extraCheck = true;
            Console.WriteLine("!!!OPGELET!!!\n" +
                "Je kunt op elk moment 'stop' typen om te annuleren en toch een (onvolledig) boek toe te voegen.\n" +
                "\nDe volgorde bij het toevoegen van het boek is als volgt!" +
                "\nTitel" +
                "\nAuteur" +
                "\nISBN-nummer" +
                "\nTaal" +
                "\nAantal paginas" +
                "\nGenre" +
                "\nUitgeverij" +
                "\nDatum dat de boek is uitgekomen." +
                "\n");
            if (keepGoing)
            {
                do
                {

                    Console.WriteLine("Geef de naam van het boek");
                    bookTitle = Console.ReadLine();
                    if (bookTitle is null || bookTitle == "")
                    {
                        Console.WriteLine("Fout gevonden.Boektitel mag niet leeg zijn."); ;
                    }
                } while (bookTitle is null || bookTitle=="");

                Console.WriteLine("" +
                     "Om verder te gaan druk op een toets" +
                     "\nOm te stoppen type stop.");

                input = Console.ReadLine();
                if (input == "stop")
                {
                   
                    Book newBook = new Book(bookTitle, this);
                    this.AddBook(newBook);
                    Console.WriteLine($"\n{bookTitle} is toegevoegd aan het bibliotheek");
                    newBook.ShowOverview();
                    keepGoing = false;
                }
            }
            if (keepGoing)
            {
                do
                {

                    Console.WriteLine("Geef de naam van de auteur van het boek");
                    bookAuthor = Console.ReadLine();
                    if (bookAuthor is null || bookAuthor == "")
                    {
                        Console.WriteLine("Fout gevonden.Auteur mag niet leeg zijn."); ;
                    }
                } while (bookAuthor is null || bookAuthor == "");

                Console.WriteLine("" +
                    "Om verder te gaan druk op een toets" +
                    "\nOm te stoppen type stop.");
                input = Console.ReadLine();
                if (input == "stop")
                {
                    Book newBook = new Book(bookTitle, bookAuthor, this);
                    this.AddBook(newBook);
                    Console.WriteLine($"\n{bookTitle} is toegevoegd aan het bibliotheek");
                    newBook.ShowOverview();
                    keepGoing = false;
                }
            }
            if (keepGoing)
            {
                do
                {
                    extraCheck = true;
                    
                        Console.WriteLine("Geef het ISBN-nummer van het boek (13 cijfers):");
                    isbnNumber = Console.ReadLine();
                    if(isbnNumber.Length != 13)
                    {
                            Console.WriteLine("ISBN-nummer moet een lengte hebben van 13 nummers!");
                    }

                    
                        foreach (Book item in LibraryBooks)
                        {
                            if (item.Isbn == isbnNumber)
                            {
                                Console.WriteLine ("ISBN-nummer bestaat al");
                            break;
                            }
                        extraCheck = false;
                    }
                       
                    
                  

                } while (isbnNumber.Length !=13 || extraCheck);

                Console.WriteLine("" +
                    "Om verder te gaan druk op een toets" +
                     "\nOm te stoppen type stop.");
                input = Console.ReadLine();
                if (input == "stop")
                {
                    Book newBook = new Book(bookTitle, bookAuthor, isbnNumber, this);
                    this.AddBook(newBook);
                    Console.WriteLine($"\n{bookTitle} is toegevoegd aan het bibliotheek");
                    newBook.ShowOverview();
                    keepGoing = false;
                }
            }

            if (keepGoing)
            {
               
                int languageChoice = 0;
                do
                {
                    try
                    {
                        extraCheck = true;
                        Console.WriteLine("Kies uit de volgende talen:" +
                                    "\n1.Voor nederlands." +
                                    "\n2.Voor engels." +
                                    "\n3.voor duits" +
                                    "\n4.voor frans.");
                            languageChoice = Convert.ToInt32(Console.ReadLine());
                            if (languageChoice >= 1 && languageChoice <= 4)
                            {
                                switch (languageChoice)
                                {
                                    case 1:
                                        bookLanguage = Language.nederlands;
                                        break;
                                    case 2:
                                        bookLanguage = Language.engels;
                                        break;
                                    case 3:
                                        bookLanguage = Language.duits;
                                        break;
                                    case 4:
                                        bookLanguage = Language.frans;
                                        break;
                                
                                }
                            extraCheck = false;
                        }
                        else
                        {
                            Console.WriteLine("Ongeldige invoer!\nMaak een keuze tussen 1 tot 4.");
                        }

                        }

                    catch
                    {
                        Console.WriteLine("Ongeldige invoer!\nMaak een keuze tussen 1 tot 4.");

                    } 
             
                   

                } while (extraCheck);
                Console.WriteLine("" +
                                  "Om verder te gaan druk op een toets" +
                                   "\nOm te stoppen type stop."); 

                input = Console.ReadLine();
                if (input == "stop")
                {
                    Book newBook = new Book(bookTitle, bookAuthor, isbnNumber, bookLanguage, this);
                    this.AddBook(newBook);
                    Console.WriteLine($"\n{bookTitle} is toegevoegd aan het bibliotheek");
                    newBook.ShowOverview();
                    keepGoing = false;
                }
            }
            if (keepGoing)
            {
                
                do
                {
                    try
                    {
                        extraCheck = true;
                        Console.WriteLine("Geef de aantal paginas  van het boek");
                        pageCount = Convert.ToUInt32(Console.ReadLine());
                        extraCheck = false;
                    }
                    catch
                    {
                        Console.WriteLine("Ongeldige keuze!\nProbeer nog is.");
                        pageCount = 0;
                    } 
                } while (extraCheck);

                Console.WriteLine("" +
                                  "Om verder te gaan druk op een toets" +
                                   "\nOm te stoppen type stop."); input = Console.ReadLine();
                if (input == "stop")
                {
                    Book newBook = new Book(bookTitle, bookAuthor, isbnNumber,bookLanguage,pageCount, this);
                    this.AddBook(newBook);
                    Console.WriteLine($"\n{bookTitle} is toegevoegd aan het bibliotheek");
                    newBook.ShowOverview();

                    keepGoing = false;
                }
            }

            if (keepGoing)
            {
                
                    extraCheck = true; 
                    int genreChoice = 0;
                do
                {
                    try
                    {
                        Console.WriteLine("" +
                                  "Kies uit de volgende genres:" +
                                  "\n1.Voor Leerboek." +
                                  "\n2.Voor schoolboek." +
                                  "\n3.voor Avonturenfictie");
                        genreChoice = Convert.ToInt32(Console.ReadLine());
                        if (genreChoice >= 1 && genreChoice <= 3)
                        {

                        
                        switch (genreChoice)
                        {
                            case 1:
                                bookGenre = Genre.Leerboek;
                                break;
                            case 2:
                                bookGenre = Genre.Schoolboek;
                                break;
                            case 3:
                                bookGenre = Genre.Avonturenfictie;
                                break;
                         
                        }
                            extraCheck = false;
                        }
                        else
                        {
                            Console.WriteLine("Ongeldige keuze:Maak een keuze tussen 1 tot3");
                        }


                    }

                    catch (FormatException)
                    {

                        Console.WriteLine("Fout opgetreden:Invoer was leeg.");
                    }
                    catch
                    {
                        Console.WriteLine("Fout opgetreden:Maak een keuze tussen 1 tot 3");

                    }
                } while (extraCheck);

               
                Console.WriteLine("" +
                                  "Om verder te gaan druk op een toets" +
                                   "\nOm te stoppen type stop.");
                input = Console.ReadLine();
                if (input == "stop")
                {
                    Book newBook = new Book(bookTitle, bookAuthor, isbnNumber, bookLanguage, pageCount, bookGenre, this);
                    this.AddBook(newBook);
                    Console.WriteLine($"\n{bookTitle} is toegevoegd aan het bibliotheek");
                    newBook.ShowOverview();
                    keepGoing = false;
                }
            }
            if (keepGoing)
            {
                do
                {

                    Console.WriteLine("Geef de uitgever van het boek");
                    bookPublisher = Console.ReadLine();
                    if (bookPublisher is null || bookPublisher == "")
                    {
                        Console.WriteLine("Fout gevonden.Uitgever mag niet leeg zijn."); ;
                    }
                } while (bookPublisher is null || bookPublisher == "");

                Console.WriteLine("" +
                    "Om verder te gaan druk op een toets" +
                    "\nOm te stoppen type stop.");
                input = Console.ReadLine();
                if (input == "stop")
                {
                    Book newBook = new Book(bookTitle, bookAuthor, isbnNumber, bookLanguage, pageCount, bookGenre,bookPublisher, this);
                    this.AddBook(newBook);
                    Console.WriteLine($"\n{bookTitle} is toegevoegd aan het bibliotheek");
                    newBook.ShowOverview();
                    keepGoing = false;
                }
            }
            if (keepGoing)
            {
                extraCheck = true;
                do
                {
                    try
                    {
                        Console.WriteLine("Geef de datum van uitkomst van het book ");
                        bookRelease = Convert.ToDateTime(Console.ReadLine());
                        extraCheck = false;
                    }
                    catch (FormatException)
                    {

                        Console.WriteLine("Fout opgetreden:Voer datum in als 10/08/1992");
                    } 
                } while (extraCheck);
          
                if (true)
                {
                    Book newBook = new Book(bookTitle, bookAuthor, isbnNumber, bookLanguage, pageCount, bookGenre, bookPublisher, bookRelease, this);
                    this.AddBook(newBook);
                    Console.WriteLine($"\n{bookTitle} is toegevoegd aan het bibliotheek");
                    newBook.ShowOverview(); 
                    keepGoing = false;
                }
            }
        }
      public void ShowAllBooks()
        {
            foreach (Book allBooks in LibraryBooks)
            {
                allBooks.ShowOverview();
               
            }
            Console.WriteLine();
        }
        public Book FindingBook()
        {
            Console.WriteLine($"Geef de titel van het boek");
            string titel = Console.ReadLine();
            foreach (Book bookToFind in LibraryBooks)
            {
                if (titel == bookToFind.Title)
                {
                    return bookToFind;
                }
              
            }
            Console.WriteLine();
            return null;
        }
        public void AddingInformation()
        {
            Book bookToFind = FindingBook();
            if(bookToFind is not null) { 
            Console.WriteLine($"" +
                $"Welke gegeven wil je aanpassen van het {bookToFind.Title}:" +
                $"\n1.voor titel." +
                $"\n2.voor auteur." +
                $"\n3.voor isbnnummer." +
                $"\n4.voor taal" +
                $"\n5.Aantal paginas aanpassen" +
                $"\n6.Boek genre." +
                $"\n7.Uitgever" +
                $"\n8.Datum dat het boek is uitgekomen." +
                $"\n");
                int input = 0;
                bool check = true;
                do
                {
                    try
                    {
                        input = Convert.ToInt32(Console.ReadLine());
                        check = false;
                    }
                    catch (FormatException)
                    {

                        Console.WriteLine("Ongeldige invoer");
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e.Message);
                    } 
                } while (check);
                switch (input)
                {

                    case 1:
                        string newNameBook = "";
                        Console.WriteLine("Geef de nieuwe naam van het boek:");
                        try
                        {
                             newNameBook = Console.ReadLine();

    }
                        catch (EmptyValueException e)
                        {

                            Console.WriteLine(e.Message);
                        }
                        
                        bookToFind.Title = newNameBook;
                        break;
                    case 2:
                        Console.WriteLine("Geef de naam van de auteur:");
                        string newAuthorBook = "";
                        try
                        {
                             newAuthorBook = Console.ReadLine();
                        }
                        catch (EmptyValueException e)
                        {

                            Console.WriteLine(e.Message); ;
                        }
                        bookToFind.Author = newAuthorBook;
                        break;
                    case 3:
                        string newIsbnNumberBook = "";
                        Console.WriteLine("Geef de ISBN-nummer van het boek:");
                        try
                        {
                             newIsbnNumberBook = Console.ReadLine();
                        }
                        catch (InvalidIsbnException e)
                        {

                            Console.WriteLine(e.Message) ;
                        }
                        bookToFind.Isbn = newIsbnNumberBook;
                        break;
                    case 4:
                        Console.WriteLine($"Kies de nieuwe taal van het boek." +
                            $"\n1.Voor nederlands." +
                            $"\n2.Voor engels." +
                            $"\n3.Voor duits." +
                            $"\n4.Voor frans.");
                        int languageChoice = 0;
                        try
                        {
                             languageChoice = Convert.ToInt32(Console.ReadLine());
                        }
                        catch (FormatException e)
                        {

                            Console.WriteLine(e.Message); ;
                        }
                        catch (Exception e) {

                            Console.WriteLine(e.Message);
                        }
                        switch (languageChoice)
                        {
                            case 1:
                                bookToFind.Languages = Language.nederlands;
                                break;
                            case 2:
                                bookToFind.Languages = Language.engels;

                                break;
                            case 3:
                                bookToFind.Languages = Language.duits;

                                break;
                            case 4:
                                bookToFind.Languages = Language.frans;

                                break;
                            default:
                                Console.WriteLine("Onbekende keuze");
                                break;
                        }
                        break;
                    case 5:
                        Console.WriteLine("Geef de aantal paginas van het boek:");
                        uint newPageNumber = 0;
                        try
                        {
                             newPageNumber = Convert.ToUInt32(Console.ReadLine());
                        }
                        catch (FormatException e)
                        {

                            Console.WriteLine(e.Message); ;
                        }
                        catch (Exception e)
                    {
                            Console.WriteLine(e.Message);
                    }
                        bookToFind.PageCount = newPageNumber;
                        break;
                    case 6:
                        Console.WriteLine($"Kies de nieuwe genre van het boek.");
                        int genreChoice = 0;
                        try
                        {
                            genreChoice = Convert.ToInt32(Console.ReadLine());
                        }
                        catch (FormatException e)
                        {

                            Console.WriteLine(e.Message);
                        }
                        switch (genreChoice)
                        {
                            case 1:
                                bookToFind.Genre = Genre.Leerboek;
                                ;
                                break;
                            case 2:
                                bookToFind.Genre = Genre.Schoolboek;

                                break;
                            case 3:
                                bookToFind.Genre = Genre.Avonturenfictie;

                                break;
                            default:
                                Console.WriteLine("Onbekende keuze");
                                break;
                        }
                        break;
                    case 7:
                        Console.WriteLine("Geef de nieuwe naam van de uitgever:");
                        string newPublisherBook = "";
                        try
                        {
                             newPublisherBook = Console.ReadLine();
                        }
                        catch (EmptyValueException e)
                        {

                            Console.WriteLine(e.Message); 
                        }
                        bookToFind.Publisher = newPublisherBook;
                        break;

                    case 8:
                        Console.WriteLine($"Geef de nieuwe datum dat het boek is uitgekomen.");
                        try
                        {
                            bookToFind.DateOfRelease = Convert.ToDateTime(Console.ReadLine());
                        }
                        catch (FormatException e)
                        {

                            Console.WriteLine(e.Message) ;
                        }
                        break;
                    default:
                        Console.WriteLine("Onbekende keuze.");
                        break;
                }
            bookToFind.ShowOverview();
            }
            else
            {
                Console.WriteLine("Boek is niet gevonden." +
                    "\n");
            }
        }

        public Book FindingId()
        {
            Console.WriteLine("Geef de id nummer van het boek op:");
            int bookId = Convert.ToInt32(Console.ReadLine());
            foreach (Book item in LibraryBooks)
            {
                if (item.Id == bookId)
                {
                    return item;
                    
                }
            }
            return null;
        }
        public void FindingBookInformation()
        {
            Console.WriteLine("" +
                "Kies uit de volgende opties:" +
                "\n1.Om een boek te zoeken op id." +
                "\n2.Om een boek te zoek op titel." +
                "\n3.Om alle boeken toe zoeken die geschreven werden door een specifiek auteur." +
                "\n4.Om een boek te vinden op isbnnummer of alle boeken te vinden met de default isbnnummer." +
                "\n5.Om alle boeken te vinden met hetzelfde taal." +
                "\n6.Om een boek te vinden dat een bepaalde aantal paginas heeft." +
                "\n7.Om alle boeken te vinden van een bepaalde genre." +
                "\n8.Om een boek te vinden dat op een bepaald datum is uitgekomen.");
            int input = Convert.ToInt32(Console.ReadLine());
            switch (input)
            {
                case 1:
                    Console.WriteLine("Geef de id nummer van het boek op:");
                    int bookId = Convert.ToInt32(Console.ReadLine());
                    foreach (Book item in LibraryBooks)
                    {
                        if (item.Id == bookId)
                        {
                            item.ShowOverview();
                            break;

                        }
                        else
                        {
                            Console.WriteLine("Boek is niet gevonden.");
                        }
                    }
                        break;
                case 2:
                    Console.WriteLine("Geef de titel nummer van het boek op:");
                    string bookTitel = Console.ReadLine();
                    foreach (Book item in LibraryBooks)
                    {
                        if (item.Title == bookTitel)
                        {
                            item.ShowOverview();
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Boek is niet gevonden.");
                        }
                    }
                    break;
                case 3:
                    List<Book> allBooksAuthor = new List<Book>();
                    string bookAuthor = Console.ReadLine();
                    foreach(Book item in LibraryBooks)
                    {
                        if (item.Author== bookAuthor)
                        {
                            allBooksAuthor.Add(item);
                        }
                        
                    }

                    foreach (Book authors in allBooksAuthor)
                    {
                        
                        authors.ShowOverview();
                    }
                    break;
                case 4:
                    Console.WriteLine($"Maak een keuze tussen de volgende opties" +
                        $"\n1.Om een isbnnummer te zoeken." +
                        $"\n2.Om alle isbnnummer te zoeken dat de waarde 0000000000000");
                     input = Convert.ToInt32(Console.ReadLine());
                    switch (input)
                    {
                        case 1:
                            Console.WriteLine("Geef het isbnnummer van het boek in:");
                            string isbnumber = Console.ReadLine();
                            foreach(Book item in LibraryBooks)
                            {
                                if (item.Isbn == isbnumber)
                                {
                                    item.ShowOverview();
                                }
                               
                            }
                            break;

                        case 2:
                            Console.WriteLine("De volgende boeken hebben 000000000000 isbnnummer:");
                            foreach (Book item in LibraryBooks)
                            {
                                item.ShowOverview();
                            }
                            break;

                        default: Console.WriteLine("Onbekende keuze");
                            break;
                    }
                    break;
                case 5:
                    Console.WriteLine("" +
                        "Kies uit de taal waarop je alle boeken wilt vinden:" +
                        "\n1.nederlands" +
                        "\n2.engels" +
                        "\n3.duits" +
                        "\n4.frans");
                    input = Convert.ToInt32(Console.ReadLine());
                    switch (input)
                    {
                        case 1:
                            foreach (Book item in LibraryBooks)
                            {
                                if (Language.nederlands==item.Languages)
                                {
                                    item.ShowOverview();
                                }
                            }
                            break;
                        case 2:
                            foreach (Book item in LibraryBooks)
                            {
                                if (Language.engels == item.Languages)
                                {
                                    item.ShowOverview();
                                }
                            }
                            break;
                        case 3:
                            foreach (Book item in LibraryBooks)
                            {
                                if (Language.duits == item.Languages)
                                {
                                    item.ShowOverview();
                                }
                            }
                            break;
                        case 4:
                            foreach (Book item in LibraryBooks)
                            {
                                if (Language.frans == item.Languages)
                                {
                                    item.ShowOverview();
                                }
                            }
                            break;
                        default:
                            Console.WriteLine("Onbekende keuze");

                            break;
                    }
                    
                    break;
                case 6:
                    Console.WriteLine("Geef de aantal paginas waarop je opzoek bent.");
                    uint bookPageCount = Convert.ToUInt32(Console.ReadLine());

                    foreach (Book item in LibraryBooks)
                    {
                        if (bookPageCount==item.PageCount)
                        {
                            item.ShowOverview();
                        }
                      
                    }
                    break;
                case 7:
                    Console.WriteLine("" +
                "Kies uit de volgende genre waarop je alle boeken wilt vinden:" +
                "\n1.Leerboek" +
                "\n2.schoolboek" +
                "\n3.Avonturenfictie");
                    input = Convert.ToInt32(Console.ReadLine());
                    switch (input)
                    {
                        case 1:
                            foreach (Book item in LibraryBooks)
                            {
                                if (Genre.Leerboek==item.Genre)
                                {
                                    item.ShowOverview();
                                }
                            }
                            break;
                        case 2:
                            foreach (Book item in LibraryBooks)
                            {
                                if (Genre.Schoolboek == item.Genre)
                                {
                                    item.ShowOverview();
                                }
                            }
                            break;
                        case 3:
                            foreach (Book item in LibraryBooks)
                            {
                                if (Genre.Avonturenfictie == item.Genre)
                                {
                                    item.ShowOverview();
                                }
                            }
                            break;
               
                        default:
                            Console.WriteLine("Onbekende keuze");

                            break;
                    }
                    break;
                case 8:
                    Console.WriteLine("Geef de datum van het boek op:");
                    DateTime date = Convert.ToDateTime(Console.ReadLine());
                    foreach (Book item in LibraryBooks)
                    {
                        if (item.DateOfRelease == date)
                        {
                            item.ShowOverview();
                        }
                    }
                    break;

                default:
                    Console.WriteLine("Onbekende keuze");
                    break;
            }

        }
        public void RemoveBook()
        {
            Book findingBook = FindingBook();
            if (LibraryBooks.Contains(findingBook))
            {
                Console.WriteLine($"Het volgende boek is verwijderd uit {Name}");
                findingBook.ShowOverview();
                LibraryBooks.Remove(findingBook);
            }
            else
            {
                    Console.WriteLine($"Boek is niet gevonden");   
            }
            Console.WriteLine();
        }
        public void UploadingBookCsvFile()
        {
            try
            {
                if (File.Exists("BooksCsvlines.csv"))
                {
                    string[] lines = File.ReadAllLines("BooksCsvlines.csv");
                    Book[] newBooks = new Book[lines.Length];
                    for (int i = 0; i < lines.Length; i++)
                    {
                        string[] column = lines[i].Split(",");
                        newBooks[i] = new Book(column[0], column[1], this);
                        this.AddBook(newBooks[i]);
                    }
                }
            }
            catch (Exception e)
            {

                Console.WriteLine(e.Message); ;
            }

        }
       public void UploadingCsvFiles()
        {
            UploadingBookCsvFile();
            UploadingNewsPaper();
            UploadingMagazines();
            UploadingFullBooksCsv();
            Console.WriteLine($"Bibliotheek is volledig ingeladen.");
        }
        public void UploadingFullBooksCsv()
        {
         
            try
            {
                if (File.Exists("Fullbooks.csv"))
                {
                    string[] lines = File.ReadAllLines("Fullbooks.csv");
                    Book[] newBooks = new Book[lines.Length];
                    for (int i = 0; i < lines.Length; i++)
                    {
                        string[] column = lines[i].Split(",");
                        string title = column[0];
                        string author = column[1];
                        string isbn = column[2];

                        Language language = Language.nederlands;
                        if (column[3] == "engels")
                        {
                            language = Language.engels;
                        }
                        if (column[3] == "duits")
                        {
                            language = Language.duits;
                        }
                        if (column[3] == "frans")
                        {
                            language = Language.frans;
                        }
                        uint pageCount = Convert.ToUInt32(column[4]);

                        Genre genre = Genre.Schoolboek;
                        if (column[5] == "Leerboek")
                        {
                            genre = Genre.Leerboek;
                        }
                        if (column[5] == "Avonturenfictie")
                        {
                            genre = Genre.Avonturenfictie;
                        }
                        string publisher = column[6];
                        DateTime releaseDate = Convert.ToDateTime(column[7]);
                        Book newBook = new Book(title,
                            author,
                            isbn,
                            language,
                            pageCount,
                            genre,
                            publisher,
                            releaseDate,
                            this);
                        this.AddBook(newBook);
                    }
                }
            }
            catch (Exception e)
            {

                Console.WriteLine(e.Message); ;
            }
        }
        public void LendingOrBringingBookBack() 
        {
            try
            {
                Console.WriteLine("" +
                        "Maak een keuze tussen de volgende opties:" +
                        "\n1.Voor een boek te lenen" +
                        "\n2.Om een boek terug te brengen.");

                int input = 0;
                input = Convert.ToInt32(Console.ReadLine());
                switch (input)
                {
                    case 1:
                        Book bookToFind = FindingBook();
                        if (bookToFind is not null)
                        {
                            bookToFind.Borrow();
                        }
                        else
                        {
                            Console.WriteLine("Boek is niet gevonden");
                        }

                        break;
                    case 2:
                        bookToFind = FindingBook();
                        if (bookToFind is not null)
                        {
                            bookToFind.Return();
                        }
                        else
                        {
                            Console.WriteLine("Boek is niet gevonden");
                        }
                        break;
                   
                     
                }
            }

            catch (Exception)
            {
                Console.WriteLine("Fout gevonden:Maak een keuze tussen  1 of 2.");
               
            }
        }
        
        public void LibraryMenu()
        {
            UploadingCsvFiles();
            Console.WriteLine($"Hallo, en Welkom bij {Name}");
            bool keepRunning = true;
            do
            {
                Console.WriteLine($"HOOFDMENU\n" +
                    $"Maak een keuze tussen de volgende opties:" +
                    $"\n1.Om al onze boeken te zien in onze bibliotheek." +
                    $"\n2.Een boek toevoegen (stap voor stap)." +
                    $"\n3.Gegevens van een boek aanpassen." +
                    $"\n4.Een boek zoeken." +
                    $"\n5.Om een boek te verwijderen." +
                    $"\n6.Om een csv bestand in te lezen.(In de bin folder is een extra csv bestand om te testen.)" +
                    $"\n7.Een krant of maandblad toevoegen aan de leeszaal." +
                    $"\n8.Alle kranten te tonen." +
                    $"\n9.Alle maandbladen te tonen." +
                    $"\n10.De aanwinsten van vandaag in de leeszaal" +
                    $"\n11.Een boek ontlenen of terugbrengen" +
                    $"\n12.Om te stoppen.");

                int userChoice = 0;
                try
                {
                    userChoice = Convert.ToInt32(Console.ReadLine());
                }
            
                catch (Exception)
                {
                    Console.WriteLine("Ongeldig! Voer een getal in tussen 1 en 12:");
                }
               
                switch (userChoice)
                {
                    case 1:
                        ShowAllBooks();
                        break;
                    case 2:
                        AddingBookStepByStep();
                        break;
                    case 3:
                        AddingInformation();
                        break;
                    case 4:
                        FindingBookInformation();
                            break;
                    case 5:
                        RemoveBook();
                       
                        break;
                    case 6:
                        ReadingCsvFileIn();
                        break;
                    case 7:
                        AddingMagazineOrNewsPaper();
                        break;
                    case 8:
                        ShowAllMagazines();
                        break;
                    case 9:
                        ShowAllNewsPapers();
                        break;
                    case 10:
                        AcquisitionsReadingRoomToday();
                        break;
                    case 11:
                        LendingOrBringingBookBack();
                        break;
                    case 12:
                        Console.WriteLine("Einde programma.");

                        keepRunning = false;
                        break;
                   

                }
                Console.WriteLine();

            } while (keepRunning);
        }

       
    }
}
