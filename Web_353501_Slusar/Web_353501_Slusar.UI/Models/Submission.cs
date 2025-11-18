using System;

namespace Web_353501_Slusar.UI.Models
{
	public class Submission
	{
		public int Id { get; set; }
		public int LabNumber { get; set; }
		public bool Checkbox1 { get; set; }
		public bool Checkbox2 { get; set; }
		public int? Radio { get; set; }
		public string Login { get; set; } = string.Empty;
		public string Password { get; set; } = string.Empty;
		public string? SelectValue { get; set; }
		public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
	}
}
