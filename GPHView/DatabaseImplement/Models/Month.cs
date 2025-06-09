using Contracts.BindingModels;
using Contracts.ViewModels;
using DataModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DatabaseImplement.Models
{
	public class Month : IMonthModel
	{
		public int Id {  get; set; }
		[Required]
		public DateTime dateStart { get; set; }
		[Required]
		public DateTime dateFinish { get; set; }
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

		[Required]
		public bool IsSigned { get; set; }

		[Required]
		public DateTime? dateSign { get; set; }

		[Required]
		public double SalaryPerMonth { get; set; }

		[Required]
		public int AktId {get; set; }
		public virtual Akt Akt { get; set; } 

		public static Month? Create(MonthBindingModel model)
		{
			if (model == null)
			{
				return null;
			}
			return new Month()
			{
				Id = model.Id,
				LecHours = model.LecHours,
				LabHours = model.LabHours,
				KonsHours = model.KonsHours,
				ExamHours = model.ExamHours,
				PractHours = model.PractHours,
				ZachHours = model.ZachHours,
				SalaryPerMonth = model.SalaryPerMonth,
				AktId = model.AktId,
				dateStart = model.dateStart,
				dateFinish = model.dateFinish,
				IsSigned = model.IsSigned,
				dateSign = model.dateSign,
			};
		}
		public static Month Create(MonthViewModel model)
		{
			return new Month
			{
				Id = model.Id,
				LecHours = model.LecHours,
				LabHours = model.LabHours,
				KonsHours = model.KonsHours,
				ExamHours = model.ExamHours,
				PractHours = model.PractHours,
				ZachHours = model.ZachHours,
				SalaryPerMonth = model.SalaryPerMonth,
				AktId = model.AktId,
				dateStart = model.dateStart,
				dateFinish = model.dateFinish,
				IsSigned = model.IsSigned,
				dateSign = model.dateSign,
			};
		}
		public void Update(MonthBindingModel model)
		{
			if (model == null)
			{
				return;
			}
			LecHours = model.LecHours;
			LabHours = model.LabHours;
			KonsHours = model.KonsHours;
			ExamHours = model.ExamHours;
			PractHours = model.PractHours;
			ZachHours = model.ZachHours;
			SalaryPerMonth = model.SalaryPerMonth;
			IsSigned = model.IsSigned;
			dateSign = model.dateSign;
		}
		public MonthViewModel GetViewModel => new()
		{
			Id = Id,
			LecHours = LecHours,
			KonsHours = KonsHours,
			ExamHours = ExamHours,
			PractHours = PractHours,
			ZachHours = ZachHours,
			LabHours = LabHours,
			SalaryPerMonth = SalaryPerMonth,
			AktId = AktId,
			dateStart = dateStart,
			dateFinish = dateFinish,
			IsSigned = IsSigned,
			dateSign = dateSign,
		};
		
	}
}
