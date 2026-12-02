using FCFootball.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.IO;


namespace FCFootball.Pages.Opponents;

[BindProperties]
public class AddOpponentModel : PageModel
{

	public string MessageColor;
	public string Message;

	private readonly FCFootballContext FCFootballContext;
	private readonly IWebHostEnvironment IWebHostEnvironment;
	public AddOpponentModel(FCFootballContext SPC, IWebHostEnvironment IWHE)
	{
		FCFootballContext = SPC;
		IWebHostEnvironment = IWHE;
	}

	public FCFootball.Models.Opponent Opponent { get; set; }

	[NotMapped]
	public IFormFile OpponentImage { get; set; }


	public void OnGet()
	{

		MessageColor = "Green";
		Message = "Please fill out the information below and click Add Opponent.";

	}

	public async Task<IActionResult> OnPostAddAsync()
	{
		if (OpponentImage != null)
		{
			MessageColor = "Green";
			Message = "Image received: " + OpponentImage.FileName;

			string strImagesPath = Path.Combine(IWebHostEnvironment.WebRootPath, "images");
			string strFileName = Path.GetFileName(OpponentImage.FileName);
			string strFilePath = Path.Combine(strImagesPath, strFileName);
			using (var objFileStream = new FileStream(strFilePath, FileMode.Create))


			{
				OpponentImage.CopyTo(objFileStream);
			}
			Opponent.Image = strFileName; // Save file name to database
		}

		try
		{
			// Add the row to the table.
			FCFootballContext.Opponent.Add(Opponent);
			await FCFootballContext.SaveChangesAsync();
			// Set the message.
			TempData["strMessageColor"] = "Green";
			TempData["strMessage"] = "The " + Opponent.SchoolName + " " + Opponent.Mascot + "s were successfully added to the database.";
		}
		catch (DbUpdateException objDbUpdateException)
		{
			// A database exception occurred while saving to the
			// database.
			// Set the message.
			TempData["strMessageColor"] = "Red";
			TempData["strMessage"] = "The opponent was NOT added because the information given was invalid. Please try again.";
			//TempData["strMessage"] = "The opponent was NOT added. Please report this message to...: " + objDbUpdateException.InnerException.Message;
		}
		return Redirect("MaintainOpponents");

	}

}
