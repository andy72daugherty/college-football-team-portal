using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using FCFootball.Models;
using System.ComponentModel.DataAnnotations;
using FCFootball.Services;

namespace FCFootball.Pages.Staff
{
	[BindProperties]
	public class RegisterStaffModel : PageModel
	{
		private readonly FCFootballContext FCFootballContext;
		private readonly IWebHostEnvironment IWebHostEnvironment;
		private readonly SmtpEmailService SmtpEmailService;

		public RegisterStaffModel(
			FCFootballContext SPC,
			IWebHostEnvironment IWHE,
			SmtpEmailService SES)
		{
			FCFootballContext = SPC;
			IWebHostEnvironment = IWHE;
			SmtpEmailService = SES;
		}

		public FCFootball.Models.Staff Staff { get; set; }
		public IFormFile? StaffImage { get; set; }
		public string? Message { get; set; }
		public string? MessageColor { get; set; }

		public async Task<IActionResult> OnPostAddAsync()
		{
			if (!ModelState.IsValid)
			{
				MessageColor = "red";
				Message = "Please correct the errors and try again.";
				return Page();
			}

			var hasher = new PasswordHasher<FCFootball.Models.Staff>();
			Staff.Password = hasher.HashPassword(Staff, Staff.Password);

			if (StaffImage != null)
			{
				var uploadsFolder = Path.Combine(IWebHostEnvironment.WebRootPath, "images");
				Directory.CreateDirectory(uploadsFolder);

				var fileName = Guid.NewGuid().ToString() + Path.GetExtension(StaffImage.FileName);
				var filePath = Path.Combine(uploadsFolder, fileName);

				using (var fileStream = new FileStream(filePath, FileMode.Create))
				{
					await StaffImage.CopyToAsync(fileStream);
				}

				Staff.Image = fileName;
			}

			Staff.IsApproved = false;

			FCFootballContext.Staff.Add(Staff);
			await FCFootballContext.SaveChangesAsync();

			// Build approval/rejection links
			string approveUrl = $"https://localhost:7272/Staff/ApproveStaff?staffId={Staff.StaffID}&action=approve";
			string rejectUrl = $"https://localhost:7272/Staff/ApproveStaff?staffId={Staff.StaffID}&action=reject";

			string emailBody = $"""
            A new staff account was requested:

            Name: {Staff.FirstName} {Staff.LastName}
            Email: {Staff.EmailAddress}
            Role: {Staff.Role}

            Approve: {approveUrl}
            Reject: {rejectUrl}
            """;

			await SmtpEmailService.SendEmailAsync(
				"andy72daugherty@gmail.com",
				"New Staff Account Request",
				emailBody
			);

			MessageColor = "green";
			Message = "Your request has been submitted. You’ll be notified if approved.";

			ModelState.Clear();
			Staff = new FCFootball.Models.Staff();
			return Page();
		}
	}
}
