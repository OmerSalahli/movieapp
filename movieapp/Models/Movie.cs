using FilmArchive.Contracts;
using System;

namespace FilmArchive.Entities
{
    public class Film : BaseContent, IStreamable
    {
        public Category Category { get; set; }
        public bool IsViewed { get; private set; }

        public Film(string name, int releaseYear, Category category)
            : base(name, releaseYear)
        {
            Category = category;
            IsViewed = false;
        }

        public Film() : base() { }

        public override void ShowDetails()
        {
            var status = IsViewed ? "Viewed" : "Not Viewed";
            Console.WriteLine($"Name: {Name} ({ReleaseYear})");
            Console.WriteLine($"Category: {Category}");
            Console.WriteLine($"Status: {status}");
            Console.WriteLine("--------------------");
        }

        public void StartStream() => Console.WriteLine($"Streaming {Name}...");
        public void StopStream() => Console.WriteLine($"{Name} stream stopped.");
        public void SetAsViewed() => IsViewed = true;
        public void SetAsUnviewed() => IsViewed = false;
    }
}