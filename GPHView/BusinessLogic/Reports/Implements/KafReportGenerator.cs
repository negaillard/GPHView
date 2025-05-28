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

			result.Add((new[] { "Кафедра", "Количество договоров", "Часы" }, Array.Empty<string>()));

			foreach (var kaf in kafs)
			{
				var gphs = _gphStorage.GetListByKafId(kaf.Id);

				// Применяем фильтрацию по датам начала
				if (filter.DateFrom.HasValue)
					gphs = gphs.Where(g => g.DateStart >= filter.DateFrom.Value).ToList();
				if (filter.DateTo.HasValue)
					gphs = gphs.Where(g => g.DateStart <= filter.DateTo.Value).ToList();

				var hours = gphs.Sum(g => g.Hours);
				result.Add((Array.Empty<string>(), new[] { kaf.Name, gphs.Count.ToString(), hours.ToString() }));
			}

			return result;
		}
	}
}
