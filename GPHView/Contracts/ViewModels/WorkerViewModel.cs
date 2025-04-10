using DataModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.ViewModels
{
	public class WorkerViewModel : IWorkerModel
	{
		[DisplayName("Имя работника")]
		public string Name { get; set; } = string.Empty;
		[DisplayName("Должность")]
		public string Post {get; set; } = string.Empty;
		[DisplayName("Звание")]
		public string Rank {get; set; } = string.Empty;

		public int Id {get; set; }
	}
}
