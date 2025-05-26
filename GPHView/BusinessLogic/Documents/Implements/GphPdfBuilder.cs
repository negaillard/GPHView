using Contracts.ViewModels;
using MigraDoc.DocumentObjectModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Documents.Implements
{
	public class GphPdfBuilder : PdfDocumentBuilder
	{
		private readonly GphViewModel _gph;
		private readonly WorkerViewModel _worker;

		public GphPdfBuilder(GphViewModel gph, WorkerViewModel worker)
		{
			_gph = gph;
			_worker = worker;
		}

		protected override string GetTitle()
		{
			return $"Договор ГПХ №{_gph.Id}";
		}

		protected override void AddBody(Section section)
		{
			var p = section.AddParagraph();
			p.Format.SpaceAfter = "0.5cm";
			p.AddText($"г. Ульяновск, дата: {_gph.DateStart:dd.MM.yyyy}\n\n");

			p.AddFormattedText("Исполнитель: ", TextFormat.Bold);
			p.AddText($"{_worker.Rank} {_worker.Name}, {_worker.Post}\n");
			p.AddText($"Паспорт: {_worker.PassportSeries} {_worker.PassportNumber}, выдан {_worker.PassportIssuedBy} {_worker.PassportIssueDate:dd.MM.yyyy}\n");
			p.AddText($"ИНН: {_worker.Inn}, СНИЛС: {_worker.Snils}\n");
			p.AddText($"Банковский счет: {_worker.BankAccountNumber}, К/с: {_worker.BankCorrAccount}\n\n");

			p.AddFormattedText("Предмет договора: ", TextFormat.Bold);
			p.AddText($"Преподавание по предмету {_gph.SubjectName} в группах: {string.Join(", ", _gph.GroupNames)}\n\n");

			p.AddFormattedText("Условия оплаты: ", TextFormat.Bold);
			p.AddText($"Ставка: {_gph.SalaryPerHour:F2} руб./час, всего часов: {_gph.Hours}, срок: {_gph.DateStart:dd.MM.yyyy} - {_gph.DateFinish:dd.MM.yyyy}\n\n");

			p.AddText("Подписи сторон:\n\nЗаказчик: _______________    Исполнитель: _______________");
		}
	}

}
