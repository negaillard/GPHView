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
		public DateTime dateStart { get; private set; }
		[Required]
		public DateTime dateFinish { get; private set; }
		[Required]
		public int HoursNum { get; private set; }
		[Required]
		public double SalaryPerMonth { get; private set; }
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
				HoursNum = model.HoursNum,
				SalaryPerMonth = model.SalaryPerMonth,
				AktId = model.AktId
			};
		}
		public static Month Create(MonthViewModel model)
		{
			return new Month
			{
				Id = model.Id,
				HoursNum = model.HoursNum,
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
		}
		public MonthViewModel GetViewModel => new()
		{
			Id = Id,
			HoursNum = HoursNum,
			SalaryPerMonth = SalaryPerMonth,
			AktId = AktId,
			dateStart = dateStart,
			dateFinish = dateFinish,
		};
		
	}
}
