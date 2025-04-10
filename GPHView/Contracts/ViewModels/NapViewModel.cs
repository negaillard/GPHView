using DataModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.ViewModels
{
	public class NapViewModel : INapModel
	{
		[DisplayName("Название направления")]
		public string Name { get; set; } = string.Empty;

		public int KafId {get; set; }

		public int Id {get; set; }
	}
}
