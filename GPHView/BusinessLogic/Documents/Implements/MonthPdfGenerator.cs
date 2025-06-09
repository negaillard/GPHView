using Contracts.BindingModels;
using MigraDoc.DocumentObjectModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Documents.Implements
{
	public class MonthPdfGenerator : DocumentGeneratorBase<MonthPdfData>
	{
		public override Document CreateDocument(MonthPdfData data)
		{
			throw new NotImplementedException();
		}
	}
}
