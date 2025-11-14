using FilmArchive.Entities;
using FilmArchive.DataAccess;
using System;
using System.Linq;

namespace ConsoleAppHost
{
    class Program
    {
        private static readonly FilmRepository _repository = new FilmRepository("Store/films.json");

        static void Main(string[] args)
        {
            while (true)
            {
                DisplayMenu();
                string choice = Console.ReadLine()?.Trim() ?? string.Empty;
                Console.Clear();

                switch (choice)
                {
                    case "1":
                        HandleCreateFilm();
                        break;
                    case "2":
                        HandleDeleteFilm();
                        break;
                    case "3":
                        _repository.DisplayAllFilms();
                        break;
                    case "4":
                        HandleUpdateViewStatus();
                        break;
                    case "5":
                        HandleStreamFilm();
                        break;
                    case "6":
                        Console.WriteLine("Goodbye!");
                        return;
                    default:
                        Console.WriteLine("Invalid option. Please choose from 1-6.");
                        break;
                }

                Console.WriteLine("\nPress Enter to return to the menu...");
                Console.ReadLine();
            }
        }

        private static void DisplayMenu()
        {
            Console.Clear();
            Console.WriteLine("< Film Archive Manager >");
            Console.WriteLine("1. Add Film");
            Console.WriteLine("2. Remove Film");
            Console.WriteLine("3. Show All Films");
            Console.WriteLine("4. Update View Status");
            Console.WriteLine("5. Stream a Film");
            Console.WriteLine("6. Exit");
            Console.Write("Select an option: ");
        }

        private static void HandleCreateFilm()
        {
            Console.Write("Enter Name: ");
            string name = Console.ReadLine()?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Name is required.");
                return;
            }

            Console.Write("Enter Release Year: ");
            if (!int.TryParse(Console.ReadLine(), out int year))
            {
                Console.WriteLine("Invalid year.");
                return;
            }

            var categories = Enum.GetValues(typeof(Category)).Cast<Category>().ToArray();
            for (int i = 0; i < categories.Length; i++)
                Console.WriteLine($"{i}. {categories[i]}");

            Console.Write("Enter category number: ");
            if (!int.TryParse(Console.ReadLine(), out int categoryIndex) ||
                categoryIndex < 0 || categoryIndex >= categories.Length)
            {
                Console.WriteLine("Invalid category.");
                return;
            }

            var category = categories[categoryIndex];
            var newFilm = new Film(name, year, category);
            _repository.CreateFilm(newFilm);
        }

        private static void HandleDeleteFilm()
        {
            Console.Write("Enter name of film to remove: ");
            string name = Console.ReadLine()?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Name cannot be empty.");
                return;
            }

            _repository.DeleteFilm(name);
        }

        private static void HandleUpdateViewStatus()
        {
            Console.Write("Enter name of film to update: ");
            string name = Console.ReadLine()?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Name is required.");
                return;
            }

            Film? film = _repository.FindFilmByName(name);
            if (film == null)
            {
                Console.WriteLine("Film not found.");
                return;
            }

            Console.WriteLine($"Current status for {film.Name}: {(film.IsViewed ? "Viewed" : "Not Viewed")}");
            Console.Write("Mark as viewed? (y/n): ");
            string response = Console.ReadLine()?.Trim().ToLowerInvariant() ?? string.Empty;

            if (response == "y")
            {
                film.SetAsViewed();
                _repository.ModifyFilm(film);
                Console.WriteLine("Status updated to 'Viewed'.");
            }
            else if (response == "n")
            {
                film.SetAsUnviewed();
                _repository.ModifyFilm(film);
                Console.WriteLine("Status updated to 'Not Viewed'.");
            }
            else
            {
                Console.WriteLine("Invalid response. No changes made.");
            }
        }

        private static void HandleStreamFilm()
        {
            Console.Write("Enter name of film to stream: ");
            string name = Console.ReadLine()?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Name is required.");
                return;
            }

            Film? film = _repository.FindFilmByName(name);
            if (film == null)
            {
                Console.WriteLine("Film not found.");
                return;
            }

            film.StartStream();
            Console.WriteLine("Press Enter to stop streaming...");
            Console.ReadLine();
            film.StopStream();
        }
    }
}
