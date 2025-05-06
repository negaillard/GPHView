using Contracts.BindingModels;
using Contracts.SearchModels;
using Contracts.StorageContracts;
using Contracts.ViewModels;
using DatabaseImplement.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseImplement.Implements
{
	public class FacStorage : IFacStorage
	{
		public FacViewModel? Delete(FacBindingModel model)
		{
			using var context = new GPHDatabase();
			var element = context.Facs.FirstOrDefault(rec => rec.Id == model.Id);
			if (element != null)
			{
				context.Facs.Remove(element);
				context.SaveChanges();
				return element.GetViewModel;
			}
			return null;
		}

		public FacViewModel? GetElement(FacSearchModel model)
		{
			if (string.IsNullOrEmpty(model.Name) && !model.Id.HasValue)
			{
				return null;
			}
			using var context = new GPHDatabase();
			return context.Facs
			.FirstOrDefault(x =>
			(!string.IsNullOrEmpty(model.Name) && x.Name ==model.Name) ||
			(model.Id.HasValue && x.Id == model.Id))
			?.GetViewModel;
		}

		public List<FacViewModel> GetFilteredList(FacSearchModel model)
		{
			if (string.IsNullOrEmpty(model.Name))
			{
				return new();
			}
			using var context = new GPHDatabase();
			return context.Facs
			.Where(x => x.Name.Contains(model.Name))
		   .Select(x => x.GetViewModel)
		   .ToList();
		}

		public List<FacViewModel> GetFullList()
		{
			using var context = new GPHDatabase();
			return context.Facs
			.Select(x => x.GetViewModel)
			.ToList();
		}

		public FacViewModel? Insert(FacBindingModel model)
		{
			var newFac = Fac.Create(model);
			if (newFac == null)
			{
				return null;
			}
			using var context = new GPHDatabase();
			context.Facs.Add(newFac);
			context.SaveChanges();
			return newFac.GetViewModel;
		}

		public FacViewModel? Update(FacBindingModel model)
		{
			using var context = new GPHDatabase();
			var fac = context.Facs.FirstOrDefault(x => x.Id == model.Id);
			if (fac == null)
			{
				return null;
			}
			fac.Update(model);
			context.SaveChanges();
			return fac.GetViewModel;
		}
	}
}
