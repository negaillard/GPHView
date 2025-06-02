using DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.SearchModels
{
	public class GphSearchModel
	{
		public int? SubjectId { get; set; }
		public int? WorkerId { get; set; }

		public DateTime? DateStart { get; set; }

		public DateTime? DateFinish { get; set; }

		public double? SalaryPerHour { get; set; }

		public bool? Status { get; set; }

		public int? Id { get; set; }
		public int? Hours { get; set; }

		/// <summary>
		/// Поиск по полному имени работника (фрагмент строки)
		/// </summary>
		public string? WorkerName { get; set; }
		public string? SubjectName {  get; set; }

		public string? GeneralQuery { get; set; } 
	}
}
