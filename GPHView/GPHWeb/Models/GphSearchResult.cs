using Contracts.ViewModels;
using Newtonsoft.Json;

namespace GPHWeb.Models
{
	public class GphSearchResult
	{
		[JsonProperty("items")]
		public List<GphViewModel> Items { get; set; } = new();

		[JsonProperty("totalPages")]
		public int TotalPages { get; set; }

		[JsonProperty("currentPage")]
		public int CurrentPage { get; set; }

		// для UI, не часть JSON
		[JsonIgnore]
		public string? SearchQuery { get; set; }

		[JsonIgnore]
		public bool OnlyActive { get; set; }
	}
}
