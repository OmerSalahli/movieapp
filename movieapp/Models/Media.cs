using System;

namespace FilmArchive.Entities
{
    public abstract class BaseContent
    {
        public string Name { get; private set; }
        public int ReleaseYear { get; private set; }

        protected BaseContent(string name, int releaseYear)
        {
            Name = ValidateName(name);
            ReleaseYear = ValidateReleaseYear(releaseYear);
        }

        protected BaseContent() : this("Untitled", 0) { }

        private static string ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be null or empty.", nameof(name));
            return name;
        }

        private static int ValidateReleaseYear(int year)
        {
            if (year < 0)
                throw new ArgumentException("Release year cannot be negative.", nameof(year));
            return year;
        }

        public abstract void ShowDetails();
    }
}