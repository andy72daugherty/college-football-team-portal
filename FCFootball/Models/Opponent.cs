using System.Collections.Generic;

namespace FCFootball.Models
{
	public partial class Opponent
	{
		public Opponent()
		{
			Game = new HashSet<Game>();
		}

		public int OpponentID { get; set; }
		public string? SchoolName { get; set; }
		public string? Mascot { get; set; }
		public string? City { get; set; }
		public string? State { get; set; }
		public string? Address { get; set; }
		public string? Image { get; set; }
		public string? Website { get; set; }

		public virtual ICollection<Game> Game { get; set; }
	}
}
