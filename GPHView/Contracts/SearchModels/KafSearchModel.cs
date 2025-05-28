using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.SearchModels
{
	public class KafSearchModel
	{
		public string? Name { get; set; } 

		public int? FacId { get; set; }

		public int? Id { get; set; }

		public DateTime? DateFrom { get; set; }
		public DateTime? DateTo { get; set; }
	}
}
