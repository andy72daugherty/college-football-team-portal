using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FCFootball.Models;

namespace FCFootball.Pages.Games;

[BindProperties]
public class ModifyGameModel : PageModel
{
    public string MessageColor;
    public string Message;

    private readonly FCFootballContext FCFootballContext;
    public ModifyGameModel(FCFootballContext SPC)
    {
        FCFootballContext = SPC;
    }

    public Game Game { get; set; }

    public List<SelectListItem> OpponentList { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int intGameID)
    {
        // Set the message.
        MessageColor = "Green";
        Message = "Please modify the information below and click Modify Game.";

        Game = await FCFootballContext.Game.FindAsync(intGameID);

        // Populate dropdown list
        OpponentList = await FCFootballContext.Opponent
            .OrderBy(o => o.SchoolName)
            .Select(o => new SelectListItem
            {
                Value = o.OpponentID.ToString(),
                Text = o.SchoolName + " " + o.Mascot
            }).ToListAsync();

        return Page();
    }

    public async Task<IActionResult> OnPostModifyAsync()
    {
        // Repopulate dropdown in case of redisplay after error
        OpponentList = await FCFootballContext.Opponent
            .OrderBy(o => o.SchoolName)
            .Select(o => new SelectListItem
            {
                Value = o.OpponentID.ToString(),
                Text = o.SchoolName + " " + o.Mascot
            }).ToListAsync();

        try
        {
            // Modify the row in the table.
            FCFootballContext.Game.Update(Game);
            await FCFootballContext.SaveChangesAsync();

            // Set the message.
            TempData["strMessageColor"] = "Green";
            TempData["strMessage"] = "Game was successfully modified.";
        }
        catch (DbUpdateException)
        {
            TempData["strMessageColor"] = "Red";
            TempData["strMessage"] = "The selected game was NOT modified because the information given was invalid. Please try again.";
        }

        return Redirect("MaintainGames");
    }
}
