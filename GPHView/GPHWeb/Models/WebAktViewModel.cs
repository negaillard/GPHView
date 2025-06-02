using Contracts.ViewModels;

namespace GPHWeb.Models
{
	public class WebAktViewModel
	{
		public int GphId { get; set; }
		public string WorkerName { get; set; }
		public DateTime DateStart { get; set; }
		public DateTime DateFinish { get; set; }

		public List<MonthViewModel> Months { get; set; } = new();
	}
}
