using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sibenice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //12 kroků do pekla
            try
            {
                Console.WriteLine("Kolik chceš pokusů na uhádnutí? (klasika je 12 btw)");
                int playerChances = int.Parse(Console.ReadLine());

                string slovonahadani = WordList.words[new Random().Next(0, WordList.words.Count)];
                Sibenice game = new Sibenice(slovonahadani, playerChances);
                
                game.BreakdownWord();
                while (game.IsRunning)
                {
                    Console.WriteLine("Zadej písmeno: ");
                    char playerGuess = char.Parse(Console.ReadLine());
                    game.DoGuess(playerGuess);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Něco se pokazilo: " + ex.Message);
            }

        }
    }
    internal class Sibenice
    {
        int MaxChances { get; set; }
        string WordToGuess { get; set; }
        public bool IsRunning { get; set; } = true;
        List<char> GuessedLetters { get; set; } = new List<char>();
        List<char> UngessedLetters { get; set; } = new List<char>();

        public Sibenice(string wordToGuess, int maxChances)
        {
            this.MaxChances = maxChances;
            this.WordToGuess = wordToGuess;
        }
        public int MinusChances()
        {
            return MaxChances--;
        }
        public List<char> BreakdownWord()
        {
            List<char> breakdown = new List<char>();
            foreach (char letter in WordToGuess)
            {
                UngessedLetters.Add(letter);
            }
            return breakdown;
        }
        public void DoGuess(char letter)
        {
            if (UngessedLetters.Contains(letter))
            {
                GuessedLetters.Add(letter);
                UngessedLetters.Remove(letter);
                Console.WriteLine("Uhadl jsi pismenko");

                if (UngessedLetters.Count == 0)
                {
                    IsRunning = false;
                    Console.WriteLine("Vyhrál jsi!");
                }
            }
            else
            {
                Console.WriteLine("Neuhadl jsi pismenko");
                MinusChances();

                if (MaxChances <= 0)
                {
                    IsRunning = false;
                    Console.WriteLine("Prohrál jsi!");
                }
            }

            PrintWordState(); // vypíše _ _ _ _ _ stav
        }
        public void PrintWordState()
        {
            foreach (char c in WordToGuess)
            {
                if (GuessedLetters.Contains(c))
                {
                    Console.Write(c + " ");
                }
                else
                {
                    Console.Write("_ ");
                }  
            }
            Console.WriteLine();
        }

    }

    internal static class WordList
    {
        public static List<string> words = new List<string>()
        {
            "ahoj",
            "csharp",
            "skibidi",
            "rizz",
            "gyatt",
            "ohio",
            "mewing",
            "sigma",
            "based",
            "cringe",
            "fanum",
            "goofy",
            "bingus",
            "booba",
            "griddy",
            "blud",
            "gyattractor",
            "ahhhellnaw",
            "zaza",
            "slay",
            "delulu",
            "npc",
            "cap",
            "noCap",
            "skrrt",
            "oomf",
            "mog",
            "slop",
            "literalPeak",
            "brainrot",
            "yap",
            "uwu"
        };
    }
}

