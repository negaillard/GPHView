using Contracts.SearchModels;
using Contracts.StorageContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Reports.Implements
{
	public class NapReportGenerator : ReportGeneratorBase<KafSearchModel>
	{
		private readonly IGphStorage _gphStorage;
		private readonly INapStorage _napStorage;

		public NapReportGenerator(IGphStorage gphStorage, INapStorage napStorage)
		{
			_gphStorage = gphStorage;
			_napStorage = napStorage;
		}

		public override string Title => "Отчёт по направлениям";

		protected override List<(string[] Columns, string[] Values)> CollectData(KafSearchModel filter)
		{
			var result = new List<(string[], string[])>();
			var naps = _napStorage.GetFilteredList(new NapSearchModel { KafId = filter.Id });

			result.Add((new[] { "Направление", "Количество договоров", "Часы", "% от общего количества часов" }, Array.Empty<string>()));

			int totalContracts = 0;
			int totalHours = 0;

			// Промежуточный список, чтобы потом добавить итоговую строку
			var napData = new List<(string NapName, int Contracts, int Hours)>();

			foreach (var nap in naps)
			{
				var gphs = _gphStorage.GetListByNapId(nap.Id);

				// Фильтрация по дате начала договора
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

				napData.Add((nap.Name, contracts, hours));
			}

			// Добавляем строки отчёта с вычислением процентов
			foreach (var row in napData)
			{
				double percent = totalHours > 0 ? (100.0 * row.Hours / totalHours) : 0;
				result.Add((
					Array.Empty<string>(),
					new[]
					{
				row.NapName,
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
