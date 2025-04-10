using DataModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.ViewModels
{
	public class SubjectViewModel : ISubjectModel
	{
		[DisplayName("Название предмета")]
		public string Name { get; set; } = string.Empty;

		public int NapId {get; set; }

		public int Id {get; set; }
	}
}
