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
		int NapId { get; }
	}
}
