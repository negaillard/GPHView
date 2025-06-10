namespace GPHWeb.Models
{
	public class WebMonthViewModel
	{
		public int Id { get; set; }
		public DateTime StartDate { get; set; }
		public DateTime EndDate { get; set; }
		public DateTime SignDate { get; set; }
		public int WorkedHours { get; set; } // редактируемое поле
	}
}
