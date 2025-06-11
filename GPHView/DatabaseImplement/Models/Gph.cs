using Contracts.BindingModels;
using Contracts.ViewModels;
using DataModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseImplement.Models
{
	public class Gph : IGphModel
	{
		
		public int Id { get; private set; }
		[Required]
		public int SubjectId { get; private set; }
		public virtual Subject? Subject { get; private set; }
		[Required]
		public int WorkerId { get; private set; }
		public virtual Worker? Worker { get; private set; }
		[Required]
		public DateTime DateStart { get; private set; }
		[Required]
		public DateTime DateSign { get; private set; }
		[Required]
		public DateTime DateFinish { get; private set; }
		[Required]
		public double SalaryPerHour { get; private set; }
		[Required]
		public bool Status { get; private set; }
		[Required]
		public int LecHours { get; set; }

		[Required]
		public int LabHours { get; set; }

		[Required]
		public int KonsHours { get; set; }

		[Required]
		public int ExamHours { get; set; }

		[Required]
		public int PractHours { get; set; }

		[Required]
		public int ZachHours { get; set; }

		[ForeignKey("GphId")]
		public virtual List<GphGroup> GphGroups { get; set; } = new();

		public static Gph? Create(GphBindingModel model)
		{
			if (model == null)
			{
				return null;
			}
			return new Gph()
			{
				WorkerId = model.WorkerId,
				SubjectId = model.SubjectId,
				DateStart = model.DateStart,
				DateFinish = model.DateFinish,
				SalaryPerHour = model.SalaryPerHour,
				Status = model.Status,
				LecHours = model.LecHours,
				LabHours = model.LabHours,
				KonsHours = model.KonsHours,
				ExamHours = model.ExamHours,
				PractHours = model.PractHours,
				ZachHours = model.ZachHours,
				DateSign = model.DateSign,
			};
		}
		public static Gph Create(GphViewModel model)
		{
			return new Gph
			{
				Id = model.Id,
				WorkerId = model.WorkerId,
				SubjectId = model.SubjectId,
				DateStart = model.DateStart,
				DateFinish = model.DateFinish,
				SalaryPerHour = model.SalaryPerHour,
				Status = model.Status,
				LecHours = model.LecHours,
				LabHours = model.LabHours,
				KonsHours = model.KonsHours,
				ExamHours = model.ExamHours,
				PractHours = model.PractHours,
				ZachHours = model.ZachHours,
				DateSign = model.DateSign,
			};
		}
		public void Update(GphBindingModel model)
		{
			if (model == null)
			{
				return;
			}
			Status = model.Status;
		}
		public GphViewModel GetViewModel => new()
		{
			Id = Id,
			WorkerId = WorkerId,
			SubjectId = SubjectId,
			DateStart = DateStart,
			DateFinish = DateFinish,
			SalaryPerHour = SalaryPerHour,
			Status = Status,
			WorkerName = Worker?.Name,
			SubjectName = Subject?.Name,
			LecHours = LecHours,
			KonsHours = KonsHours,
			ExamHours = ExamHours,
			PractHours = PractHours,
			ZachHours = ZachHours,
			LabHours = LabHours,
			DateSign = DateSign,
			GroupNames = GphGroups?.Select(gg => gg.Group?.Name ?? "").ToList() ?? new List<string>()
		};
	}
}
