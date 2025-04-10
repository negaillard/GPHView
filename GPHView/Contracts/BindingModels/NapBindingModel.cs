using DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.BindingModels
{
	public class NapBindingModel : INapModel
	{
		public string Name { get; set; } = string.Empty;

		public int KafId {get; set;}

		public int Id { get; set;}
	}
}
