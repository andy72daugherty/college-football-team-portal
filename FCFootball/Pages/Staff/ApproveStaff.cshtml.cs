using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FCFootball.Models;

namespace FCFootball.Pages.Staff
{
	public class ApproveStaffModel : PageModel
	{
		private readonly FCFootballContext FCFootballContext;

		public ApproveStaffModel(FCFootballContext context)
		{
			FCFootballContext = context;
		}

		public string? Message { get; set; }

		public async Task<IActionResult> OnGetAsync(int staffId, string action)
		{
			var staff = await FCFootballContext.Staff.FindAsync(staffId);
			if (staff == null)
			{
				Message = "Staff member not found.";
				return Page();
			}

			if (action == "approve")
			{
				staff.IsApproved = true;
				await FCFootballContext.SaveChangesAsync();
				Message = "Staff member approved successfully.";
			}
			else if (action == "reject")
			{
				FCFootballContext.Staff.Remove(staff);
				await FCFootballContext.SaveChangesAsync();
				Message = "Staff member rejected and removed.";
			}
			else
			{
				Message = "Invalid action.";
			}

			return Page();
		}
	}
}
