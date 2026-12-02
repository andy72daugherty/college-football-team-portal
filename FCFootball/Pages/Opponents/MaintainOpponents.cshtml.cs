using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FCFootball.Models;

namespace FCFootball.Pages.Opponents;

public class MaintainOpponentsModel : PageModel
{
    public string MessageColor;
    public string Message;

    private readonly FCFootballContext FCFootballContext;
    public MaintainOpponentsModel(FCFootballContext SPC)
    {
        FCFootballContext = SPC;
    }

    public class Result
    {
        public int? OpponentID;
        public string? SchoolName;
        public string? Mascot;
        public string? City;
        public string? State;
        public string? Address;
        public string? Image;
        public string? Website;
    }

    private IQueryable<Result> ResultIQueryable;
    public IList<Result> ResultIList;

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

        // Define the database query.
        ResultIQueryable = (
            from o in FCFootballContext.Opponent
            orderby o.SchoolName
            select new Result
            {
                OpponentID = o.OpponentID,
                SchoolName = o.SchoolName,
                Mascot = o.Mascot,
                City = o.City,
                State = o.State,
                Address = o.Address,
                Image = o.Image,
                Website = o.Website
            });
        // Retrieve the rows for display.
        ResultIList = await ResultIQueryable.ToListAsync();
    }
}
