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
	public class NapStorage : INapStorage
	{
		public NapViewModel? Delete(NapBindingModel model)
		{
			using var context = new GPHDatabase();
			var element = context.Naps.FirstOrDefault(rec => rec.Id == model.Id);
			if (element != null)
			{
				context.Naps.Remove(element);
				context.SaveChanges();
				return element.GetViewModel;
			}
			return null;
		}

		public NapViewModel? GetElement(NapSearchModel model)
		{
			if (string.IsNullOrEmpty(model.Name) && !model.Id.HasValue)
			{
				return null;
			}
			using var context = new GPHDatabase();
			return context.Naps
			.FirstOrDefault(x =>
			(!string.IsNullOrEmpty(model.Name) && x.Name == model.Name) ||
			(model.Id.HasValue && x.Id == model.Id))
			?.GetViewModel;
		}

		public List<NapViewModel> GetFilteredList(NapSearchModel model)
		{
			if (string.IsNullOrEmpty(model.Name))
			{
				return new();
			}
			using var context = new GPHDatabase();
			return context.Naps
			.Where(x => x.Name.Contains(model.Name))
			.Where(x => !model.KafId.HasValue || x.KafId == model.KafId)
			.Select(x => x.GetViewModel)
			.ToList();
		}

		public List<NapViewModel> GetFullList()
		{
			using var context = new GPHDatabase();
			return context.Naps
			.Select(x => x.GetViewModel)
			.ToList();
		}

		public NapViewModel? Insert(NapBindingModel model)
		{
			using var context = new GPHDatabase();
			var newNap = Nap.Create(model);
			if (newNap == null)
			{
				return null;
			}
			context.Naps.Add(newNap);
			context.SaveChanges();
			return newNap.GetViewModel;
		}

		public NapViewModel? Update(NapBindingModel model)
		{
			using var context = new GPHDatabase();
			var nap = context.Naps.FirstOrDefault(x => x.Id == model.Id);
			if (nap == null)
			{
				return null;
			}
			nap.Update(model);
			context.SaveChanges();
			return nap.GetViewModel;
		}
	}
}
