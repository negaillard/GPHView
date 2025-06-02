using Contracts.BindingModels;
using Contracts.SearchModels;
using Contracts.StorageContracts;
using Contracts.ViewModels;
using DatabaseImplement.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace DatabaseImplement.Implements
{
	public class GphStorage : IGphStorage
	{
		public List<GphViewModel> GetFullList()
		{
			using var context = new GPHDatabase();

			return context.Gphs
				.Include(x => x.Worker)
				.Include(x => x.Subject)
				.Include(x => x.GphGroups)
					.ThenInclude(g => g.Group)
				.ToList()
				.Select(x => x.GetViewModel)
				.OrderByDescending(g => g.DateStart)
				.ToList();
		}

		public List<GphViewModel> GetFilteredList(GphSearchModel model)
		{
			if (model == null)
				return new();

			using var context = new GPHDatabase();

			var query = context.Gphs
				.Include(x => x.Worker)
				.Include(x => x.Subject)
				.Include(x => x.GphGroups)
					.ThenInclude(g => g.Group)
				.AsQueryable();

			if (model.Id.HasValue)
				query = query.Where(x => x.Id == model.Id);

			if (!string.IsNullOrEmpty(model.WorkerName))
				query = query.Where(x => x.Worker.Name.Contains(model.WorkerName));

			if (!string.IsNullOrEmpty(model.SubjectName))
				query = query.Where(x => x.Subject.Name.Contains(model.SubjectName));

			if (!string.IsNullOrEmpty(model.GeneralQuery))
				query = query.Where(x =>
						x.Worker.Name.Contains(model.GeneralQuery) ||
						x.Subject.Name.Contains(model.GeneralQuery));

			if (model.Status.HasValue)
				query = query.Where(x => x.Status == model.Status);

			return query.ToList()
				.Select(x => x.GetViewModel)
				.OrderByDescending(g => g.DateStart)
				.ToList();
		}

		public GphViewModel? GetElement(GphSearchModel model)
		{
			if (!model.Id.HasValue)
				return null;

			using var context = new GPHDatabase();

			return context.Gphs
				.Include(x => x.Worker)
				.Include(x => x.Subject)
				.Include(x => x.GphGroups)
					.ThenInclude(g => g.Group)
				.FirstOrDefault(x => x.Id == model.Id)
				?.GetViewModel;
		}

		public GphViewModel Insert(GphBindingModel model)
		{
			var newGph = Gph.Create(model);
			if (newGph == null)
				return null;

			using var context = new GPHDatabase();

			// 1. Добавляем Gph
			context.Gphs.Add(newGph);
			context.SaveChanges(); // ← здесь newGph.Id присвоится из БД
			foreach (var groupId in model.GroupIds)
			{
				context.GphGroups.Add(new GphGroup
				{
					GphId = newGph.Id, // теперь уже настоящий ID
					GroupId = groupId
				});
				context.SaveChanges();
			}

			context.SaveChanges(); // сохраняем GphGroups

			return newGph.GetViewModel;
		}


		public GphViewModel Update(GphBindingModel model)
		{
			using var context = new GPHDatabase();

			var gph = context.Gphs.FirstOrDefault(x => x.Id == model.Id);
			if (gph == null)
			{
				return null;
			}
			gph.Update(model);
			context.SaveChanges();
			return gph.GetViewModel;
		}

		public GphViewModel Delete(GphBindingModel model)
		{
			using var context = new GPHDatabase();

			var element = context.Gphs.FirstOrDefault(rec => rec.Id == model.Id);
			if (element != null)
			{
				context.Gphs.Remove(element);
				context.SaveChanges();
				return element.GetViewModel;
			}
			return null;
		}

		public List<GphViewModel> GetListByKafId(int kafId) 
		{
			using var context = new GPHDatabase();

			// 1. Получаем Id направлений по кафедре
			var napIds = context.Naps
				.Where(n => n.KafId == kafId)
				.Select(n => n.Id)
				.ToList();

			if (!napIds.Any()) return new();

			// 2. Получаем Id групп по этим направлениям
			var groupIds = context.Groups
				.Where(g => napIds.Contains(g.NapId))
				.Select(g => g.Id)
				.ToList();

			if (!groupIds.Any()) return new();

			// 3. Получаем GphId по GphGroups
			var gphIds = context.GphGroups
				.Where(gg => groupIds.Contains(gg.GroupId))
				.Select(gg => gg.GphId)
				.Distinct()
				.ToList();

			if (!gphIds.Any()) return new();

			// 4. Загружаем Gph-объекты
			var gphs = context.Gphs
				.Include(g => g.Subject)
				.Include(g => g.Worker)
				.Include(g => g.GphGroups)
					.ThenInclude(gg => gg.Group)
				.Where(g => gphIds.Contains(g.Id))
				.ToList();

			return gphs.Select(g => g.GetViewModel).ToList();

		}

		public List<GphViewModel> GetListByNapId(int napId)
		{
			using var context = new GPHDatabase();

			// 2. Получаем Id групп по этим направлениям
			var groupIds = context.Groups
				.Where(n => n.NapId == napId)
				.Select(g => g.Id)
				.ToList();

			if (!groupIds.Any()) return new();

			// 3. Получаем GphId по GphGroups
			var gphIds = context.GphGroups
				.Where(gg => groupIds.Contains(gg.GroupId))
				.Select(gg => gg.GphId)
				.Distinct()
				.ToList();

			if (!gphIds.Any()) return new();

			// 4. Загружаем Gph-объекты
			var gphs = context.Gphs
				.Include(g => g.Subject)
				.Include(g => g.Worker)
				.Include(g => g.GphGroups)
					.ThenInclude(gg => gg.Group)
				.Where(g => gphIds.Contains(g.Id))
				.ToList();

			return gphs.Select(g => g.GetViewModel).ToList();

		}
	}
}
