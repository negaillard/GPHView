using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels
{
	public interface IMonthModel : IId
	{
		DateTime dateStart { get; }
		DateTime dateFinish { get; }
		int LecHours { get; }
		int LabHours { get; }
		int KonsHours { get; }
		int ExamHours { get; }
		int PractHours { get; }
		int ZachHours { get; }
		double SalaryPerMonth { get; }
		int AktId { get; }
		bool IsSigned {  get; }
		DateTime? dateSign { get; }
	}
}
