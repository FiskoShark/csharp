
using EFcore04.Data;
using EFcore04.Models;
using EFcore04.Services;
using Microsoft.EntityFrameworkCore;

// Підключення до бази даних
var options = new DbContextOptionsBuilder<AppDbContext>()
    .UseSqlServer(
        @"Server=(localdb)\MSSQLLocalDB;Database=EFcore04Db;Trusted_Connection=True;TrustServerCertificate=True;"
    )
    .Options;

using var context = new AppDbContext(options);

// Створення сервісу для роботи з бібліотекою
var service = new LibraryService(context);

bool isRunning = true;

while (isRunning)
{
    Console.WriteLine("\n===== БІБЛІОТЕЧНА СИСТЕМА =====");
    Console.WriteLine("1. Додати бібліотеку");
    Console.WriteLine("2. Переглянути бібліотеки");
    Console.WriteLine("3. Додати книгу");
    Console.WriteLine("4. Переглянути книги");
    Console.WriteLine("5. Видати книгу");
    Console.WriteLine("6. Повернути книгу");
    Console.WriteLine("7. Видалити бібліотеку");

    Console.WriteLine("8. Видалити книгу");
    Console.WriteLine("9. Переглянути архів\r\n");
    Console.WriteLine("0. Вийти");

    Console.Write("\nОберіть дію: ");
    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.Write("Введіть назву бібліотеки: ");
            string name = Console.ReadLine() ?? "";
            Console.Write("Введіть розташування: ");
            string location = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(location))
            {
                Console.WriteLine("Усі поля повинні бути заповнені.");
                break;
            }
            service.AddLibrary(name, location);
            Console.WriteLine("Бібліотеку успішно додано!");
            break;



        case "2":
            var libraries = service.GetLibraries();
            if (libraries.Count == 0)
            {
                Console.WriteLine("Бібліотек поки немає.");
                break;
            }
            Console.WriteLine("\n===== СПИСОК БІБЛІОТЕК =====");
            foreach (var library in libraries)
            {
                Console.WriteLine(
                    $"ID: {library.Id} | Назва: {library.Name} | Розташування: {library.Location}"
                );
            }
            break;


        case "3": // Додати книгу
            var availableLibraries = service.GetLibraries();
            if (availableLibraries.Count == 0)
            {
                Console.WriteLine("Спочатку створіть бібліотеку.");
                break;
            }

            Console.WriteLine("\n===== ОБЕРІТЬ БІБЛІОТЕКУ =====");
            foreach (var library in availableLibraries)
            {
                Console.WriteLine($"{library.Id}. {library.Name}");
            }

            Console.Write("ID бібліотеки: ");
            if (!int.TryParse(Console.ReadLine(), out int libraryId) ||
                !availableLibraries.Any(l => l.Id == libraryId))
            {
                Console.WriteLine("Некоректний ID бібліотеки.");
                break;
            }

            Console.Write("Назва книги: ");
            string title = Console.ReadLine() ?? "";
            Console.Write("Автор книги: ");
            string author = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(title) ||
                string.IsNullOrWhiteSpace(author))
            {
                Console.WriteLine("Усі поля повинні бути заповнені.");
                break;
            }

            service.AddBook(title, author, libraryId);
            Console.WriteLine("Книгу успішно додано!");
            break; // ---   --- --- --- --- --- --- --- --- --- 3 //

        case "4":
            Console.WriteLine("\n===== ПЕРЕГЛЯД КНИГ =====");
            Console.WriteLine("1. Усі книги");
            Console.WriteLine("2. Книги конкретної бібліотеки");
            Console.Write("Оберіть дію: ");

            string? bookChoice = Console.ReadLine();
            List<Book> booksToShow;

            if (bookChoice == "1")
            { booksToShow = service.GetBooks(); }

            else if (bookChoice == "2")
            {
                var librariesForBooks = service.GetLibraries();
                if (librariesForBooks.Count == 0)
                { Console.WriteLine("Бібліотек поки немає.");
                  break; }

                foreach (var libraryItem in librariesForBooks)
                { Console.WriteLine($"{libraryItem.Id}. {libraryItem.Name}"); }

                Console.Write("Введіть ID бібліотеки: ");
                if (!int.TryParse(Console.ReadLine(), out int selectedLibraryId) ||
                    !librariesForBooks.Any(l => l.Id == selectedLibraryId))
                {
                    Console.WriteLine("Некоректний ID бібліотеки.");
                    break;
                }
                booksToShow = service.GetBooksByLibrary(selectedLibraryId);
            }
            else
            { Console.WriteLine("Невідома команда.");
              break; }
            if (booksToShow.Count == 0)
            { Console.WriteLine("Книг не знайдено.");
              break; }

            foreach (var bookItem in booksToShow)
            {
                string bookStatus = bookItem.IsAvailable ? "Доступна" : "Видана";
                Console.WriteLine(
                    $"ID: {bookItem.Id} | Назва: {bookItem.Title} | " +
                    $"Автор: {bookItem.Author} | Бібліотека: {bookItem.Library.Name} | " +
                    $"Статус: {bookStatus}"
                );
            }
            break;



        case "5":
            Console.Write("Введіть ID книги для видачі: ");
            if (!int.TryParse(Console.ReadLine(), out int borrowBookId))
            { Console.WriteLine("Некоректний ID.");
              break; }

            if (service.BorrowBook(borrowBookId))
                Console.WriteLine("Книгу успішно видано!");
            else
                Console.WriteLine("Книгу не знайдено або вона вже видана.");
            break;



        case "6":
            Console.Write("Введіть ID книги для повернення: ");
            if (!int.TryParse(Console.ReadLine(), out int returnBookId))
            { Console.WriteLine("Некоректний ID.");
              break; }

            if (service.ReturnBook(returnBookId))
                Console.WriteLine("Книгу успішно повернуто!");
            else
                Console.WriteLine("Книгу не знайдено або вона вже доступна.");
            break;




        case "7":
            var librariesForDeletion = service.GetLibraries();

            if (librariesForDeletion.Count == 0)
            { Console.WriteLine("Немає бібліотек для видалення.");
              break; }


            Console.WriteLine("\n===== ВИДАЛЕННЯ БІБЛІОТЕКИ =====");
            foreach (var libraryItem in librariesForDeletion)
            { Console.WriteLine($"{libraryItem.Id}. {libraryItem.Name}"); }

            Console.Write("Введіть ID бібліотеки: ");
            if (!int.TryParse(Console.ReadLine(), out int deleteLibraryId))
            { Console.WriteLine("Некоректний ID.");
              break; }

            Console.Write("Ви впевнені? Введіть ТАК для підтвердження: ");
            string? confirmation = Console.ReadLine();

            if (confirmation?.ToUpper() != "ТАК")
            { Console.WriteLine("Видалення скасовано.");
              break; }

            if (service.DeleteLibrary(deleteLibraryId))
                Console.WriteLine("Бібліотеку та її книги успішно видалено!");
            else
                Console.WriteLine("Бібліотеку не знайдено або вона містить видані книги.");
            break;




        case "8":
            Console.WriteLine("\n===== ВИДАЛЕННЯ КНИГИ =====");
            var booksForDeletion = service.GetBooks();

            if (booksForDeletion.Count == 0)
            { Console.WriteLine("Немає книг для видалення.");
              break; }

            foreach (var bookItem in booksForDeletion)
            {
                Console.WriteLine(
                    $"{bookItem.Id}. {bookItem.Title} — {bookItem.Author} " +
                    $"({bookItem.Library.Name})"
                );
            }
            Console.Write("Введіть ID книги: ");
            if (!int.TryParse(Console.ReadLine(), out int deleteBookId))
            { Console.WriteLine("Некоректний ID.");
              break; }

            Console.Write("Ви впевнені? Введіть ТАК для підтвердження: ");
            string? bookConfirmation = Console.ReadLine();

            if (bookConfirmation?.ToUpper() != "ТАК")
            { Console.WriteLine("Видалення скасовано.");
              break; }

            if (service.DeleteBook(deleteBookId))
                Console.WriteLine("Книгу видалено та переміщено до архіву!");
            else
                Console.WriteLine("Книгу не знайдено.");
            break;




        case "9":
            Console.WriteLine("\n===== АРХІВ КНИГ =====");
            var archivedBooks = service.GetArchivedBooks();

            if (archivedBooks.Count == 0)
            { Console.WriteLine("Архів поки порожній.");
              break; }

            foreach (var archivedBook in archivedBooks)
            {
                string previousStatus = archivedBook.WasAvailable
                    ? "Доступна"
                    : "Видана";

                Console.WriteLine(
                    $"ID архіву: {archivedBook.Id} | " +
                    $"ID книги: {archivedBook.OriginalBookId} | " +
                    $"Назва: {archivedBook.Title} | " +
                    $"Автор: {archivedBook.Author} | " +
                    $"Бібліотека: {archivedBook.LibraryName} | " +
                    $"Попередній статус: {previousStatus} | " +
                    $"Дата видалення: {archivedBook.DeletedAt}"
                );
            }
            break;


        case "0":
            isRunning = false;
            Console.WriteLine("До побачення!"); 
            break;

        default:
            Console.WriteLine("Невідома команда. Спробуйте ще раз.");
            break;
    }
}



