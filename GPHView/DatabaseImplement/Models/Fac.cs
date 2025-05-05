using Contracts.BindingModels;
using Contracts.BusinessLogicContracts;
using Contracts.ViewModels;
using DataModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseImplement.Models
{
	public class Fac : IFacModel
	{
		public int Id { get; private set; }
		[Required]
		public string Name { get; set; } = string.Empty;
		[ForeignKey("FacId")]
		public virtual List<Kaf> Kafs { get; set; } = new();

		public static Fac? Create(FacBindingModel model)
		{
			if (model == null)
			{
				return null;
			}
			return new Fac()
			{
				Id = model.Id,
				Name = model.Name,
			};
		}
		public static Fac Create(FacViewModel model)
		{
			return new Fac
			{
				Id = model.Id,
				Name = model.Name,
			};
		}
		public void Update(FacBindingModel model)
		{
			if (model == null)
			{
				return;
			}
			Name = model.Name;
		}
		public FacViewModel GetViewModel => new()
		{
			Id = Id,
			Name =Name,
		};

	}
}
