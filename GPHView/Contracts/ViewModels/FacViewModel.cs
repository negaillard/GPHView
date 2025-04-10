using DataModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.ViewModels
{
	public class FacViewModel : IFacModel
	{
		[DisplayName("Название Факультета")]
		public string Name {get; set;} = string.Empty;

		public int Id { get; set;}
	}
}
