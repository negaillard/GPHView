using MigraDoc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MigraDoc.DocumentObjectModel;

namespace BusinessLogic.Documents
{
	public abstract class DocumentGeneratorBase<T>
	{
		public abstract Document CreateDocument(T data);

		public void SavePdf(T data, string filePath)
		{
			// вот здесь получаем null
			var document = CreateDocument(data);
			var renderer = new PdfDocumentRenderer(true)
			{
				Document = document
			};
			renderer.RenderDocument();
			renderer.PdfDocument.Save(filePath);
		}
	}

}
