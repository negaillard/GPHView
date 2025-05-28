using Contracts.ViewModels;
using DataModels;

namespace GPHBlazorServer.Services
{
	public class GphService
	{
		private readonly APIClient _api;

		public GphService(APIClient api)
		{
			_api = api;
		}

		public Task<List<GphViewModel>> SearchAsync(string? worker = null, string? subject = null)
		{
			var query = $"gph/search";

			// если есть фильтры — добавим параметры
			if (!string.IsNullOrWhiteSpace(worker) || !string.IsNullOrWhiteSpace(subject))
			{
				var parameters = new List<string>();
				if (!string.IsNullOrWhiteSpace(worker))
					parameters.Add($"workerFullName={Uri.EscapeDataString(worker)}");
				if (!string.IsNullOrWhiteSpace(subject))
					parameters.Add($"subjectName={Uri.EscapeDataString(subject)}");

				query += "?" + string.Join("&", parameters);
			}

			return _api.GetRequest<List<GphViewModel>>(query);
		}
	}
}
