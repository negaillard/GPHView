using DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.BindingModels
{
	public class AktBindingModel : IAktModel
	{
		public int GphId { get; set; }
		//public List<IMonthModel> Months { get; set; } = new();

		public int Id {get; set; }
	}
}
