using BusinessLogic.Reports.Implements;
using Contracts.BusinessLogicContracts;
using Contracts.SearchModels;
using Contracts.StorageContracts;
using MigraDoc.DocumentObjectModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
	public class ReportLogic : IReportLogic
	{
		private readonly KafReportGenerator _kafReportGenerator;
		private readonly NapReportGenerator _napReportGenerator;
		private readonly WorkerReportGenerator _workerReportGenerator;

		public ReportLogic(KafReportGenerator kafReportGenerator, NapReportGenerator napReportGenerator, WorkerReportGenerator workerReportGenerator)
		{
			_kafReportGenerator = kafReportGenerator;
			_napReportGenerator = napReportGenerator;
			_workerReportGenerator = workerReportGenerator;
		}

		public byte[] GenerateKafReport(FacSearchModel filter)
		{
			return _kafReportGenerator.GenerateBytes(filter);
		}
		// поменять принимаемое значениие
		public byte[] GenerateNapReport(KafSearchModel filter)
		{
			return _napReportGenerator.GenerateBytes(filter);
		}

		public byte[] GenerateWorkerReport(WorkerReportSearchModel filter)
		{
			return _workerReportGenerator.GenerateBytes(filter);
		}
	}
}
