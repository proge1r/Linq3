using System;

namespace JournalsApp
{
    internal static class JournalRunner
    {
        public static void Run()
        {
            Journal[] journals = new Journal[]
            {
                new Journal { Name = "Politics Today", Genre = "Политика", Pages = 45, ReleaseDate = new DateTime(2021, 5, 1) },
                new Journal { Name = "Fashion Weekly", Genre = "Мода", Pages = 38, ReleaseDate = new DateTime(2022, 3, 15) },
                new Journal { Name = "Sports Monthly", Genre = "Спорт", Pages = 52, ReleaseDate = new DateTime(2022, 1, 20) },
                new Journal { Name = "Garden and Home", Genre = "Сад и Огород", Pages = 30, ReleaseDate = new DateTime(2020, 7, 10) },
                new Journal { Name = "Fishing Times", Genre = "Рыбалка", Pages = 34, ReleaseDate = new DateTime(2022, 9, 5) },
                new Journal { Name = "Hunting Pro", Genre = "Охота", Pages = 40, ReleaseDate = new DateTime(2019, 11, 11) },
                new Journal { Name = "auto world", Genre = "Техника", Pages = 33, ReleaseDate = new DateTime(2022, 12, 1) },
                new Journal { Name = "Авто новости", Genre = "Техника", Pages = 37, ReleaseDate = new DateTime(2021, 10, 25) }
            };

            Console.WriteLine($"\nВсе журналы имеют больше 30 страниц: {JournalQueries.AllPagesMoreThan30(journals)}");
            Console.WriteLine($"Все журналы относятся к жанрам Политика, Мода или Спорт: {JournalQueries.AllGenresAllowed(journals)}");
            Console.WriteLine($"Есть журнал жанра 'Сад и Огород': {JournalQueries.AnyGardenGenre(journals)}");
            Console.WriteLine($"Есть журнал жанра 'Рыбалка': {JournalQueries.AnyFishingGenre(journals)}");
            Console.WriteLine($"Есть журнал жанра 'Охота' (без учёта регистра): {JournalQueries.ContainsHuntingGenre(journals)}");

            var first2022 = JournalQueries.FirstJournal2022(journals);
            Console.WriteLine($"Первый журнал, выпущенный в 2022 году: {first2022 ?? (object)"Нет"}");

            var lastAuto = JournalQueries.LastJournalStartingWithAuto(journals);
            Console.WriteLine($"Последний журнал, название которого начинается с 'Авто': {lastAuto ?? (object)"Нет"}");
        }
    }
}
