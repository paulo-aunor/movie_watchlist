using Microsoft.EntityFrameworkCore;
using Movie_Watchlist.Models;

namespace Movie_Watchlist.Data;

public class MovieWatchlistDbContext : DbContext
{
    private DbSet<Movie> Movies { get; set; }
}