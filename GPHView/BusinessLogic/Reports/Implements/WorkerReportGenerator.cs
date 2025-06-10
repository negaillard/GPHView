using Contracts.SearchModels;
using Contracts.StorageContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Reports.Implements
{
	public class WorkerReportGenerator : ReportGeneratorBase<WorkerReportSearchModel>
	{
		private readonly IGphStorage _gphStorage;
		private readonly IKafStorage _kafStorage;

		public WorkerReportGenerator(IGphStorage gphStorage, IKafStorage kafStorage)
		{
			_gphStorage = gphStorage;
			_kafStorage = kafStorage;
			
		}
		public override string Title => "Отчёт по сотруднику";

		protected override List<(string[] Columns, string[] Values)> CollectData(WorkerReportSearchModel filter)
		{
			var result = new List<(string[], string[])>();
			result.Add((
				new[] { "Кафедра", "Договоров", "Часы", "% от всех часов" },
				Array.Empty<string>()));

			// Получаем все ГПХ-договоры по сотруднику за указанный период
			var gphs = _gphStorage.GetFullList()
				.Where(g => g.WorkerId == filter.WorkerId &&
							g.DateStart >= filter.StartDate &&
							g.DateStart <= filter.EndDate)
				.ToList();

			// Группируем по предметам (SubjectId), получаем кафедры
			var grouped = gphs
				.GroupBy(g => g.SubjectId)
				.Select(g =>
				{
					var kaf = _kafStorage.GetBySubjectId(g.Key);
					var kafName = _kafStorage.GetElement(new KafSearchModel { Id = kaf?.Id ?? 0 })?.Name ?? "Неизвестно";
					return new
					{
						KafName = kafName,
						Count = g.Count(),
						Hours = g.Sum(x => x.LecHours + x.ExamHours + x.LabHours + x.PractHours + x.KonsHours + x.ZachHours)
					};
				})
				.GroupBy(k => k.KafName)
				.Select(k => new
				{
					Kaf = k.Key,
					TotalContracts = k.Sum(x => x.Count),
					TotalHours = k.Sum(x => x.Hours)
				})
				.ToList();

			// Подсчёт общих часов
			int totalContracts = grouped.Sum(x => x.TotalContracts);
			int totalHours = grouped.Sum(x => x.TotalHours);

			// Добавление строк
			foreach (var item in grouped)
			{
				double percent = totalHours > 0 ? (100.0 * item.TotalHours / totalHours) : 0;
				result.Add((Array.Empty<string>(), new[]
				{
					item.Kaf,
					item.TotalContracts.ToString(),
					item.TotalHours.ToString(),
					percent.ToString("F2") + "%"
					}));
				}

			// Итоговая строка
			result.Add((Array.Empty<string>(), new[]
			{
		"ИТОГО",
		totalContracts.ToString(),
		totalHours.ToString(),
		"100%"
	}));

			return result;
		}
	}
}
