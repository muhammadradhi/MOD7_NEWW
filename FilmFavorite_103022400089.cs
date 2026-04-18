using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace MOD7_ERGOLAB
{
    internal class FilmFavorite_103022400089
    {
        public string title { get; set; }
        public string director { get; set; }
        public string year { get; set; }
        public string genre { get; set; }
        public int rating { get; set; }
        public int durationMinutes { get; set; }
        public bool isWatched { get; set; }



        public static void ReadJSON()
        {
            string jsonString = File.ReadAllText("jurnal7_1_103022400089.json");
            var data = JsonSerializer.Deserialize<FilmFavorite_103022400089>(jsonString);
            Console.WriteLine($"Film:   {data.title}");
            Console.WriteLine($"Pembuat:  {data.director}");
            Console.WriteLine($"Tahun:  {data.year}");
            Console.WriteLine($"Genre:  {data.genre}");
            Console.WriteLine($"Rating:  {data.rating}");
            Console.WriteLine($"Durasi:  {data.durationMinutes}");
            Console.WriteLine($"Sudah menonton: {data.isWatched}");
        }
    }
}
