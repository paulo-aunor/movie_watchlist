using System.ComponentModel.DataAnnotations;

namespace Movie_Watchlist.Models;

public enum Genre
{
    Action, 
    Comedy, 
    Drama, 
    Horror, 
    [Display(Name = "Sci-Fi")]
    SciFi 
}