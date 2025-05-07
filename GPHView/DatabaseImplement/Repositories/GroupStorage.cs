using Contracts.BindingModels;
using Contracts.SearchModels;
using Contracts.StorageContracts;
using Contracts.ViewModels;
using DatabaseImplement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseImplement.Implements
{
	public class GroupStorage : IGroupStorage
	{
		public GroupViewModel? Delete(GroupBindingModel model)
		{
			using var context = new GPHDatabase();
			var element = context.Groups.FirstOrDefault(rec => rec.Id == model.Id);
			if (element != null)
			{
				context.Groups.Remove(element);
				context.SaveChanges();
				return element.GetViewModel;
			}
			return null;
		}

		public GroupViewModel? GetElement(GroupSearchModel model)
		{
			if (string.IsNullOrEmpty(model.Name) && !model.Id.HasValue)
			{
				return null;
			}
			using var context = new GPHDatabase();
			return context.Groups
			.FirstOrDefault(x =>
			(!string.IsNullOrEmpty(model.Name) && x.Name == model.Name) ||
			(model.Id.HasValue && x.Id == model.Id))
			?.GetViewModel;
		}

		public List<GroupViewModel> GetFilteredList(GroupSearchModel model)
		{
			if (string.IsNullOrEmpty(model.Name))
			{
				return new();
			}
			using var context = new GPHDatabase();
			return context.Groups
			.Where(x => x.Name.Contains(model.Name))
			.Where(x => !model.NapId.HasValue || x.NapId == model.NapId)
			.Select(x => x.GetViewModel)
			.ToList();
		}

		public List<GroupViewModel> GetFullList()
		{
			using var context = new GPHDatabase();
			return context.Groups
			.Select(x => x.GetViewModel)
			.ToList();
		}

		public GroupViewModel? Insert(GroupBindingModel model)
		{
			using var context = new GPHDatabase();
			var newGroup = Group.Create(model);
			if (newGroup == null)
			{
				return null;
			}
			context.Groups.Add(newGroup);
			context.SaveChanges();
			return newGroup.GetViewModel;
		}

		public GroupViewModel? Update(GroupBindingModel model)
		{
			using var context = new GPHDatabase();
			var group = context.Groups.FirstOrDefault(x => x.Id == model.Id);
			if (group == null)
			{
				return null;
			}
			group.Update(model);
			context.SaveChanges();
			return group.GetViewModel;
		}
	}
}
