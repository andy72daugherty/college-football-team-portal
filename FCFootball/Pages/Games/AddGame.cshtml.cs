using FCFootball.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FCFootball.Pages;

[BindProperties]
public class AddGameModel : PageModel
{
    public string MessageColor;
    public string Message;

    private readonly FCFootballContext FCFootballContext;

    public AddGameModel(FCFootballContext SPC)
    {
        FCFootballContext = SPC;
    }

    public Game Game { get; set; }
	public List<SelectListItem> OpponentList { get; set; } = new();

	[BindProperty(SupportsGet = true)]
    public int? SeasonYear { get; set; }

    public void OnGet()
    {
        MessageColor = "Green";
        Message = "Please fill out the information below and click Add Game to Schedule.";

        if (SeasonYear != null)
        {
            Game = new Game { SeasonYear = SeasonYear.Value };
        }
        else
        {
            var mostRecentYear = FCFootballContext.Game
                .Select(g => g.SeasonYear)
                .ToList()
                .DefaultIfEmpty(DateTime.Now.Year)
                .Max();

            Game = new Game { SeasonYear = mostRecentYear };
        }

		OpponentList = FCFootballContext.Opponent
		.OrderBy(o => o.SchoolName)
		.Select(o => new SelectListItem
		{
			Value = o.OpponentID.ToString(),
			Text = o.SchoolName + " " + o.Mascot
		}).ToList();

	}

    public async Task<IActionResult> OnPostAddAsync()
    {

		OpponentList = FCFootballContext.Opponent
	        .OrderBy(o => o.SchoolName)
	        .Select(o => new SelectListItem
	        {
		        Value = o.OpponentID.ToString(),
		        Text = o.SchoolName + " " + o.Mascot
	        }).ToList();

		if (SeasonYear != null)
        {
            Game.SeasonYear = SeasonYear.Value;
        }

        try
        {
            FCFootballContext.Game.Add(Game);
            await FCFootballContext.SaveChangesAsync();

            TempData["strMessageColor"] = "Green";
            TempData["strMessage"] = "The game was successfully added to the schedule.";
        }
        catch (DbUpdateException objDbUpdateException)
        {
            // A database exception occurred while saving to the database.
            // Set the message.
            TempData["strMessageColor"] = "Red";
            TempData["strMessage"] = "The game was NOT added because the information given was invalid. Please try again.";
            //TempData["strMessage"] = Game.Opponent + " was NOT added. Please report this message to...: " + objDbUpdateException.InnerException.Message;
        }

        return RedirectToPage("MaintainGames", new { SelectedYear = Game.SeasonYear });
    }
}
