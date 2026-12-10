using System.ComponentModel.DataAnnotations;

namespace Movie_Watchlist.Models;

public enum Status
{
    [Display(Name = "To Watch")]
    ToWatch,
    Watched,
}