using Contracts.BindingModels;
using Contracts.BusinessLogicContracts;
using Contracts.SearchModels;
using Contracts.StorageContracts;
using Contracts.ViewModels;
using DatabaseImplement.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseImplement.Implements
{
	public class AktStorage : IAktStorage
	{
		public AktViewModel? Delete(AktBindingModel model)
		{
			using var context = new GPHDatabase();

			var element = context.Akts.FirstOrDefault(rec => rec.Id == model.Id);
			if (element != null)
			{
				context.Akts.Remove(element);
				context.SaveChanges();
				return element.GetViewModel;
			}
			return null;
		}

		public AktViewModel? GetElement(AktSearchModel model)
		{
			if (!model.Id.HasValue && !model.GphId.HasValue)
				return null;

			using var context = new GPHDatabase();
			return context.Akts
				.Include(x => x.Months)
				.FirstOrDefault(x =>
					(!model.Id.HasValue || x.Id == model.Id) &&
					(!model.GphId.HasValue || x.GphId == model.GphId))
				?.GetViewModel;
		}

		public List<AktViewModel> GetFilteredList(AktSearchModel model)
		{
			if (model == null) return new();

			using var context = new GPHDatabase();
			var query = context.Akts
				.Include(x => x.Months)
				.AsQueryable();

			if (model.Id.HasValue)
				query = query.Where(x => x.Id == model.Id);

			if (model.GphId.HasValue)
				query = query.Where(x => x.GphId == model.GphId);

			return query.ToList()
				.Select(x => x.GetViewModel)
				.ToList();
		}

		public List<AktViewModel> GetFullList()
		{
			using var context = new GPHDatabase();
			return context.Akts
				.Include(x => x.Months)
				.ToList()
				.Select(x => x.GetViewModel)
				.ToList();
		}

		public AktViewModel? Insert(AktBindingModel model)
		{
			using var context = new GPHDatabase();
			var akt = Akt.Create(model);
			if (akt == null) return null;

			context.Akts.Add(akt);
			context.SaveChanges();
			return akt.GetViewModel;
		}

	}
}
