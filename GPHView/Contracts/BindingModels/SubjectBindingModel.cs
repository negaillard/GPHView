using DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.BindingModels
{
	public class SubjectBindingModel : ISubjectModel
	{
		public string Name {  get; set; } = string.Empty;

		public int NapId {get; set;}

		public int Id {get; set;}

		public int LecHours { get; set; }

		public int LabHours { get; set; }

		public int KonsHours { get; set; }

		public int ExamHours { get; set; }

		public int PractHours { get; set; }

		public int ZachHours { get; set; }
	}
}
