using System.Net.Http;
using System.Text.Json;

namespace DeSlimsteMens.QuizvragenGenerator
{
    internal class QuizvragenGenerator
    {
        private static readonly HttpClient HttpClient = new();

        private static readonly List<QuizVraag> OfflineVragen = new()
        {
            new QuizVraag
            {
                Type = "multiple",
                Difficulty = "easy",
                Category = "Demo",
                Question = "Wat is de uitkomst van 2 + 2?",
                CorrectAnswer = "4",
                IncorrectAnswers = new[] { "3", "5", "22" }
            },
            new QuizVraag
            {
                Type = "multiple",
                Difficulty = "easy",
                Category = "Demo",
                Question = "Welke taal draait op de CLR?",
                CorrectAnswer = "C#",
                IncorrectAnswers = new[] { "Python", "C", "JavaScript" }
            },
            new QuizVraag
            {
                Type = "multiple",
                Difficulty = "medium",
                Category = "Demo",
                Question = "Wat doet JSON meestal voorstellen?",
                CorrectAnswer = "Een tekstformaat voor data-uitwisseling",
                IncorrectAnswers = new[] { "Een database", "Een programmeertaal", "Een afbeeldingsformaat" }
            },
            new QuizVraag
            {
                Type = "multiple",
                Difficulty = "easy",
                Category = "Demo",
                Question = "Welke keywoord gebruik je om een variabele onveranderlijk te maken?",
                CorrectAnswer = "const",
                IncorrectAnswers = new[] { "var", "let", "static" }
            }
        };

        private static List<QuizVraag> NeemOfflineVragen(int aantal)
        {
            if (aantal <= 0)
            {
                return new List<QuizVraag>();
            }

            return OfflineVragen
                .OrderBy(_ => Random.Shared.Next())
                .Take(aantal)
                .ToList();
        }

        public static List<QuizVraag> GenereerVraag(int aantal = 1, bool offline = false)
        {
            if (offline)
            {
                return NeemOfflineVragen(aantal);
            }

            if (aantal <= 0)
            {
                return new List<QuizVraag>();
            }

            string query = $"https://opentdb.com/api.php?amount={aantal}&type=multiple";

            try
            {
                var json = HttpClient.GetStringAsync(query).GetAwaiter().GetResult();
                var rootQuiz = JsonSerializer.Deserialize<JsonQuizRootApiResponse>(json);

                if (rootQuiz is null)
                {
                    return new List<QuizVraag>();
                }

                if (rootQuiz.ResponseCode == 0)
                {
                    return rootQuiz.QuizVragen ?? new List<QuizVraag>();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Fout bij ophalen quizvragen: {e.Message}");
            }

            return new List<QuizVraag>();
        }
    }
}
