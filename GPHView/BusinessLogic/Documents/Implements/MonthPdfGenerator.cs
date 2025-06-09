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
			var doc = new Document();
			var section = doc.AddSection();

			// Заголовок акта
			section.AddParagraph($"АКТ ВЫПОЛНЕННЫХ УСЛУГ №{data.MonthId}").Format.Font.Bold = true;
			section.AddParagraph("г. Ульяновск");
			section.AddParagraph($"«{data.dateSign:dd}» {data.dateSign:MMMM} {data.dateSign:yyyy} г.");
			section.AddParagraph().AddLineBreak();

			// Основной текст
			section.AddParagraph($"к договору на оказание преподавательских услуг №{data.GphId} от «{data.gphDateStart:dd}» {data.gphDateStart:MMMM} {data.gphDateStart:yyyy} г. между федеральным государственным бюджетным образовательным учреждением высшего профессионального образования «Ульяновский государственный технический университет» (сокращенные наименования — Ульяновский государственный технический университет, УлГТУ), именуемым в дальнейшем «Университет», в лице проректора по учебной работе Сурковой Елены Викторовны, действующего на основании доверенности №44 от 01.04.2015, с одной стороны, и")
				.AddFormattedText($" {data.WorkerName}", TextFormat.Bold)
				.AddText(", именуемым(ой) в дальнейшем «Исполнитель», с другой стороны.");

			section.AddParagraph().AddLineBreak();

			section.AddParagraph($"Услуги по вышеуказанному договору оказаны Исполнителем в соответствии с этапом №1 Приложения №1 к настоящему договору в срок с {data.dateStart:dd.MM.yyyy} по {data.dateFinish:dd.MM.yyyy} в полном объеме, надлежащего качества и подлежат оплате в сумме {data.SalaryPerMonth:F2} рублей.");
			section.AddParagraph().AddLineBreak();

			// Подписи
			section.AddParagraph("  _________________ / Е.В.Суркова                                      ______________ /");
			section.AddParagraph("        Университет                                                                                           Исполнитель");
			section.AddParagraph().AddLineBreak();

			section.AddParagraph("Согласовано:").Format.Font.Bold = true;
			section.AddParagraph("Начальник Учебного управления ___________________________/");
			section.AddParagraph("Экономист ПФУ ________________________________________/ ");
			section.AddParagraph("Декан факультета ________________________________________/ ");
			section.AddParagraph("Ответственный: должность, ФИО");

			section.AddPageBreak();

			// Реквизиты сторон
			section.AddParagraph("Реквизиты сторон").Format.Font.Bold = true;

			var table = section.AddTable();
			table.Borders.Width = 0.75;
			table.AddColumn("7cm");
			table.AddColumn("7cm");

			var row = table.AddRow();
			row.Cells[0].AddParagraph("Университет:");
			row.Cells[1].AddParagraph("Исполнитель:");

			row = table.AddRow();
			row.Cells[0].AddParagraph(
				"Ульяновский государственный технический университет\n" +
				"432027, г. Ульяновск,\n" +
				"ул. Северный Венец, д. 32\n" +
				"ИНН 7325000052 / КПП 732501001\n" +
				"УФК по Ульяновской области\n" +
				"(УлГТУ л/сч 20686Х85090)\n" +
				"Банк: Отделение Ульяновск, г. Ульяновск\n" +
				"БИК: 047308001\n" +
				"р/сч 40501810073082000001\n" +
				"ОКПО 02069378 ОКОНХ 92110"
			);

			row.Cells[1].AddParagraph(
				$"гр. {data.WorkerName}\n" +
				$"Дата и место регистрации (прописки): {data.WorkerRegistrationAddress}\n" +
				$"паспорт: серия {data.PassportSeries} №{data.PassportNumber}, выдан {data.PassportIssuedBy}, {data.PassportIssueDate:dd.MM.yyyy}\n" +
				$"ИНН: {data.Inn}\n" +
				$"Банк: {data.BankName}\n" +
				$"БИК: {data.BankBik}\n" +
				$"Счёт: {data.BankAccountNumber}\n" +
				$"Корр. счёт: {data.BankCorrAccount}"
			);

			return doc;
		}

	}
}
