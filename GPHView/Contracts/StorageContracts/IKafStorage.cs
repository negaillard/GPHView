using Contracts.BindingModels;
using Contracts.SearchModels;
using Contracts.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.StorageContracts
{
	public interface IKafStorage
	{
		List<KafViewModel> GetFullList();
		List<KafViewModel> GetFilteredList(KafSearchModel model);
		KafViewModel? GetElement(KafSearchModel model);
		KafViewModel? Insert(KafBindingModel model);
		KafViewModel? Update(KafBindingModel model);
		KafViewModel? Delete(KafBindingModel model);
		KafViewModel? GetBySubjectId(int subjectId);
	}
}
