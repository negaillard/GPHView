using Contracts.BindingModels;
using Contracts.ViewModels;
using DataModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseImplement.Models
{
	public class Subject : ISubjectModel
	{
		public int Id { get; private set; }
		[Required]
		public string Name { get; set; } = string.Empty;

		[Required]
		public int NapId { get; private set; }
		public virtual Nap? Nap { get; private set; }

		[ForeignKey("SubjectId")]
		public virtual List<Gph> Gphs { get; set; } = new();

		public static Subject? Create(SubjectBindingModel model)
		{
			if (model == null)
			{
				return null;
			}
			return new Subject()
			{
				Id = model.Id,
				Name = model.Name,
				NapId = model.NapId,
			};
		}
		public static Subject Create(SubjectViewModel model)
		{
			return new Subject
			{
				Id = model.Id,
				Name = model.Name,
				NapId=model.NapId,
			};
		}
		public void Update(SubjectBindingModel model)
		{
			if (model == null)
			{
				return;
			}
			Name = model.Name;
		}
		public SubjectViewModel GetViewModel => new()
		{
			Id = Id,
			Name = Name,
			NapId = NapId,
		};
	}
}
