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
	public class Group : IGroupModel
	{
		public int Id { get; private set; }
		[Required]
		public string Name { get; set; } = string.Empty;

		[Required]
		public int NapId { get; private set; }
		public virtual Nap? Nap { get; private set; }

		[ForeignKey("GroupId")]
		public virtual List<GphGroup> GphGroups { get; set; } = new();

		public static Group? Create(GroupBindingModel model)
		{
			if (model == null)
			{
				return null;
			}
			return new Group()
			{
				Id = model.Id,
				Name = model.Name,
				NapId = model.NapId,
			};
		}
		public static Group Create(GroupViewModel model)
		{
			return new Group
			{
				Id = model.Id,
				Name = model.Name,
				NapId = model.NapId,
			};
		}
		public void Update(GroupBindingModel model)
		{
			if (model == null)
			{
				return;
			}
			Name = model.Name;
		}
		public GroupViewModel GetViewModel => new()
		{
			Id = Id,
			Name = Name,
			NapId = NapId,
		};
	}
}
