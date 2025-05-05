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
	public class Nap : INapModel
	{
		public int Id {get; private set;}
		[Required]
		public string Name { get; set; } = string.Empty;

		[Required]
		public int KafId { get; private set; }
		public virtual Kaf? Kaf { get; private set; }

		[ForeignKey("NapId")]
		public virtual List<Subject> Subjects { get; set; } = new();
		[ForeignKey("NapId")]
		public virtual List<Group> Groups { get; set; } = new();

		public static Nap? Create(NapBindingModel model)
		{
			if (model == null)
			{
				return null;
			}
			return new Nap()
			{
				Id = model.Id,
				Name = model.Name,
				KafId = model.KafId,
			};
		}
		public static Nap Create(NapViewModel model)
		{
			return new Nap
			{
				Id = model.Id,
				Name = model.Name,
				KafId = model.KafId,
			};
		}
		public void Update(NapBindingModel model)
		{
			if (model == null)
			{
				return;
			}
			Name = model.Name;
		}
		public NapViewModel GetViewModel => new()
		{
			Id = Id,
			Name = Name,
			KafId = KafId,
		};
	}
}
