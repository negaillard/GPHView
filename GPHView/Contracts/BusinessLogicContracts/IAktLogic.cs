using Contracts.BindingModels;
using Contracts.SearchModels;
using Contracts.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.BusinessLogicContracts
{
	public interface IAktLogic
	{
		List<AktViewModel>? ReadList(AktSearchModel? model);
		AktViewModel? ReadElement(AktSearchModel model);
		bool Create(AktBindingModel model);
		//bool Update(AktBindingModel model);
		bool Delete(AktBindingModel model);
		AktPdfData GetAktContractData(int gphId);
	}
}
