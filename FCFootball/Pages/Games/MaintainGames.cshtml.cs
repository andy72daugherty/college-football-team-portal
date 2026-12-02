using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FCFootball.Models;

namespace FCFootball.Pages.Games;

public class MaintainGamesModel : PageModel
{
    public string MessageColor;
    public string Message;

    private readonly FCFootballContext FCFootballContext;
    public MaintainGamesModel(FCFootballContext SPC)
    {
        FCFootballContext = SPC;
    }

    public class GameResult
    {
        public string? SchoolName;
        public string? Mascot;
        public string? Image;
        public DateTime? Date;
        public bool? Home;
        public int? GameID;
        public byte? TeamScore;
        public byte? OpponentScore;
        public string? Result;
        public string? Website;
        public int? SeasonYear;
    }

    [BindProperty(SupportsGet = true)]
    public int? SelectedYear { get; set; }

    public List<int> AvailableYears { get; set; } = new();
    private IQueryable<GameResult> ResultIQueryable;
    public IList<GameResult> ResultIList;

    public async Task OnGetAsync()
    {
        // Set the message.
        if (TempData["strMessage"] == null)
        {
            TempData["strMessageColor"] = "Green";
            TempData["strMessage"] = "Please choose an option below.";
        }
        else
        {
            MessageColor = TempData["strMessageColor"].ToString();
            Message = TempData["strMessage"].ToString();
        }

        // Get distinct season years from the Game table
        AvailableYears = await FCFootballContext.Game
            .Select(g => g.SeasonYear)
            .Distinct()
            .OrderByDescending(y => y)
            .ToListAsync();

        // Default to most recent year if not provided
        if (SelectedYear == null && AvailableYears.Count > 0)
        {
            SelectedYear = AvailableYears.First();
        }

        // Define the filtered database query
        ResultIQueryable = (
            from g in FCFootballContext.Game
            join o in FCFootballContext.Opponent on g.OpponentID equals o.OpponentID
            where g.SeasonYear == SelectedYear
            orderby g.Date
            select new GameResult
            {
                SchoolName = o.SchoolName,
                Mascot = o.Mascot,
                Image = o.Image,
                Website = o.Website,
                Date = g.Date,
                Home = g.Home,
                GameID = g.GameID,
                TeamScore = g.TeamScore,
                OpponentScore = g.OpponentScore,
                Result = g.Result,
                SeasonYear = g.SeasonYear
            });

        // Load the games to be displayed
        ResultIList = await ResultIQueryable.ToListAsync();
    }
}
