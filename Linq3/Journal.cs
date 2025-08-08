using System;

namespace JournalsApp
{
    internal class Journal
    {
        public string Name { get; set; }
        public string Genre { get; set; }
        public int Pages { get; set; }
        public DateTime ReleaseDate { get; set; }

        public override string ToString()
        {
            return $"{Name} ({Genre}), Pages: {Pages}, Released: {ReleaseDate.ToShortDateString()}";
        }
    }
}
