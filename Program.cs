using MOD7_NEWW;
using System.Text.Json;

class Program
{
    static void Main(string[] args)
    {
        ReadJSON();
    }

    public static void ReadJSON()
    {
        string jsonString = File.ReadAllText("jurnal7_1_103022400084.json");
        FilmFavorit_103022400084 data = JsonSerializer.Deserialize<FilmFavorit_103022400084>(jsonString);

        Console.WriteLine("Title: " + data.title);
        Console.WriteLine("Director: " + data.director);
        Console.WriteLine("Year: " + data.year);
        Console.WriteLine("Genre: " + data.genre);
        Console.WriteLine("Rating: " + data.rating);
        Console.WriteLine("Duration in Minutes: " + data.durationMinutes);
        Console.WriteLine("Have Watched?: " + data.isWatched);
    }
}
