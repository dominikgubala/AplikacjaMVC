namespace AplikacjaMVC.Models;

public class MovieModel
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public int Year { get; set; }
    public required string Genre { get; set; }
    public required string Duration { get; set; }
    public required string Director { get; set; }
}