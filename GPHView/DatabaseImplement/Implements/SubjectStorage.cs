using Contracts.BindingModels;
using Contracts.SearchModels;
using Contracts.StorageContracts;
using Contracts.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseImplement.Implements
{
	public class SubjectStorage : ISubjectStorage
	{
		public SubjectViewModel? Delete(SubjectBindingModel model)
		{
			throw new NotImplementedException();
		}

		public SubjectViewModel? GetElement(SubjectSearchModel model)
		{
			throw new NotImplementedException();
		}

		public List<SubjectViewModel> GetFilteredList(SubjectSearchModel model)
		{
			throw new NotImplementedException();
		}

		public List<SubjectViewModel> GetFullList()
		{
			throw new NotImplementedException();
		}

		public SubjectViewModel? Insert(SubjectBindingModel model)
		{
			throw new NotImplementedException();
		}

		public SubjectViewModel? Update(SubjectBindingModel model)
		{
			throw new NotImplementedException();
		}
	}
}
