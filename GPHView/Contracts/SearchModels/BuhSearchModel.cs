using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.SearchModels
{
	public class BuhSearchModel
	{
		public int? Id { get; set; }
		public string? Login { get; set; }
		public string? Password { get; set; }

		public bool? isAdmin { get; set; }
	}
}
