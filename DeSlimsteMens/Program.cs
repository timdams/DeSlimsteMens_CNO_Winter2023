using DeSlimsteMens.QuizvragenGenerator;

namespace DeSlimsteMens
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<QuizVraag> lijst = QuizvragenGenerator.QuizvragenGenerator.GenereerVraag(5, offline: true);

        }
    }
}