using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using System.Diagnostics;
using Contracts.BindingModels;

namespace BusinessLogic.Documents.Implements
{
	public class GphContractPdfGenerator : DocumentGeneratorBase<GphContractData>
	{
		public override Document CreateDocument(GphContractData data)
		{
			var doc = new Document();
			var section = doc.AddSection();

			section.AddParagraph($"ДОГОВОР №{data.GphId}")
				   .Format.Font.Bold = true;
			section.AddParagraph("возмездного оказания услуг (ГПХ)");
			section.AddParagraph("г. Ульяновск");
			section.AddParagraph(data.DateStart.ToString("dd.MM.yyyy"));
			section.AddParagraph().AddLineBreak();

			section.AddParagraph("1. Общие положения").Format.Font.Bold = true;
			section.AddParagraph($"УлГТУ, именуемый в дальнейшем \"Заказчик\"... и {data.WorkerName}, {data.WorkerPost}, {data.WorkerRank}, именуемый \"Исполнитель\"...");

			section.AddParagraph("2. Предмет договора").Format.Font.Bold = true;
			section.AddParagraph($"Исполнитель оказывает услуги по преподаванию дисциплины {data.SubjectName} в группах: {string.Join(", ", data.GroupNames)}");
			section.AddParagraph($"Срок: с {data.DateStart:dd.MM.yyyy} по {data.DateFinish:dd.MM.yyyy}, {data.Hours} ч. по ставке {data.SalaryPerHour:F2} руб./ч");

			section.AddParagraph("3. Обязанности сторон").Format.Font.Bold = true;
			section.AddParagraph("3.1. Заказчик обязуется...\n3.2. Исполнитель обязуется...");

			section.AddParagraph("4. Порядок расчетов").Format.Font.Bold = true;
			section.AddParagraph("Оплата по акту, по формуле: Зарплата = часы * ставка");

			section.AddParagraph("5. Реквизиты сторон").Format.Font.Bold = true;

			var table = section.AddTable();
			table.Borders.Width = 0.75;
			table.AddColumn("7cm");
			table.AddColumn("7cm");
			var row = table.AddRow();
			row.Cells[0].AddParagraph("Исполнитель:");
			row.Cells[1].AddParagraph("Заказчик:");

			row = table.AddRow();
			row.Cells[0].AddParagraph($"ФИО: {data.WorkerName}\nЗвание: {data.WorkerRank}\nДолжность: {data.WorkerPost}\nИНН: {data.Inn}\nПаспорт: {data.PassportSeries} {data.PassportNumber}, выдан {data.PassportIssuedBy} {data.PassportIssueDate:dd.MM.yyyy}\nБанк: {data.BankName}\nБИК: {data.BankBik}\nСчёт: {data.BankAccountNumber}\nКорр. счёт: {data.BankCorrAccount}");
			row.Cells[1].AddParagraph("УлГТУ\nИНН: 123456789012\nКПП: 123456789\nр/с: 12345678900987654321\nБанк: СберБанк\nБИК: 987654321");

			section.AddParagraph("6. Подписи сторон").Format.Font.Bold = true;
			section.AddParagraph("Заказчик: __________________");
			section.AddParagraph("Исполнитель: __________________");

			return doc;
		}
	}

}
