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
	public class KafStorage : IKafStorage
	{
		public KafViewModel? Delete(KafBindingModel model)
		{
			throw new NotImplementedException();
		}

		public KafViewModel? GetElement(KafSearchModel model)
		{
			throw new NotImplementedException();
		}

		public List<KafViewModel> GetFilteredList(KafSearchModel model)
		{
			throw new NotImplementedException();
		}

		public List<KafViewModel> GetFullList()
		{
			using var context = new FlowerShopDataBase();
			return context.Flowers
			 .Include(x => x.Components)
			.ThenInclude(x => x.Component)
			.ToList()
			.Select(x => x.GetViewModel)
			.ToList();
		}

		public KafViewModel? Insert(KafBindingModel model)
		{
			using var context = new GPHDatabase();
			var newKaf = Kaf.Create( model);
			if (newKaf == null)
			{
				return null;
			}
			context.Kafs.Add(newKaf);
			context.SaveChanges();
			return newKaf.GetViewModel;
		}

		public KafViewModel? Update(KafBindingModel model)
		{
			throw new NotImplementedException();
		}
	}
}
