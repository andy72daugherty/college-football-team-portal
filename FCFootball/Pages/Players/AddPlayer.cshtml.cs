using FCFootball.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using System.IO;

namespace FCFootball.Pages.Players;

[BindProperties]
public class AddPlayerModel : PageModel
{
    public string MessageColor;
    public string Message;

    private readonly FCFootballContext FCFootballContext;
    private readonly IWebHostEnvironment IWebHostEnvironment;

    public AddPlayerModel(FCFootballContext SPC, IWebHostEnvironment IWHE)
    {
        FCFootballContext = SPC;
        IWebHostEnvironment = IWHE;
    }

    public Player Player { get; set; }

    [NotMapped]
    public IFormFile PlayerImage { get; set; }

	public List<SelectListItem> StateList { get; set; } = new()
{
	new SelectListItem { Value = "AL", Text = "AL" },
	new SelectListItem { Value = "AK", Text = "AK" },
	new SelectListItem { Value = "AZ", Text = "AZ" },
	new SelectListItem { Value = "AR", Text = "AR" },
	new SelectListItem { Value = "CA", Text = "CA" },
	new SelectListItem { Value = "CO", Text = "CO" },
	new SelectListItem { Value = "CT", Text = "CT" },
	new SelectListItem { Value = "DE", Text = "DE" },
	new SelectListItem { Value = "FL", Text = "FL" },
	new SelectListItem { Value = "GA", Text = "GA" },
	new SelectListItem { Value = "HI", Text = "HI" },
	new SelectListItem { Value = "ID", Text = "ID" },
	new SelectListItem { Value = "IL", Text = "IL" },
	new SelectListItem { Value = "IN", Text = "IN" },
	new SelectListItem { Value = "IA", Text = "IA" },
	new SelectListItem { Value = "KS", Text = "KS" },
	new SelectListItem { Value = "KY", Text = "KY" },
	new SelectListItem { Value = "LA", Text = "LA" },
	new SelectListItem { Value = "ME", Text = "ME" },
	new SelectListItem { Value = "MD", Text = "MD" },
	new SelectListItem { Value = "MA", Text = "MA" },
	new SelectListItem { Value = "MI", Text = "MI" },
	new SelectListItem { Value = "MN", Text = "MN" },
	new SelectListItem { Value = "MS", Text = "MS" },
	new SelectListItem { Value = "MO", Text = "MO" },
	new SelectListItem { Value = "MT", Text = "MT" },
	new SelectListItem { Value = "NE", Text = "NE" },
	new SelectListItem { Value = "NV", Text = "NV" },
	new SelectListItem { Value = "NH", Text = "NH" },
	new SelectListItem { Value = "NJ", Text = "NJ" },
	new SelectListItem { Value = "NM", Text = "NM" },
	new SelectListItem { Value = "NY", Text = "NY" },
	new SelectListItem { Value = "NC", Text = "NC" },
	new SelectListItem { Value = "ND", Text = "ND" },
	new SelectListItem { Value = "OH", Text = "OH" },
	new SelectListItem { Value = "OK", Text = "OK" },
	new SelectListItem { Value = "OR", Text = "OR" },
	new SelectListItem { Value = "PA", Text = "PA" },
	new SelectListItem { Value = "RI", Text = "RI" },
	new SelectListItem { Value = "SC", Text = "SC" },
	new SelectListItem { Value = "SD", Text = "SD" },
	new SelectListItem { Value = "TN", Text = "TN" },
	new SelectListItem { Value = "TX", Text = "TX" },
	new SelectListItem { Value = "UT", Text = "UT" },
	new SelectListItem { Value = "VT", Text = "VT" },
	new SelectListItem { Value = "VA", Text = "VA" },
	new SelectListItem { Value = "WA", Text = "WA" },
	new SelectListItem { Value = "WV", Text = "WV" },
	new SelectListItem { Value = "WI", Text = "WI" },
	new SelectListItem { Value = "WY", Text = "WY" }
};


	[BindProperty(SupportsGet = true)]
    public int? RosterYear { get; set; }

    public void OnGet()
    {
        MessageColor = "Green";
        Message = "Please fill out the information below and click Add Player to Roster.";

        if (RosterYear != null)
        {
            Player = new Player { RosterYear = RosterYear.Value };
        }
        else
        {
            var mostRecentYear = FCFootballContext.Player
                .Select(p => p.RosterYear)
                .ToList()
                .DefaultIfEmpty(DateTime.Now.Year)
                .Max();

            Player = new Player { RosterYear = mostRecentYear };
        }
    }

    public async Task<IActionResult> OnPostAddAsync()
    {
        if (RosterYear != null)
        {
            Player.RosterYear = RosterYear.Value;
        }

        if (PlayerImage != null)
        {
            MessageColor = "Green";
            Message = "Image received: " + PlayerImage.FileName;

            string strImagesPath = Path.Combine(IWebHostEnvironment.WebRootPath, "images");
            string strFileName = Path.GetFileName(PlayerImage.FileName);
            string strFilePath = Path.Combine(strImagesPath, strFileName);
            using (var objFileStream = new FileStream(strFilePath, FileMode.Create))
            {
                PlayerImage.CopyTo(objFileStream);
            }
            Player.Image = strFileName;
        }

        try
        {
            FCFootballContext.Player.Add(Player);
            await FCFootballContext.SaveChangesAsync();

            TempData["strMessageColor"] = "Green";
            TempData["strMessage"] = Player.FirstName + " " + Player.LastName + " was successfully added to the roster.";
        }
        catch (DbUpdateException)
        {
            TempData["strMessageColor"] = "Red";
            TempData["strMessage"] = "The player was NOT added because the information given was invalid. Please try again.";
        }

        return RedirectToPage("MaintainPlayers", new { SelectedYear = Player.RosterYear });
    }
}
