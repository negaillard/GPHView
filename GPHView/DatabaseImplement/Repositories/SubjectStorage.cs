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
	public class SubjectStorage : ISubjectStorage
	{
		public SubjectViewModel? Delete(SubjectBindingModel model)
		{
			using var context = new GPHDatabase();
			var element = context.Subjects.FirstOrDefault(rec => rec.Id == model.Id);
			if (element != null)
			{
				context.Subjects.Remove(element);
				context.SaveChanges();
				return element.GetViewModel;
			}
			return null;
		}

		public SubjectViewModel? GetElement(SubjectSearchModel model)
		{
			if (string.IsNullOrEmpty(model.Name) && !model.Id.HasValue)
			{
				return null;
			}
			using var context = new GPHDatabase();
			return context.Subjects
			.FirstOrDefault(x =>
			(!string.IsNullOrEmpty(model.Name) && x.Name == model.Name) ||
			(model.Id.HasValue && x.Id == model.Id))
			?.GetViewModel;
		}

		public List<SubjectViewModel> GetFilteredList(SubjectSearchModel model)
		{
			if (string.IsNullOrEmpty(model.Name))
			{
				return new();
			}
			using var context = new GPHDatabase();
			return context.Subjects
			.Where(x => x.Name.Contains(model.Name))
			.Where(x => !model.NapId.HasValue || x.NapId == model.NapId)
			.Select(x => x.GetViewModel)
			.ToList();
		}

		public List<SubjectViewModel> GetFullList()
		{
			using var context = new GPHDatabase();
			return context.Subjects
			.Select(x => x.GetViewModel)
			.ToList();
		}

		public SubjectViewModel? Insert(SubjectBindingModel model)
		{
			using var context = new GPHDatabase();
			var newSubject = Subject.Create(model);
			if (newSubject == null)
			{
				return null;
			}
			context.Subjects.Add(newSubject);
			context.SaveChanges();
			return newSubject.GetViewModel;
		}

		public SubjectViewModel? Update(SubjectBindingModel model)
		{
			using var context = new GPHDatabase();
			var subject = context.Subjects.FirstOrDefault(x => x.Id == model.Id);
			if (subject == null)
			{
				return null;
			}
			subject.Update(model);
			context.SaveChanges();
			return subject.GetViewModel;
		}
	}
}
