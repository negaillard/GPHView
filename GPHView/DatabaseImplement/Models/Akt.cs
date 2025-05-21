using Contracts.BindingModels;
using Contracts.ViewModels;
using DataModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static Azure.Core.HttpHeader;

namespace DatabaseImplement.Models
{
	public class Akt : IAktModel
	{
		public int Id { get; private set; }
		[Required]
		public int GphId {get; private set; }
		public Gph Gph { get; private set; } = new Gph();

		[ForeignKey("AktId")]
		public virtual List<Month> Months { get; set; } = new();

		public static Akt? Create(AktBindingModel model)
		{
			if (model == null)
			{
				return null;
			}
			return new Akt()
			{
				Id = model.Id,
				GphId = model.GphId,
			};
		}
		public static Akt Create(AktViewModel model)
		{
			return new Akt
			{
				Id = model.Id,
				GphId = model.GphId,
			};
		}
		// а хули тут обновлять? походу нихуя
		//public void Update(AktBindingModel model)
		//{
		//	if (model == null)
		//	{
		//		return;
		//	}
		//}
		public AktViewModel GetViewModel => new()
		{
			Id = Id,
			GphId = GphId,
			Months = Months.Select(m => m.GetViewModel).ToList()
		};
	}
}
