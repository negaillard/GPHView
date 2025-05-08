using Contracts.BindingModels;
using Contracts.SearchModels;
using Contracts.StorageContracts;
using Contracts.ViewModels;
using DatabaseImplement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseImplement.Implements
{
	public class MonthStorage : IMonthStorage
	{
		public MonthViewModel? Delete(MonthBindingModel model)
		{
			using var context = new GPHDatabase();
			var element = context.Months.FirstOrDefault(rec => rec.Id == model.Id);
			if (element != null)
			{
				context.Months.Remove(element);
				context.SaveChanges();
				return element.GetViewModel;
			}
			return null;
		}

		public MonthViewModel? GetElement(MonthSearchModel model)
		{
			if (!model.Id.HasValue)
			{
				return null;
			}
			using var context = new GPHDatabase();
			return context.Months
				.FirstOrDefault(x =>
				(!!model.Id.HasValue && x.Id == model.Id) ||
				(model.Id.HasValue && x.Id == model.Id))
				?.GetViewModel;
		}
		// переделать с нейма на айди upd - переделал
		public List<MonthViewModel> GetFilteredList(MonthSearchModel model)
		{
			if (!model.Id.HasValue)
			{
				return new();
			}
			using var context = new GPHDatabase();
			return context.Months
				.Where(x => !model.AktId.HasValue || x.AktId == model.AktId)
				.Select(x => x.GetViewModel)
				.ToList();
		}
		// по сути тут тоже нет смысла для него
		public List<MonthViewModel> GetFullList()
		{
			using var context = new GPHDatabase();
			return context.Months
			.Select(x => x.GetViewModel)
			.ToList();
		}

		public MonthViewModel? Insert(MonthBindingModel model)
		{
			var newMonth = Month.Create(model);
			if (newMonth == null)
			{
				return null;
			}
			using var context = new GPHDatabase();
			context.Months.Add(newMonth);
			context.SaveChanges();
			return newMonth.GetViewModel;
		}

		public MonthViewModel? Update(MonthBindingModel model)
		{
			using var context = new GPHDatabase();
			var month = context.Months.FirstOrDefault(x => x.Id == model.Id);
			if (month == null)
			{
				return null;
			}
			month.Update(model);
			context.SaveChanges();
			return month.GetViewModel;
		}
	}
}
