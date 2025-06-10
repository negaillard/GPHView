using BusinessLogic.Reports;
using Contracts.SearchModels;
using Contracts.StorageContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Reports.Implements
{
	public class KafReportGenerator : ReportGeneratorBase<FacSearchModel>
	{
		private readonly IGphStorage _gphStorage;
		private readonly IKafStorage _kafStorage;

		public KafReportGenerator(IGphStorage gphStorage, IKafStorage kafStorage)
		{
			_gphStorage = gphStorage;
			_kafStorage = kafStorage;
		}

		public override string Title => "Отчёт по кафедрам";

		protected override List<(string[] Columns, string[] Values)> CollectData(FacSearchModel filter)
		{
			var result = new List<(string[], string[])>();
			var kafs = _kafStorage.GetFilteredList(new KafSearchModel { FacId = filter.Id });

			// Заголовки таблицы
			result.Add((
				new[] { "Кафедра", "Количество договоров", "Часы", "% от общего количества часов" },
				Array.Empty<string>()));

			int totalContracts = 0;
			int totalHours = 0;

			// Промежуточный список, чтобы потом добавить итоговую строку
			var kafData = new List<(string KafName, int Contracts, int Hours)>();

			foreach (var kaf in kafs)
			{
				var gphs = _gphStorage.GetListByKafId(kaf.Id);

				if (filter.DateFrom.HasValue)
					gphs = gphs.Where(g => g.DateStart >= filter.DateFrom.Value).ToList();
				if (filter.DateTo.HasValue)
					gphs = gphs.Where(g => g.DateStart <= filter.DateTo.Value).ToList();

				var lechours = gphs.Sum(g => g.LecHours);
				var labhours = gphs.Sum(g => g.LabHours);
				var practhours = gphs.Sum(g => g.PractHours);
				var zachhours = gphs.Sum(g => g.ZachHours);
				var konshours = gphs.Sum(g => g.KonsHours);
				var examhours = gphs.Sum(g => g.ExamHours);

				var hours = lechours + labhours + practhours + zachhours + konshours + examhours;
				var contracts = gphs.Count;
				

				totalHours += hours;
				totalContracts += contracts;

				kafData.Add((kaf.Name, contracts, hours));
			}

			// Добавляем строки отчёта с вычислением процентов
			foreach (var row in kafData)
			{
				double percent = totalHours > 0 ? (100.0 * row.Hours / totalHours) : 0;
				result.Add((
					Array.Empty<string>(),
					new[]
					{
				row.KafName,
				row.Contracts.ToString(),
				row.Hours.ToString(),
				percent.ToString("F2") + "%"
					}
				));
			}

			// Итоговая строка
			result.Add((
				Array.Empty<string>(),
				new[]
				{
			"ИТОГО",
			totalContracts.ToString(),
			totalHours.ToString(),
			"100%"
				}
			));

			return result;
		}
	}
}
