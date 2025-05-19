using DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.BindingModels
{
	public class GphBindingModel : IGphModel
	{
		public int SubjectId {  get; set; }

		public int WorkerId {  get; set; }

		public DateTime DateStart {  get; set; }

		public DateTime DateFinish {get; set; }

		public double SalaryPerHour {  get; set; }

		public bool Status {get; set; }

		//public Dictionary<int, IGroupModel> GphGroups { get; set; } = new();

		public int Id {get; set; }

		public int Hours { get; set; }
		public List<int> GroupIds { get; set; } = new();
	}
}
