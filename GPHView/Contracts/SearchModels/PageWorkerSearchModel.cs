using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.SearchModels
{
	public class PageWorkerSearchModel
	{
		public string? Query { get; set; } // имя, фио, и т.п.
		public int Page { get; set; } = 1;
		public int PageSize { get; set; } = 20;
	}
}
