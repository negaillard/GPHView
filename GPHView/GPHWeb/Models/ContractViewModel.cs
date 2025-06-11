namespace GPHWeb.Models
{
	public class ContractViewModel
	{
		public int Id { get; set; }

		public string FacName { get; set; }

		public string KafName { get; set; }

		public string NapName { get; set; }

		public int SubjectId { get; set; }
		public string SubjectName { get; set; }

		public int WorkerId { get; set; }
		public string WorkerName { get; set; }

		public List<string> GroupNames { get; set; } = new();
		public string GroupNamesDisplay => string.Join(", ", GroupNames);
		public DateTime DateStart { get; set; }
		public DateTime DateFinish { get; set; }
		public DateTime DateSign { get; set; }

		public int Hours { get; set; }

		public double SalaryPerHour { get; set; }

		public bool Status { get; set; } // nullable статус
	}
}
