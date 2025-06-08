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
		[DisplayName("Часы лекций")]
		public int LecHours { get; set; }
		[DisplayName("Часы лабораторных")]
		public int LabHours { get; set; }
		[DisplayName("Часы консультаций")]
		public int KonsHours { get; set; }
		[DisplayName("Часы экзамена")]
		public int ExamHours { get; set; }
		[DisplayName("Часы практических")]
		public int PractHours { get; set; }
		[DisplayName("Часы зачетов")]
		public int ZachHours { get; set; }
	}
}
