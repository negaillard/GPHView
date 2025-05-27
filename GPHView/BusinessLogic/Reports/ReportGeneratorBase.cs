using MigraDoc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MigraDoc.DocumentObjectModel;

namespace BusinessLogic.Reports
{
	public abstract class ReportGeneratorBase<TFilter>
	{
		public abstract string Title { get; }

		protected abstract List<(string[] Columns, string[] Values)> CollectData(TFilter filter);

		public Document CreateReport(TFilter filter)
		{
			var document = new Document();
			var section = document.AddSection();
			section.AddParagraph(Title).Format.Font.Bold = true;

			var data = CollectData(filter);

			if (data.Count == 0)
			{
				section.AddParagraph("Нет данных для отображения.");
				return document;
			}

			var columnCount = data[0].Columns.Length;
			var table = section.AddTable();
			table.Borders.Width = 0.75;

			for (int i = 0; i < columnCount; i++)
				table.AddColumn("5cm");

			// Header
			var header = table.AddRow();
			for (int i = 0; i < columnCount; i++)
				header.Cells[i].AddParagraph(data[0].Columns[i]);

			// Rows
			foreach (var (_, values) in data)
			{
				var row = table.AddRow();
				for (int i = 0; i < columnCount; i++)
					row.Cells[i].AddParagraph(values[i]);
			}

			return document;
		}

		public byte[] GenerateBytes(TFilter data)
		{
			var document = CreateReport(data);
			var renderer = new PdfDocumentRenderer(true)
			{
				Document = document
			};
			renderer.RenderDocument();

			using var stream = new MemoryStream();
			renderer.PdfDocument.Save(stream, false);
			return stream.ToArray();
		}
	}
}
