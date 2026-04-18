using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace MOD7_ERGOLAB
{
    public class FilmFavorit_103022400055
    {
        public string title { get; set; }
        public string director { get; set; }
        public string year { get; set; }
        public string genre { get; set; }
        public int rating { get; set; }
        public int durationMinutes { get; set; }
        public bool isWatched { get; set; }

        public void ReadJSON()
        {
            string fileName = "jurnal7_1_103022400055.json";
            string jsonString = File.ReadAllText(fileName);

            var data = JsonSerializer.Deserialize<FilmFavorit_103022400055>(jsonString);

            Console.WriteLine($"Nama Film: {data.title}");
            Console.WriteLine($"Sutradara Film: {data.director}");
            Console.WriteLine($"Tahun Film: {data.year}");
            Console.WriteLine($"Genre Film: {data.genre}");
            Console.WriteLine($"Rating Film: {data.rating}");
            Console.WriteLine($"Durasi Film: {data.durationMinutes}");
            Console.WriteLine($"Sudah menonton: {data.isWatched}");
        }
    }

    class Program
    {
        static void Main(string[] args )
        {
            FilmFavorit_103022400055 flm = new FilmFavorit_103022400055();
            flm.ReadJSON();

            Console.WriteLine();
        }
    }
}