using Contracts.BindingModels;
using Contracts.SearchModels;
using Contracts.StorageContracts;
using Contracts.ViewModels;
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
			throw new NotImplementedException();
		}

		public NapViewModel? GetElement(NapSearchModel model)
		{
			throw new NotImplementedException();
		}

		public List<NapViewModel> GetFilteredList(NapSearchModel model)
		{
			throw new NotImplementedException();
		}

		public List<NapViewModel> GetFullList()
		{
			throw new NotImplementedException();
		}

		public NapViewModel? Insert(NapBindingModel model)
		{
			using var context = new GPHDatabase();
			var newVisit = Nap.Create(context, model);
			if (newVisit == null)
			{
				return null;
			}
			context.Visits.Add(newVisit);
			context.SaveChanges();
			return newVisit.GetViewModel;
		}

		public NapViewModel? Update(NapBindingModel model)
		{
			throw new NotImplementedException();
		}
	}
}
