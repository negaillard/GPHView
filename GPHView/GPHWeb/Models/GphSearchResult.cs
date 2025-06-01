using Contracts.ViewModels;

namespace GPHWeb.Models
{
	public class GphSearchResult
	{
		public List<GphViewModel> Gphs { get; set; } = new();
		public int TotalPages { get; set; }
		public int Page { get; set; }
		public string? SearchQuery { get; set; }
		//public bool OnlyActive { get; set; }
	}
}
