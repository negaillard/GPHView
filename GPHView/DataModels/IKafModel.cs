using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels
{
	public interface IKafModel : IId
	{
		string Name { get; }
		int FacId { get; }
	}
}
