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
	public class BuhStorage : IBuhStorage
	{
		public BuhViewModel? Delete(BuhBindingModel model)
		{
			using var context = new GPHDatabase();
			var element = context.Buhs.FirstOrDefault(rec => rec.Id == model.Id);
			if (element != null)
			{
				context.Buhs.Remove(element);
				context.SaveChanges();
				return element.GetViewModel;
			}
			return null;
		}

		public BuhViewModel? GetElement(BuhSearchModel model)
		{
			if (string.IsNullOrEmpty(model.Login) &&
			   !model.Id.HasValue)
			{
				return null;
			}
			using var context = new GPHDatabase();
			return context.Buhs
			.FirstOrDefault(x => (!model.Id.HasValue || x.Id == model.Id) &&
								 (string.IsNullOrEmpty(model.Login) || x.Login == model.Login) &&
								 (string.IsNullOrEmpty(model.Password) || x.Password == model.Password))
			?.GetViewModel;
		}

		public List<BuhViewModel> GetFilteredList(BuhSearchModel model)
		{
			if (string.IsNullOrEmpty(model.Login) && string.IsNullOrEmpty(model.Password))
			{
				return new();
			}
			using var context = new GPHDatabase();
			return context.Buhs
			.Where(x => (string.IsNullOrEmpty(model.Login) || x.Login.Contains(model.Login)) &&
						 (string.IsNullOrEmpty(model.Password) || x.Login.Contains(model.Password)))
		   .Select(x => x.GetViewModel)
		   .ToList();
		}

		public List<BuhViewModel> GetFullList()
		{
			using var context = new GPHDatabase();
			return context.Buhs
			.Select(x => x.GetViewModel)
			.ToList();
		}

		public BuhViewModel? Insert(BuhBindingModel model)
		{
			var newBuh = Buh.Create(model);
			if (newBuh == null)
			{
				return null;
			}
			using var context = new GPHDatabase();
			context.Buhs.Add(newBuh);
			context.SaveChanges();
			return newBuh.GetViewModel;
		}

		public BuhViewModel? Update(BuhBindingModel model)
		{
			using var context = new GPHDatabase();
			var buh = context.Buhs.FirstOrDefault(x => x.Id == model.Id);
			if (buh == null)
			{
				return null;
			}
			buh.Update(model);
			context.SaveChanges();
			return buh.GetViewModel;
		}
	}
}
