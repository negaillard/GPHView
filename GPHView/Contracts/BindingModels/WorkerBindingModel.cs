using DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.BindingModels
{
	public class WorkerBindingModel : IWorkerModel
	{
		public string Name { get; set; } = string.Empty;

		public string Post {get; set;} = string.Empty;

		public string Rank { get; set; } = string.Empty;

		public int Id {get; set;}
	}
}
