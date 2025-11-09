namespace AplikacjaMVC.Models;

public class MovieModel
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public int Year { get; set; }
    public required string Genre { get; set; }
}