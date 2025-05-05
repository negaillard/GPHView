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

namespace DatabaseImplement.Models
{
	public class Kaf : IKafModel
	{
		public int Id { get; private set; }
		[Required]
		public string Name { get; set; } = string.Empty;
		[Required]
		public int FacId { get; private set; }
		public virtual Fac? Fac { get; private set; }

		[ForeignKey("KafId")]
		public virtual List<Nap> Naps { get; set; } = new();

		public static Kaf? Create(KafBindingModel model)
		{
			if (model == null)
			{
				return null;
			}
			return new Kaf()
			{
				Id = model.Id,
				Name = model.Name,
				FacId = model.FacId,
			};
		}
		public static Kaf Create(KafViewModel model)
		{
			return new Kaf
			{
				Id = model.Id,
				Name = model.Name,
				FacId = model.FacId,
			};
		}
		public void Update(KafBindingModel model)
		{
			if (model == null)
			{
				return;
			}
			Name = model.Name;
		}
		public KafViewModel GetViewModel => new()
		{
			Id = Id,
			Name = Name,
			FacId = FacId,
		};
	}
}
