using Contracts.SearchModels;
using MigraDoc.DocumentObjectModel;
using MigraDoc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

			if (filter is FacSearchModel fac && fac.DateFrom.HasValue && fac.DateTo.HasValue )
			{
				section.AddParagraph($"Период: с {fac.DateFrom:dd.MM.yyyy} по {fac.DateTo:dd.MM.yyyy}");
				section.AddParagraph($"Факультет: {fac.Name}");
			}
			else if (filter is KafSearchModel kaf && kaf.DateFrom.HasValue && kaf.DateTo.HasValue)
			{
				section.AddParagraph($"Период: с {kaf.DateFrom:dd.MM.yyyy} по {kaf.DateTo:dd.MM.yyyy}");
				section.AddParagraph($"Кафедра: {kaf.Name}");
			}
			else if (filter is WorkerReportSearchModel worker && worker.StartDate.HasValue && worker.EndDate.HasValue)
			{
				section.AddParagraph($"Период: с {worker.StartDate:dd.MM.yyyy} по {worker.EndDate:dd.MM.yyyy}");
				section.AddParagraph($"Работник: {worker.WorkerName}");
			}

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
				table.AddColumn("4cm");

			// Header
			var header = table.AddRow();
			for (int i = 0; i < columnCount; i++)
				header.Cells[i].AddParagraph(data[0].Columns[i]);

			// Rows
			foreach (var (_, values) in data)
			{
				if (values.Length != columnCount)
					continue; // пропускаем строки с другим числом ячеек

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
