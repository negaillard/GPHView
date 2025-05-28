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
			result.Add((new[] { "Кафедра", "Договоров", "Часы" }, Array.Empty<string>()));

			// Получаем все ГПХ-договоры по сотруднику за указанный период
			var gphs = _gphStorage.GetFullList()
				.Where(g => g.WorkerId == filter.WorkerId &&
							g.DateStart >= filter.StartDate &&
							g.DateStart <= filter.EndDate)
				.ToList();

			// Группируем по кафедре
			var grouped = gphs
				.GroupBy(g => g.SubjectId) // получаем по SubjectId
				.Select(g =>
				{
					var kafId = _kafStorage.GetBySubjectId(g.Key)?.Id ?? 0;
					var kafName = _kafStorage.GetElement(new KafSearchModel { Id = kafId })?.Name ?? "Неизвестно";
					return new
					{
						KafName = kafName,
						Count = g.Count(),
						Hours = g.Sum(x => x.Hours)
					};
				})
				.GroupBy(k => k.KafName)
				.Select(k => new
				{
					Kaf = k.Key,
					TotalContracts = k.Sum(x => x.Count),
					TotalHours = k.Sum(x => x.Hours)
				});

			foreach (var item in grouped)
			{
				result.Add((Array.Empty<string>(), new[] { item.Kaf, item.TotalContracts.ToString(), item.TotalHours.ToString() }));
			}

			return result;
		}
	}
}
