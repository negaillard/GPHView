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
		public int GphId => throw new NotImplementedException();

		public List<IMonthModel> Months => throw new NotImplementedException();

		public int Id => throw new NotImplementedException();
	}
}
