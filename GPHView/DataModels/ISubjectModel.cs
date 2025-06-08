using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels
{
	public interface ISubjectModel : IId
	{
		string Name { get; }
		int LecHours { get; }
		int LabHours { get; }
		int KonsHours { get; }
		int ExamHours { get; }
		int PractHours { get; }
		int ZachHours { get; }
		int NapId { get; }
	}
}
