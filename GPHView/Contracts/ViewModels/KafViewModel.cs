using DataModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.ViewModels
{
	public class KafViewModel : IKafModel
	{
		[DisplayName("Название кафедры")]
		public string Name {get;set;} = string.Empty;

		public int FacId {get;set;}

		public int Id {get;set;}
	}
}
