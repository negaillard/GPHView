using System.ComponentModel.DataAnnotations;

namespace GPHWeb.Models
{
	public class GphCreateModel
	{
		[Required]
		public int? FacId { get; set; }

		[Required]
		public int? KafId { get; set; }

		[Required]
		public int? NapId { get; set; }

		[Required]
		public int SubjectId { get; set; }

		[Required]
		public int WorkerId { get; set; }

		[Required]
		public List<int> GroupIds { get; set; } = new();

		[Required]
		[DataType(DataType.Date)]
		public DateTime DateStart { get; set; }

		[Required]
		[DataType(DataType.Date)]
		public DateTime DateFinish { get; set; }

		[Required]
		[Range(1, 1000)]
		public int Hours { get; set; }

		[Required]
		[Range(1, 100000)]
		public double SalaryPerHour { get; set; }


	}
}
