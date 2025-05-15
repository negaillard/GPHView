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
		public int Id {  get; private set; }
		[Required]
		public int Number { get; private set; }
		[Required]
		public int HoursNum { get; private set; }
		[Required]
		public double SalaryPerMonth { get; private set; }
		[Required]
		public double SalaryPerHour { get; private set; }
		[Required]
		public int AktId {get; private set; }
		public virtual Akt Akt { get; private set; } = new Akt();

		public static Month? Create(MonthBindingModel model)
		{
			if (model == null)
			{
				return null;
			}
			return new Month()
			{
				Id = model.Id,
				Number = model.Number,
				HoursNum = model.HoursNum,
				SalaryPerHour = model.SalaryPerHour,
				SalaryPerMonth = model.SalaryPerMonth,
				AktId = model.AktId
			};
		}
		public static Month Create(MonthViewModel model)
		{
			return new Month
			{
				Id = model.Id,
				Number = model.Number,
				HoursNum = model.HoursNum,
				SalaryPerHour = model.SalaryPerHour,
				SalaryPerMonth = model.SalaryPerMonth,
				AktId = model.AktId
			};
		}
		public void Update(MonthBindingModel model)
		{
			if (model == null)
			{
				return;
			}
			HoursNum = model.HoursNum;
			SalaryPerHour = model.SalaryPerHour;
		}
		public MonthViewModel GetViewModel => new()
		{
			Id = Id,
			Number = Number,
			HoursNum = HoursNum,
			SalaryPerHour = SalaryPerHour,
			SalaryPerMonth = SalaryPerMonth,
			AktId = AktId
		};
	}
}
