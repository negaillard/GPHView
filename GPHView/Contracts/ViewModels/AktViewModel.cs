using DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.ViewModels
{
	public class AktViewModel : IAktModel
	{
		public int GphId {  get; set; }
		public int Id {get; set; }
		public List<MonthViewModel> Months { get; set; } = new();
	}
}
