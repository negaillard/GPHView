using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels
{
	public interface IGphModel : IId
	{
		int SubjectId { get; }
		int WorkerId { get; }
		DateTime DateStart { get; }
		DateTime DateFinish { get; }
		double SalaryPerHour { get; }
		bool Status {  get; }
		int Hours { get; }
		//Dictionary<int, IGroupModel> GphGroups { get; }
	}
}
