using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using FCFootball.Models;

namespace FCFootball.Pages.Opponents;

public class DeleteOpponentModel : PageModel
{

	private readonly FCFootballContext FCFootballContext;
	public DeleteOpponentModel(FCFootballContext SPC)
	{
		FCFootballContext = SPC;
	}

	private Opponent Opponent { get; set; }

	public async Task<IActionResult> OnGetAsync(int intOpponentID)
	{

		// Look up the row in the table to see if it still exists.
		Opponent = await FCFootballContext.Opponent.FindAsync(intOpponentID);
		if (Opponent != null)
		{
			try
			{
				// Delete the row from the table.
				FCFootballContext.Opponent.Remove(Opponent);
				await FCFootballContext.SaveChangesAsync();
				// Set the message.
				TempData["strMessageColor"] = "Green";
				TempData["strMessage"] = "The " + Opponent.SchoolName + " " + Opponent.Mascot + "s were successfully removed from the database.";
			}
			catch (DbUpdateException objDbUpdateException)
			{
				// A database exception occurred.
				SqlException objSqlException = objDbUpdateException.InnerException as SqlException;
				if (objSqlException.Number == 547)
				{
					// A foreign key constraint database exception
					// occurred.
					// Set the message.
					TempData["strMessageColor"] = "Red";
					TempData["strMessage"] = "The " + Opponent.SchoolName + " " + Opponent.Mascot + "s were NOT deleted because this opponent is associated with one or more other objects. To delete this opponent, you must first delete the associated objects.";
				}
				else
				{
					// A database exception occurred while saving to
					// the database.
					// Set the message.
					TempData["strMessageColor"] = "Red";
					TempData["strMessage"] = "The " + Opponent.SchoolName + " " + Opponent.Mascot + "s were NOT deleted. Please report this message to...: " + objDbUpdateException.InnerException.Message;
				}
			}
		}
		else
		{
			// Even though someone else deleted the item first, still
			// inform the user that the item was deleted successfully.
			// Set the message.
			TempData["strMessageColor"] = "Green";
			TempData["strMessage"] = "The opponent was successfully removed from the database.";
		}
		return Redirect("MaintainOpponents");

	}

}
