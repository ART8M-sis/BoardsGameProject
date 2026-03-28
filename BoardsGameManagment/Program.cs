using Microsoft.EntityFrameworkCore;

namespace BoardsGameManagment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //AppDbContext context = null;
            //try
            //{
            //    context = new AppDbContext();

            //    context.Database.EnsureCreated();

            //    if (!context.Games.Any() && !context.Members.Any())
            //    {
            //        var members = new List<Entitis.Members>
            //        {
            //            new Entitis.Members { FullName = "Олександр Петренко", JoinDate = new DateTime(2023, 1, 15) },
            //            new Entitis.Members { FullName = "Марія Іваненко", JoinDate = new DateTime(2023, 2, 20) },
            //            new Entitis.Members { FullName = "Іван Коваленко", JoinDate = new DateTime(2023, 3, 10) },
            //            new Entitis.Members { FullName = "Олена Шевченко", JoinDate = new DateTime(2023, 4, 5) },
            //            new Entitis.Members { FullName = "Андрій Бондаренко", JoinDate = new DateTime(2023, 5, 12) }
            //        };
            //        context.Members.AddRange(members);

            //        var games = new List<Entitis.Games>
            //        {
            //            new Entitis.Games { Title = "Колонізатори", Genre = "Стратегія", MinPlayers = 3, MaxPlayers = 4 },
            //            new Entitis.Games { Title = "Квиток на потяг", Genre = "Сімейна", MinPlayers = 2, MaxPlayers = 5 },
            //            new Entitis.Games { Title = "Пандемія", Genre = "Кооперативна", MinPlayers = 2, MaxPlayers = 4 },
            //            new Entitis.Games { Title = "Коднейми", Genre = "Вечірка", MinPlayers = 2, MaxPlayers = 8 },
            //            new Entitis.Games { Title = "7 чудес", Genre = "Стратегія", MinPlayers = 3, MaxPlayers = 7 }
            //        };
            //        context.Games.AddRange(games);
            //        context.SaveChanges();

            //        var random = new Random();
            //        var sessions = new List<Entitis.Sessions>();

            //        for (int i = 0; i < 10; i++)
            //        {
            //            var game = games[random.Next(games.Count)];
            //            var session = new Entitis.Sessions
            //            {
            //                GameId = game.Id,
            //                Date = new DateTime(2024, random.Next(1, 13), random.Next(1, 28)),
            //                DurationMinutes = random.Next(30, 181)
            //            };
            //            sessions.Add(session);
            //        }
            //        context.Sessions.AddRange(sessions);
            //        context.SaveChanges();

            //        foreach (var session in sessions)
            //        {
            //            var game = context.Games.Find(session.GameId);
            //            int playerCount = random.Next(game.MinPlayers, game.MaxPlayers + 1);
            //            var selectedMembers = members.OrderBy(m => random.Next()).Take(playerCount).ToList();
            //            session.Members = selectedMembers;
            //        }
            //        context.SaveChanges();

            //        Console.WriteLine("База даних створена та заповнена тестовими даними.");
            //    }
            //    else
            //    {
            //        Console.WriteLine("База даних вже існує та містить дані.");
            //    }

            //    Console.WriteLine("\nІгри");
            //    foreach (var game in context.Games.Include(g => g.Sessions))
            //    {
            //        Console.WriteLine($"{game.Title} ({game.MinPlayers}-{game.MaxPlayers}) - {game.Sessions.Count} сесій");
            //    }

            //    Console.WriteLine("\nУчасники");
            //    foreach (var member in context.Members.Include(m => m.Sessions))
            //    {
            //        Console.WriteLine($"{member.FullName} - участь у {member.Sessions.Count} сесіях");
            //    }

            //    Console.WriteLine("\nСесії");
            //    foreach (var session in context.Sessions.Include(s => s.Game).Include(s => s.Members))
            //    {
            //        Console.WriteLine($"{session.Date:yyyy-MM-dd} | {session.Game.Title} | {session.DurationMinutes} хв | Учасників: {session.Members.Count}");
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"Помилка: {ex.Message}");
            //}

            while (true)
            {
                Console.WriteLine("Аналітика настільних ігор (EF Core)");
                Console.WriteLine("1. Всі сесії (гра, учасники, дата, тривалість)");
                Console.WriteLine("2. Топ-3 ігри за кількістю зіграних годин");
                Console.WriteLine("3. Рейтинг учасників за загальною кількістю хвилин");
                Console.WriteLine("4. Загальна статистика (всі сесії)");
                Console.WriteLine("5. Загальна статистика за період (бонус)");
                Console.WriteLine("0. Вихід");
                Console.Write("Виберіть опцію: ");

                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        Console.WriteLine("\n");
                        ShowAllSessions();
                        break;
                    case "2":
                        Console.WriteLine("\n");
                        TopGamesByHours();
                        break;
                    case "3":
                        Console.WriteLine("\n");
                        MemberRating();
                        break;
                    case "4":
                        Console.WriteLine("\n");
                        OverallStatistics(null, null);
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Невірний вибір. Спробуйте ще раз.");
                        break;
                }
                Console.WriteLine("\n");
            }
        }


        private static void ShowAllSessions()
        {
            using (var context = new AppDbContext())
            {
                var sessions = context.Sessions
                    .Include(s => s.Game)
                    .Include(s => s.Members)
                    .OrderByDescending(s => s.Date)
                    .ThenBy(s => s.Id)
                    .ToList();

                foreach (var session in sessions)
                {
                    Console.WriteLine($"\nДата: {session.Date:yyyy-MM-dd}, Тривалість: {session.DurationMinutes} хв, Гра: {session.Game.Title}");
                    if (session.Members.Any())
                        Console.WriteLine($"Учасники: {string.Join(", ", session.Members.Select(m => m.FullName))}");
                    else
                        Console.WriteLine("Учасників не зазначено.");
                }
            }
        }

        private static void TopGamesByHours()
        {
            using (var context = new AppDbContext())
            {
                var topGames = context.Sessions
                    .GroupBy(s => s.Game.Title)
                    .Select(g => new
                    {
                        GameTitle = g.Key,
                        TotalHours = g.Sum(s => s.DurationMinutes) / 60.0
                    })
                    .OrderByDescending(g => g.TotalHours)
                    .Take(3)
                    .ToList();

                Console.WriteLine("Топ-3 ігри за кількістю зіграних годин:");
                int rank = 1;
                foreach (var game in topGames)
                {
                    Console.WriteLine($"{rank}. {game.GameTitle} – {Math.Round(game.TotalHours, 1)} год");
                    rank++;
                }
            }
        }

        private static void MemberRating()
        {
            using (var context = new AppDbContext())
            {
                var members = context.Members
                    .Select(m => new
                    {
                        m.FullName,
                        TotalMinutes = m.Sessions.Sum(s => s.DurationMinutes)
                    })
                    .OrderByDescending(m => m.TotalMinutes)
                    .ToList();

                Console.WriteLine("Рейтинг учасників за загальною кількістю хвилин:");
                foreach (var member in members)
                {
                    Console.WriteLine($"{member.FullName} – {member.TotalMinutes} хв");
                }
            }
        }

        private static void OverallStatistics(DateTime? startDate, DateTime? endDate)
        {
            using (var context = new AppDbContext())
            {
                var query = context.Sessions.AsQueryable();
                if (startDate.HasValue)
                    query = query.Where(s => s.Date >= startDate.Value);
                if (endDate.HasValue)
                    query = query.Where(s => s.Date <= endDate.Value);

                var sessionCount = query.Count();
                var totalMinutes = query.Sum(s => s.DurationMinutes);

                Console.WriteLine($"Кількість сесій: {sessionCount}");
                Console.WriteLine($"Загальна тривалість: {totalMinutes} хв ({totalMinutes / 60.0:F1} год)");
            }
        }
    }
}