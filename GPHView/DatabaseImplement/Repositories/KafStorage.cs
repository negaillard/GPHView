using Contracts.BindingModels;
using Contracts.SearchModels;
using Contracts.StorageContracts;
using Contracts.ViewModels;
using DatabaseImplement.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseImplement.Implements
{
	public class KafStorage : IKafStorage
	{
		public KafViewModel? Delete(KafBindingModel model)
		{
			using var context = new GPHDatabase();
			var element = context.Kafs.FirstOrDefault(rec => rec.Id == model.Id);
			if (element != null)
			{
				context.Kafs.Remove(element);
				context.SaveChanges();
				return element.GetViewModel;
			}
			return null;
		}

		public KafViewModel? GetElement(KafSearchModel model)
		{
			if (string.IsNullOrEmpty(model.Name) && !model.Id.HasValue)
			{
				return null;
			}
			using var context = new GPHDatabase();
			return context.Kafs
			.FirstOrDefault(x =>
			(!string.IsNullOrEmpty(model.Name) && x.Name == model.Name) ||
			(model.Id.HasValue && x.Id == model.Id))
			?.GetViewModel;
		}

		public List<KafViewModel> GetFilteredList(KafSearchModel model)
		{
			using var context = new GPHDatabase();
			return context.Kafs

			.Where(x => !model.FacId.HasValue || x.FacId == model.FacId)
			.Select(x => x.GetViewModel)
			.ToList();
		}
		// возможно нужно будет добавить фильтрацию как в методе выше
		public List<KafViewModel> GetFullList()
		{
			using var context = new GPHDatabase();
			return context.Kafs
			.Select(x => x.GetViewModel)
			.ToList();
		}

		public KafViewModel? Insert(KafBindingModel model)
		{
			using var context = new GPHDatabase();
			var newKaf = Kaf.Create( model);
			if (newKaf == null)
			{
				return null;
			}
			context.Kafs.Add(newKaf);
			context.SaveChanges();
			return newKaf.GetViewModel;
		}

		public KafViewModel? Update(KafBindingModel model)
		{
			using var context = new GPHDatabase();
			var kaf = context.Kafs.FirstOrDefault(x => x.Id == model.Id);
			if (kaf == null)
			{
				return null;
			}
			kaf.Update(model);
			context.SaveChanges();
			return kaf.GetViewModel;
		}

		public KafViewModel? GetBySubjectId(int subjectId)
		{
			using var context = new GPHDatabase();

			var subject = context.Subjects
				.Include(s => s.Nap)
				.ThenInclude(n => n.Kaf)
				.FirstOrDefault(s => s.Id == subjectId);

			if (subject?.Nap?.Kaf == null)
				return null;

			return new KafViewModel
			{
				Id = subject.Nap.Kaf.Id,
				Name = subject.Nap.Kaf.Name,
				FacId = subject.Nap.Kaf.FacId
			};
		}
	}
}
