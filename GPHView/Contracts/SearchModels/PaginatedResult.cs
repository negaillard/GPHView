using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.SearchModels
{
	public class PaginatedResult<T>
	{
		public List<T> Items { get; set; } = new();
		public int TotalPages { get; set; }
		public int Page { get; set; }
	}
}
