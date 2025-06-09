using Contracts.BindingModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MigraDoc.DocumentObjectModel;

namespace BusinessLogic.Documents.Implements
{
	public class AktPdfGenerator : DocumentGeneratorBase<AktPdfData>
	{
		public override Document CreateDocument(AktPdfData data)
		{
			var doc = new Document();
			var section = doc.AddSection();

			section.AddParagraph($"АКТ №{data.GphId} о выполненных работах").Format.Font.Bold = true;
			section.AddParagraph($"по договору №{data.GphId} от {data.DateStart:dd.MM.yyyy}");
			section.AddParagraph($"г. Ульяновск, {DateTime.Now:dd.MM.yyyy}");
			section.AddParagraph().AddLineBreak();

			section.AddParagraph($"Заказчик: Ульяновский Государственный Технический Университет");
			section.AddParagraph($"Исполнитель: {data.WorkerName}, {data.WorkerPost}, {data.WorkerRank}");

			section.AddParagraph($"Период: с {data.DateStart:dd.MM.yyyy} по {data.DateFinish:dd.MM.yyyy}");
			section.AddParagraph($"Общее количество часов: {data.Hours}");
			section.AddParagraph($"Ставка за час: {data.SalaryPerHour:F2} руб.");
			section.AddParagraph().AddLineBreak();

			section.AddParagraph("Таблица выполненных работ:").Format.Font.Bold = true;

			var table = section.AddTable();
			table.Borders.Width = 0.75;

			table.AddColumn("3cm"); // Дата начала
			table.AddColumn("3cm"); // Дата окончания
			table.AddColumn("3cm"); // Часы
			table.AddColumn("3cm"); // Зарплата

			var header = table.AddRow();
			header.Cells[0].AddParagraph("Начало месяца");
			header.Cells[1].AddParagraph("Конец месяца");
			header.Cells[2].AddParagraph("Часы");
			header.Cells[3].AddParagraph("Зарплата");

			foreach (var month in data.Months)
			{
				var row = table.AddRow();
				row.Cells[0].AddParagraph(month.dateStart.ToString("dd.MM.yyyy"));
				row.Cells[1].AddParagraph(month.dateFinish.ToString("dd.MM.yyyy"));
				row.Cells[2].AddParagraph(month.LecHours.ToString());
				row.Cells[3].AddParagraph($"{month.SalaryPerMonth:F2}");
			}

			section.AddParagraph().AddLineBreak();
			section.AddParagraph("Подписи сторон:").Format.Font.Bold = true;
			section.AddParagraph("Заказчик: __________________");
			section.AddParagraph("Исполнитель: __________________");

			return doc;
		}
	}
}
