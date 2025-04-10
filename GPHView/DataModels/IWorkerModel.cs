using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels
{
	public interface IWorkerModel : IId
	{
		string Name { get; }
		string Post { get; }
		string Rank { get; }
	}
}
