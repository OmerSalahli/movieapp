using FilmArchive.Entities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace FilmArchive.DataAccess
{
    public class FilmRepository
    {
        private static readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true };
        private readonly string _storagePath;

        public FilmRepository(string storagePath = "Store/films.json")
        {
            if (string.IsNullOrWhiteSpace(storagePath))
                throw new ArgumentException("Storage path is required.", nameof(storagePath));

            _storagePath = storagePath;
            EnsureStorageInitialized();
        }

        private void EnsureStorageInitialized()
        {
            var directory = Path.GetDirectoryName(_storagePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            if (!File.Exists(_storagePath))
                PersistFilms(new List<Film>());
        }

        private List<Film> RetrieveFilms()
        {
            try
            {
                var json = File.ReadAllText(_storagePath);
                return string.IsNullOrWhiteSpace(json)
                    ? new List<Film>()
                    : JsonSerializer.Deserialize<List<Film>>(json, _jsonOptions) ?? new List<Film>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading storage: {ex.Message}");
                return new List<Film>();
            }
        }

        private void PersistFilms(List<Film> films)
        {
            try
            {
                var json = JsonSerializer.Serialize(films, _jsonOptions);
                File.WriteAllText(_storagePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error writing storage: {ex.Message}");
            }
        }

        public void CreateFilm(Film film)
        {
            if (film == null) throw new ArgumentNullException(nameof(film));

            var films = RetrieveFilms();
            if (films.Any(f => string.Equals(f.Name, film.Name, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("A film with this name already exists.");
                return;
            }

            films.Add(film);
            PersistFilms(films);
            Console.WriteLine(string.Concat(film.Name, " was added to the archive."));
        }

        public IReadOnlyList<Film> GetAllFilms() => RetrieveFilms();

        public void DisplayAllFilms()
        {
            var films = RetrieveFilms();
            if (films.Count == 0)
            {
                Console.WriteLine("Your film archive is empty.");
                return;
            }

            Console.WriteLine("\n< Your Film Archive >");
            foreach (var film in films)
                film.ShowDetails();
            Console.WriteLine("< End of Archive >");
        }

        public void DeleteFilm(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required.", nameof(name));

            var films = RetrieveFilms();
            var filmToDelete = films.FirstOrDefault(f => string.Equals(f.Name, name, StringComparison.OrdinalIgnoreCase));
            if (filmToDelete == null)
            {
                Console.WriteLine("Film not found.");
                return;
            }

            films.Remove(filmToDelete);
            PersistFilms(films);
            Console.WriteLine($"{name} was removed successfully.");
        }

        public Film? FindFilmByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return null;
            return RetrieveFilms().FirstOrDefault(f => string.Equals(f.Name, name, StringComparison.OrdinalIgnoreCase));
        }

        public void ModifyFilm(Film updatedFilm)
        {
            if (updatedFilm == null) throw new ArgumentNullException(nameof(updatedFilm));

            var films = RetrieveFilms();
            var index = films.FindIndex(f => string.Equals(f.Name, updatedFilm.Name, StringComparison.OrdinalIgnoreCase));
            if (index == -1)
            {
                Console.WriteLine("Error: Could not find the original film to update.");
                return;
            }

            films[index] = updatedFilm;
            PersistFilms(films);
        }
    }
}
