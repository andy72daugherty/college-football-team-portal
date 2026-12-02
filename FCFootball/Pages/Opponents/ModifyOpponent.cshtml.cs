using FCFootball.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.IO;


namespace FCFootball.Pages.Opponents;

[BindProperties]
public class ModifyOpponentModel : PageModel
{

	public string MessageColor;
	public string Message;

	private readonly FCFootballContext FCFootballContext;
	private readonly IWebHostEnvironment IWebHostEnvironment;
	public ModifyOpponentModel(FCFootballContext SPC, IWebHostEnvironment IWHE)
	{
		FCFootballContext = SPC;
		IWebHostEnvironment = IWHE;
	}

	public FCFootball.Models.Opponent Opponent { get; set; }

	[NotMapped]
	public IFormFile OpponentImage { get; set; }
	public string OldOpponentImage { get; set; }


	public async Task<IActionResult> OnGetAsync(int intOpponentID)
	{

		// Set the message.
		MessageColor = "Green";
		Message = "Please modify the information below and click Modify Opponent.";

		Opponent = await FCFootballContext.Opponent.FindAsync(intOpponentID);
		OldOpponentImage = Opponent.Image;

		return Page();
	}

	public async Task<IActionResult> OnPostModifyAsync()
	{
		if (OpponentImage != null)
		{
			//MessageColor = "Green";

			string strImagesPath = Path.Combine(IWebHostEnvironment.WebRootPath, "images");
			string strFileName = Path.GetFileName(OpponentImage.FileName);
			string strFilePath = Path.Combine(strImagesPath, strFileName);
			using (var objFileStream = new FileStream(strFilePath, FileMode.Create))

			{
				OpponentImage.CopyTo(objFileStream);
			}
			Opponent.Image = strFileName; // Save file name to database
		}

		else
		{

			Opponent.Image = OldOpponentImage;

		}

		try
		{
			// Modify the row in the table.
			FCFootballContext.Opponent.Update(Opponent);
			await FCFootballContext.SaveChangesAsync();
			// Set the message.
			TempData["strMessageColor"] = "Green";
			TempData["strMessage"] = "The opponent was successfully modified.";
		}
		catch (DbUpdateException objDbUpdateException)
		{
			// A database exception occurred while saving to the
			// database.
			// Set the message.
			TempData["strMessageColor"] = "Red";
			TempData["strMessage"] = "The selected opponent was NOT modified because the information given was invalid. Please try again.";
			//TempData["strMessage"] = "Opponent was NOT modified. Please report this message to...: " + objDbUpdateException.InnerException.Message;
		}
		return Redirect("MaintainOpponents");

	}

}