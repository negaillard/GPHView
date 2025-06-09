using Contracts.BindingModels;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Documents.Implements
{
	public class NewGphPdfGenerator : DocumentGeneratorBase<GphContractData>
	{
		//public override Document CreateDocument(GphContractData data)
		//{
		//	var doc = new Document();
		//	var section = doc.AddSection();
		//	var totalAmount = data.Hours * data.SalaryPerHour;

		//	section.AddParagraph($"ДОГОВОР НА ОКАЗАНИЕ ПРЕПОДАВАТЕЛЬСКИХ УСЛУГ №{data.GphId}")
		//		   .Format.Font.Bold = true;
		//	section.AddParagraph("г. Ульяновск");
		//	section.AddParagraph($"{data.DateStart:«dd» MMMM yyyy} г.");
		//	section.AddParagraph().AddLineBreak();

		//	section.AddParagraph("Федеральное государственное бюджетное образовательное учреждение высшего профессионального образования «Ульяновский государственный технический университет» (сокращенное наименование — УлГТУ), именуемое в дальнейшем «Университет», в лице проректора по учебной работе Сурковой Елены Викторовны, действующего на основании доверенности №44 от 01.04.2015, с одной стороны, и")
		//			.AddFormattedText($" {data.WorkerName}", TextFormat.Bold)
		//			.AddText(", именуемым(ой) в дальнейшем «Исполнитель», с другой стороны, заключили настоящий договор о нижеследующем:");
		//	section.AddParagraph().AddLineBreak();

		//	section.AddParagraph("1. ПРЕДМЕТ ДОГОВОРА").Format.Font.Bold = true;
		//	section.AddParagraph($"1.1. Исполнитель берет на себя обязательство оказывать для Университета и по заданию Университета услуги по обучению обучающихся на факультете {data.FacultyName}, кафедре {data.KafName}, направлении {data.NapName}");
		//	section.AddParagraph().AddLineBreak();

		//	section.AddParagraph("2. ПРАВА И ОБЯЗАННОСТИ СТОРОН").Format.Font.Bold = true;
		//	section.AddParagraph("2.1. Права и обязанности Исполнителя:");
		//	section.AddParagraph("2.1.1. Исполнитель должен обладать соответствующими для оказания услуги по обучению студентов Университета знаниями и профессиональной подготовкой.");
		//	section.AddParagraph("2.1.2. Соответствие знаний и профессиональной подготовки Исполнителя определяется Университетом.");
		//	section.AddParagraph("2.1.3. Исполнитель обязуется оказывать услуги по обучению студентов в соответствии с Планом.");
		//	section.AddParagraph("2.1.4. При оказании услуг Исполнитель обязуется соблюдать Устав Университета и не появляться в состоянии опьянения в помещениях Университета.");
		//	section.AddParagraph("2.1.5. Исполнитель несет ответственность за оказание услуг в предусмотренные сроки.");

		//	section.AddParagraph("2.2. Права и обязанности Университета:");
		//	section.AddParagraph($"2.2.1. Университет обязуется оплатить Исполнителю услугу в размере {totalAmount:F2} руб.");
		//	section.AddParagraph($"Расчет цены: {data.Hours} ч × {data.SalaryPerHour:F2} руб./ч = {totalAmount:F2} руб.");
		//	section.AddParagraph($"Обоснование цены: приказ Ректора УлГТУ №{data.GphId}");
		//	section.AddParagraph("2.2.2. Университет предоставляет помещения, литературу, лаборатории.");
		//	section.AddParagraph("2.2.3. При невыполнении обязательств Университет вправе расторгнуть договор.");
		//	section.AddParagraph().AddLineBreak();

		//	section.AddParagraph("3. ОТВЕТСТВЕННОСТЬ СТОРОН").Format.Font.Bold = true;
		//	section.AddParagraph("Пеня за просрочку: 1/300 ставки ЦБ РФ. Штрафы: 10% стоимости договора.");
		//	section.AddParagraph().AddLineBreak();

		//	section.AddParagraph("4. СРОК ДЕЙСТВИЯ ДОГОВОРА").Format.Font.Bold = true;
		//	section.AddParagraph($"4.1. Настоящий договор вступает в силу с момента регистрации.");
		//	section.AddParagraph($"4.2. Действует с {data.DateStart:dd.MM.yyyy} по {data.DateFinish:dd.MM.yyyy}");
		//	section.AddParagraph().AddLineBreak();

		//	section.AddParagraph("5. ПРОЧИЕ УСЛОВИЯ").Format.Font.Bold = true;
		//	section.AddParagraph("Оплата производится по актам. Вознаграждение уменьшается на сумму налогов.");
		//	section.AddParagraph("Исполнитель даёт согласие на обработку персональных данных.");
		//	section.AddParagraph().AddLineBreak();

		//	section.AddParagraph("6. Реквизиты сторон").Format.Font.Bold = true;

		//	var table = section.AddTable();
		//	table.Borders.Width = 0.75;
		//	table.AddColumn("7cm");
		//	table.AddColumn("7cm");

		//	var row = table.AddRow();
		//	row.Cells[0].AddParagraph("Исполнитель:");
		//	row.Cells[1].AddParagraph("Университет:");

		//	row = table.AddRow();
		//	row.Cells[0].AddParagraph($"ФИО: {data.WorkerName}\nМесто регистрации: {data.WorkerRegistrationAddress}\nИНН: {data.Inn}\nПаспорт: {data.PassportSeries} {data.PassportNumber}, выдан {data.PassportIssuedBy} {data.PassportIssueDate:dd.MM.yyyy}\nБанк: {data.BankName}\nБИК: {data.BankBik}\nСчёт: {data.BankAccountNumber}\nКорр. счёт: {data.BankCorrAccount}");
		//	row.Cells[1].AddParagraph("УлГТУ\nИНН 7325000052 / КПП 732501001\nр/с: 40501810073082000001\nБанк: Отделение Ульяновск\nБИК: 047308001");

		//	section.AddParagraph().AddLineBreak();

		//	section.AddParagraph("Согласовано:").Format.Font.Bold = true;
		//	section.AddParagraph("Начальник Учебного управления ___________________________/");
		//	section.AddParagraph("Экономист ПФУ ________________________________________/");
		//	section.AddParagraph("Декан факультета ________________________________________/");

		//	section.AddParagraph().AddLineBreak();
		//	section.AddParagraph("Университет ___________________ /").AddLineBreak();
		//	section.AddParagraph("Исполнитель ___________________ /");

		//	return doc;
		//}

		public override Document CreateDocument(GphContractData data)
		{
			var doc = new Document();
			var section = doc.AddSection();
			var totalHours = data.Months.Sum(m =>
				m.LecHours + m.LabHours + m.PractHours + m.ZachHours + m.ExamHours + m.KonsHours);
			var totalAmount = data.Months.Sum(m => m.SalaryPerMonth);

			// Заголовок
			section.AddParagraph($"ДОГОВОР НА ОКАЗАНИЕ ПРЕПОДАВАТЕЛЬСКИХ УСЛУГ №{data.GphId}").Format.Font.Bold = true;
			section.AddParagraph("г. Ульяновск");
			section.AddParagraph($"«____» ______________ {data.DateStart.Year} г.");
			section.AddParagraph().AddLineBreak();

			// Преамбула
			section.AddParagraph("Федеральное государственное бюджетное образовательное учреждение высшего профессионального образования «Ульяновский государственный технический университет» (сокращенные наименования — Ульяновский государственный технический университет, УлГТУ), именуемое в дальнейшем «Университет», в лице проректора по учебной работе Сурковой Елены Викторовны, действующего на основании доверенности №44 от 01.04.2015, с одной стороны, и")
				.AddFormattedText($" {data.WorkerName}", TextFormat.Bold)
				.AddText(", именуемым(ой) в дальнейшем «Исполнитель», с другой стороны, заключили настоящий договор о нижеследующем:");
			section.AddParagraph().AddLineBreak();

			// Раздел 1
			section.AddParagraph("1. ПРЕДМЕТ ДОГОВОРА").Format.Font.Bold = true;
			section.AddParagraph($"1.1. Исполнитель берет на себя обязательство оказывать для Университета и по заданию Университета услуги по обучению обучающихся на факультете {data.FacultyName}, кафедре {data.KafName}, направлению {data.NapName}.");
			section.AddParagraph().AddLineBreak();

			// Раздел 2
			section.AddParagraph("2. ПРАВА И ОБЯЗАННОСТИ СТОРОН").Format.Font.Bold = true;

			section.AddParagraph("2.1. Права и обязанности Исполнителя:");
			section.AddParagraph("2.1.1. Исполнитель должен обладать соответствующими для оказания услуги по обучению студентов Университета знаниями и профессиональной подготовкой.");
			section.AddParagraph("2.1.2. Соответствие знаний и профессиональной подготовки Исполнителя, указанных в п. 2.1.1. настоящего договора, определяется Университетом.");
			section.AddParagraph("2.1.3. Исполнитель обязуется оказывать услуги по обучению студентов Университета в точном соответствии с Планом, который является неотъемлемой частью настоящего договора. (Приложение № 1).");
			section.AddParagraph("2.1.4. При оказании услуг по настоящему договору Исполнитель обязуется:");
			section.AddParagraph("- соблюдать Устав Университета;");
			section.AddParagraph("- не появляться в состоянии алкогольного и наркотического опьянения в помещениях Университета.");
			section.AddParagraph("2.1.5. Исполнитель в полном объеме несет ответственность за оказание услуг, либо выполнение работ в сроки, предусмотренные настоящим договором.");

			section.AddParagraph("2.2. Права и обязанности Университета:");
			section.AddParagraph($"2.2.1. Университет обязуется оплатить Исполнителю оказанную им услугу в размере {totalAmount:F2} руб. Вознаграждение выплачивается Исполнителю в течение 60 рабочих дней с момента подписания акта выполненных услуг. Приемка услуг и подписание акта выполненных услуг осуществляется в течение 10 (десяти) рабочих дней. Цена договора является твердой твердой и определяется на весь срок исполнения договора");
			section.AddParagraph($"Расчет цены: {totalHours} ч × {data.SalaryPerHour:F2} руб./ч = {totalAmount:F2} руб.");
			section.AddParagraph($"Обоснование цены: приказ Ректора УлГТУ №{data.GphId}");
			section.AddParagraph("2.2.2. Университет обязуется по необходимости, определяемой Приложением №1 к настоящему договору, предоставлять Исполнителю: \r\n- помещения (аудитории); \r\n- методическую, учебную, научную литературу, имеющуюся в библиотеке Университета;\r\n- лаборатории, имеющиеся в распоряжении Университета.\r\n");
			section.AddParagraph("2.2.3. В случае невыполнения Исполнителем взятых на себя обязательств по настоящему договору по обстоятельствам, не связанным с нарушением Университетом своих обязательств по настоящему договору, Университет не оплачивает вознаграждение Исполнителю и имеет право в одностороннем порядке расторгнуть настоящий договор.");
			section.AddParagraph().AddLineBreak();

			// Раздел 3
			section.AddParagraph("3. ОТВЕТСТВЕННОСТЬ СТОРОН").Format.Font.Bold = true;
			section.AddParagraph($"3.1. В случае просрочки исполнения Университетом обязательств, предусмотренных договором, а также в иных случаях неисполнения или ненадлежащего исполнения Университетом обязательств, предусмотренных договором, Исполнитель вправе потребовать уплаты неустоек (штрафов, пеней). Пеня начисляется за каждый день просрочки исполнения обязательства, предусмотренного договором, начиная со дня, следующего после дня истечения установленного договором срока исполнения обязательства. Такая пеня устанавливается договором в размере одной трехсотой действующей на дату уплаты пеней ставки рефинансирования Центрального банка Российской Федерации от неуплаченной в срок суммы. Штрафы начисляются за ненадлежащее исполнение Университетом обязательств, предусмотренных договором, за исключением просрочки исполнения обязательств, предусмотренных договором. Размер штрафа устанавливается в размере 2,5 процента стоимости договора и составляет {totalAmount * 0.025} рублей.");
			section.AddParagraph("3.2. В случае просрочки исполнения Исполнителем обязательств (в том числе гарантийного обязательства), предусмотренных договором, а также в иных случаях неисполнения или ненадлежащего исполнения исполнителем обязательств, предусмотренных договором, Университет направляет Исполнителю требование об уплате неустоек (штрафов, пеней).");
			section.AddParagraph("3.3. Пеня начисляется за каждый день просрочки исполнения Исполнителем обязательства, предусмотренного договором, начиная со дня, следующего после дня истечения установленного договором срока исполнения обязательства, и устанавливается договором в размере, определённом в порядке, установленном Правительством Российской Федерации, но не менее чем одна трехсотая действующей на дату уплаты пени ставки рефинансирования Центрального банка Российской Федерации от цены договора, уменьшенной на сумму, пропорциональную объёму обязательств, предусмотренных договором и фактически исполненных Исполнителем.");
			section.AddParagraph($"3.4. Штрафы начисляются за неисполнение или ненадлежащее исполнение Исполнителем обязательств, предусмотренных договором, за исключением просрочки исполнения Исполнителем обязательств (в том числе гарантийного обязательства), предусмотренных договором. Размер штрафа устанавливается в размере 10 процентов стоимости договора и составляет {totalAmount * 0.1} рублей.");
			section.AddParagraph("3.5. Сторона освобождается от уплаты неустойки (штрафа, пени), если докажет, что неисполнение или ненадлежащее исполнение обязательства, предусмотренного договором, произошло вследствие непреодолимой силы или по вине другой стороны.");

			section.AddParagraph().AddLineBreak();

			// Раздел 4
			section.AddParagraph("4. СРОК ДЕЙСТВИЯ ДОГОВОРА").Format.Font.Bold = true;
			section.AddParagraph("4.1. Настоящий договор вступает в силу с момента его регистрации в отделе договоров Университета.");
			section.AddParagraph($"4.2. Договор действует с {data.DateStart:dd.MM.yyyy} по {data.DateFinish:dd.MM.yyyy}.");
			section.AddParagraph().AddLineBreak();

			// Раздел 5
			section.AddParagraph("5. ПРОЧИЕ УСЛОВИЯ").Format.Font.Bold = true;
			section.AddParagraph("5.1. Оплата услуг Исполнителя производится Университетом поэтапно, на основании актов выполненных услуг, которые подписываются сторонами при завершении каждого этапа оказания услуг Исполнителем по обучению обучающихся в Университета");
			section.AddParagraph("5.2. Этапы оказания услуг Исполнителем по обучению обучающихся Университета, вознаграждение по каждому такому этапу указываются в Приложении №1 к настоящему договору. ");
			section.AddParagraph("5.3. Сумма подлежащая уплате Исполнителю, будет уменьшена на размер налоговых платежей, связанных с оплатой договора. ");
			section.AddParagraph(".4. Для выполнения Университетом взятых на себя обязательств по настоящему договору, Исполнитель дает Университету согласие на обработку своих персональных данных всеми способами, не запрещенными действующим законодательством РФ.  ");
			section.AddParagraph().AddLineBreak();

			section.AddParagraph("  ________________/  _____                                        ______________/  ___________");
			section.AddParagraph("        Университет                                                  Исполнитель");
			section.AddParagraph().AddLineBreak();
			section.AddPageBreak();

			// Раздел 6
			section.AddParagraph("6. РЕКВИЗИТЫ СТОРОН").Format.Font.Bold = true;
			var table = section.AddTable();
			table.Borders.Width = 0.75;
			table.AddColumn("7cm");
			table.AddColumn("7cm");

			var row = table.AddRow();
			row.Cells[0].AddParagraph("Исполнитель:");
			row.Cells[1].AddParagraph("Университет:");

			row = table.AddRow();
			row.Cells[0].AddParagraph(
				$"ФИО: {data.WorkerName}\n" +
				$"Регистрация: {data.WorkerRegistrationAddress}\n" +
				$"ИНН: {data.Inn}\n" +
				$"Паспорт: {data.PassportSeries} {data.PassportNumber}, выдан {data.PassportIssuedBy} {data.PassportIssueDate:dd.MM.yyyy}\n" +
				$"Банк: {data.BankName}\n" +
				$"БИК: {data.BankBik}\n" +
				$"Счёт: {data.BankAccountNumber}\n" +
				$"Корр. счёт: {data.BankCorrAccount}");
			row.Cells[1].AddParagraph(
				"Ульяновский государственный технический университет\n" +
				"ИНН 7325000052 / КПП 732501001\n" +
				"р/с: 40501810073082000001\n" +
				"Банк: Отделение Ульяновск\n" +
				"БИК: 047308001");

			section.AddParagraph().AddLineBreak();
			section.AddParagraph("Согласовано:").Format.Font.Bold = true;
			section.AddParagraph("Начальник Учебного управления ___________________________/");
			section.AddParagraph("Экономист ПФУ ________________________________________/");
			section.AddParagraph("Декан факультета ________________________________________/");

			section.AddParagraph().AddLineBreak();
			section.AddParagraph("Университет ___________________ /");
			section.AddParagraph("Исполнитель ___________________ /");

			// Приложение №1
			var appSection = doc.AddSection();
			appSection.AddParagraph($"Приложение №1 к договору №{data.GphId} от {data.DateStart:dd.MM.yyyy}").Format.Font.Bold = true;
			appSection.AddParagraph(
				$"Исполнитель: {data.WorkerName}  уч. звание: {data.WorkerRank},  кафедра: {data.KafName},  должность: {data.WorkerPost}")
				.AddLineBreak();

			// Создание таблицы
			var appTable = appSection.AddTable();
			appTable.Borders.Width = 0.75;

			// Колонки таблицы
			appTable.AddColumn(Unit.FromCentimeter(1.0)); // №
			appTable.AddColumn(Unit.FromCentimeter(2.5)); // Период
			appTable.AddColumn(Unit.FromCentimeter(3.0)); // Группы

			// 6 столбцов с типами часов
			for (int i = 0; i < 6; i++)
				appTable.AddColumn(Unit.FromCentimeter(1.0)); // Лек, Лаб, Пр, Зач, Экз, Конс

			appTable.AddColumn(Unit.FromCentimeter(1.5)); // Всего часов
			appTable.AddColumn(Unit.FromCentimeter(2.0)); // Сумма
			appTable.AddColumn(Unit.FromCentimeter(1.0)); // Пусто

			// Заголовок таблицы
			var headerRow = appTable.AddRow();
			string[] headers = {
				"№", "Период\nс – по", "Группы",
				"Лек", "Лаб", "Пр", "Зач", "Экз", "Конс",
				"Всего\nчасов", "Сумма", "Всего час факт"
			};

			for (int i = 0; i < headers.Length; i++)
			{
				var cell = headerRow.Cells[i];
				cell.AddParagraph(headers[i]);
				cell.Format.Alignment = ParagraphAlignment.Center;
				cell.VerticalAlignment = VerticalAlignment.Center;
				cell.Format.Font.Bold = true;
			}

			// Заполнение строк по месяцам
			int index = 1;
			int totalHrs = 0;
			double totalPay = 0;

			foreach (var m in data.Months)
			{
				int sumHrs = m.LecHours + m.LabHours + m.PractHours + m.ZachHours + m.ExamHours + m.KonsHours;
				totalHrs += sumHrs;
				totalPay += m.SalaryPerMonth;

				var r = appTable.AddRow();
				r.Cells[0].AddParagraph(index++.ToString());
				r.Cells[1].AddParagraph($"{m.dateStart:dd.MM.yyyy} – {m.dateFinish:dd.MM.yyyy}");
				r.Cells[2].AddParagraph(string.Join(", ", data.GroupNames));
				r.Cells[3].AddParagraph(m.LecHours.ToString());
				r.Cells[4].AddParagraph(m.LabHours.ToString());
				r.Cells[5].AddParagraph(m.PractHours.ToString());
				r.Cells[6].AddParagraph(m.ZachHours.ToString());
				r.Cells[7].AddParagraph(m.ExamHours.ToString());
				r.Cells[8].AddParagraph(m.KonsHours.ToString());
				r.Cells[9].AddParagraph(sumHrs.ToString());
				r.Cells[10].AddParagraph($"{m.SalaryPerMonth:F2}");
				r.Cells[11].AddParagraph("");
			}

			// Итоговая строка
			var finalRow = appTable.AddRow();
			finalRow.Cells[0].MergeRight = 8;
			finalRow.Cells[0].AddParagraph("ИТОГО").Format.Font.Bold = true;
			finalRow.Cells[9].AddParagraph(totalHrs.ToString()).Format.Font.Bold = true;
			finalRow.Cells[10].AddParagraph($"{totalPay:F2}").Format.Font.Bold = true;
			finalRow.Cells[11].AddParagraph("");

			// Подписи внизу
			appSection.AddParagraph().AddLineBreak();
			appSection.AddParagraph("Декан факультета ____________/___________ /_  Исполнитель ___________/___________ /_  Зав. Кафедрой ___________/___________ /_");

			return doc;
		}

	}
}
