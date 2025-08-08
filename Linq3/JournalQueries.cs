using System;
using System.Linq;

namespace JournalsApp
{
    internal static class JournalQueries
    {
        public static bool AllPagesMoreThan30(Journal[] journals)
        {
            return journals.All(j => j.Pages > 30);
        }
        public static bool AllGenresAllowed(Journal[] journals)
        {
            string[] allowed_genres = { "Politics", "Fashion", "Sport" };
            return journals.All(j => allowed_genres.Contains(j.Genre));
        }
        public static bool AnyGardenGenre(Journal[] journals)
        {
            return journals.Any(j => j.Genre == "Garden and Home");
        }

        public static bool AnyFishingGenre(Journal[] journals)
        {
            return journals.Any(j => j.Genre == "Fishing");
        }

        public static bool ContainsHuntingGenre(Journal[] journals)
        {
            return journals.Any(j => j.Genre.Equals("Hunting", StringComparison.OrdinalIgnoreCase));

        }

        public static Journal FirstJournal2022(Journal[] journals)
        {
            return journals.FirstOrDefault(j => j.ReleaseDate.Year == 2022);
        }

        public static Journal LastJournalStartingWithAuto(Journal[] journals)
        {
            return journals.LastOrDefault(j => j.Name.StartsWith("Auto", StringComparison.OrdinalIgnoreCase));
        }
    }
}
