using Contracts.BindingModels;
using MigraDoc.DocumentObjectModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Documents.Implements
{
	public class NewGphPdfGenerator : DocumentGeneratorBase<GphContractData>
	{
		public override Document CreateDocument(GphContractData data)
		{
			var doc = new Document();
			var section = doc.AddSection();
			var totalAmount = data.Hours * data.SalaryPerHour;

			section.AddParagraph($"ДОГОВОР НА ОКАЗАНИЕ ПРЕПОДАВАТЕЛЬСКИХ УСЛУГ №{data.GphId}")
				   .Format.Font.Bold = true;
			section.AddParagraph("г. Ульяновск");
			section.AddParagraph($"{data.DateStart:«dd» MMMM yyyy} г.");
			section.AddParagraph().AddLineBreak();

			section.AddParagraph("Федеральное государственное бюджетное образовательное учреждение высшего профессионального образования «Ульяновский государственный технический университет» (сокращенное наименование — УлГТУ), именуемое в дальнейшем «Университет», в лице проректора по учебной работе Сурковой Елены Викторовны, действующего на основании доверенности №44 от 01.04.2015, с одной стороны, и")
					.AddFormattedText($" {data.WorkerName}", TextFormat.Bold)
					.AddText(", именуемым(ой) в дальнейшем «Исполнитель», с другой стороны, заключили настоящий договор о нижеследующем:");
			section.AddParagraph().AddLineBreak();

			section.AddParagraph("1. ПРЕДМЕТ ДОГОВОРА").Format.Font.Bold = true;
			section.AddParagraph($"1.1. Исполнитель берет на себя обязательство оказывать для Университета и по заданию Университета услуги по обучению обучающихся на факультете {data.FacultyName}, кафедре {data.KafName}, направлении {data.NapName}");
			section.AddParagraph().AddLineBreak();

			section.AddParagraph("2. ПРАВА И ОБЯЗАННОСТИ СТОРОН").Format.Font.Bold = true;
			section.AddParagraph("2.1. Права и обязанности Исполнителя:");
			section.AddParagraph("2.1.1. Исполнитель должен обладать соответствующими для оказания услуги по обучению студентов Университета знаниями и профессиональной подготовкой.");
			section.AddParagraph("2.1.2. Соответствие знаний и профессиональной подготовки Исполнителя определяется Университетом.");
			section.AddParagraph("2.1.3. Исполнитель обязуется оказывать услуги по обучению студентов в соответствии с Планом.");
			section.AddParagraph("2.1.4. При оказании услуг Исполнитель обязуется соблюдать Устав Университета и не появляться в состоянии опьянения в помещениях Университета.");
			section.AddParagraph("2.1.5. Исполнитель несет ответственность за оказание услуг в предусмотренные сроки.");

			section.AddParagraph("2.2. Права и обязанности Университета:");
			section.AddParagraph($"2.2.1. Университет обязуется оплатить Исполнителю услугу в размере {totalAmount:F2} руб.");
			section.AddParagraph($"Расчет цены: {data.Hours} ч × {data.SalaryPerHour:F2} руб./ч = {totalAmount:F2} руб.");
			section.AddParagraph($"Обоснование цены: приказ Ректора УлГТУ №{data.GphId}");
			section.AddParagraph("2.2.2. Университет предоставляет помещения, литературу, лаборатории.");
			section.AddParagraph("2.2.3. При невыполнении обязательств Университет вправе расторгнуть договор.");
			section.AddParagraph().AddLineBreak();

			section.AddParagraph("3. ОТВЕТСТВЕННОСТЬ СТОРОН").Format.Font.Bold = true;
			section.AddParagraph("Пеня за просрочку: 1/300 ставки ЦБ РФ. Штрафы: 10% стоимости договора.");
			section.AddParagraph().AddLineBreak();

			section.AddParagraph("4. СРОК ДЕЙСТВИЯ ДОГОВОРА").Format.Font.Bold = true;
			section.AddParagraph($"4.1. Настоящий договор вступает в силу с момента регистрации.");
			section.AddParagraph($"4.2. Действует с {data.DateStart:dd.MM.yyyy} по {data.DateFinish:dd.MM.yyyy}");
			section.AddParagraph().AddLineBreak();

			section.AddParagraph("5. ПРОЧИЕ УСЛОВИЯ").Format.Font.Bold = true;
			section.AddParagraph("Оплата производится по актам. Вознаграждение уменьшается на сумму налогов.");
			section.AddParagraph("Исполнитель даёт согласие на обработку персональных данных.");
			section.AddParagraph().AddLineBreak();

			section.AddParagraph("6. Реквизиты сторон").Format.Font.Bold = true;

			var table = section.AddTable();
			table.Borders.Width = 0.75;
			table.AddColumn("7cm");
			table.AddColumn("7cm");

			var row = table.AddRow();
			row.Cells[0].AddParagraph("Исполнитель:");
			row.Cells[1].AddParagraph("Университет:");

			row = table.AddRow();
			row.Cells[0].AddParagraph($"ФИО: {data.WorkerName}\nМесто регистрации: {data.WorkerRegistrationAddress}\nИНН: {data.Inn}\nПаспорт: {data.PassportSeries} {data.PassportNumber}, выдан {data.PassportIssuedBy} {data.PassportIssueDate:dd.MM.yyyy}\nБанк: {data.BankName}\nБИК: {data.BankBik}\nСчёт: {data.BankAccountNumber}\nКорр. счёт: {data.BankCorrAccount}");
			row.Cells[1].AddParagraph("УлГТУ\nИНН 7325000052 / КПП 732501001\nр/с: 40501810073082000001\nБанк: Отделение Ульяновск\nБИК: 047308001");

			section.AddParagraph().AddLineBreak();

			section.AddParagraph("Согласовано:").Format.Font.Bold = true;
			section.AddParagraph("Начальник Учебного управления ___________________________/");
			section.AddParagraph("Экономист ПФУ ________________________________________/");
			section.AddParagraph("Декан факультета ________________________________________/");

			section.AddParagraph().AddLineBreak();
			section.AddParagraph("Университет ___________________ /").AddLineBreak();
			section.AddParagraph("Исполнитель ___________________ /");

			return doc;
		}

	}
}
