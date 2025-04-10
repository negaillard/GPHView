using DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.BindingModels
{
	public class KafBindingModel : IKafModel
	{
		public string Name { get; set; } = string.Empty;

		public int FacId {get; set; }

		public int Id {get; set; }
	}
}
