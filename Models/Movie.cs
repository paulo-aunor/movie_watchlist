using System.ComponentModel.DataAnnotations;

namespace Movie_Watchlist.Models;

public class Movie
{
    public int Id { get; set; }
    
    [Required]
    public string Title { get; set; }
    [Required]
    public string Director { get; set; }
    [Required]
    [Range(1900, 2100)]
    public int ReleaseYear { get; set; }
    public Genre Genre { get; set; }
    public Status Status { get; set; }
    [Range(1,10)]
    public int? Rating {get; set;}
    public DateOnly? WatchedOn{get; set;}
    public string? PosterUrl{get; set;}
    public string? Notes { get; set; }
    
}