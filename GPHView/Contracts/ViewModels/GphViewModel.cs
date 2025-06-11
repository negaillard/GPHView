using DataModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.ViewModels
{
	public class GphViewModel : IGphModel
	{
		public int SubjectId {get; set;}
		public int WorkerId	{get; set;}
		[DisplayName("Дата начала договора")]
		public DateTime DateStart {get; set;}
		[DisplayName("Дата завершения договора")]
		public DateTime DateFinish {get; set;}
		[DisplayName("Зарплата в час")]
		public double SalaryPerHour {get; set;}
		[DisplayName("Статус договора")]
		public bool Status { get; set;}

		[DisplayName("Номер договора")]
		public int Id {get; set;}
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

		public List<string> GroupNames { get; set; } = new();
		public string WorkerName { get; set; } = string.Empty;
		public string SubjectName { get; set; } = string.Empty;

		[DisplayName("Группы")]
		public string GroupNamesDisplay => string.Join(", ", GroupNames);
		[DisplayName("Дата подписания")]
		public DateTime DateSign { get; set; }
	}
}
