using Contracts.SearchModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.BusinessLogicContracts
{
	public interface IReportLogic
	{
		public byte[] GenerateKafReport(FacSearchModel filter);
		public byte[] GenerateNapReport(KafSearchModel filter);
		public byte[] GenerateWorkerReport(WorkerReportSearchModel filter);
	}
}
