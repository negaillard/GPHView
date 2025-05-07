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
	public class WorkerStorage : IWorkerStorage
	{
		public WorkerViewModel? Delete(WorkerBindingModel model)
		{
			using var context = new GPHDatabase();
			var element = context.Workers.FirstOrDefault(rec => rec.Id == model.Id);
			if (element != null)
			{
				context.Workers.Remove(element);
				context.SaveChanges();
				return element.GetViewModel;
			}
			return null;
		}
	
		public WorkerViewModel? GetElement(WorkerSearchModel model)
		{
			if (string.IsNullOrEmpty(model.Name) && !model.Id.HasValue)
			{
				return null;
			}
			using var context = new GPHDatabase();
			return context.Workers
				.FirstOrDefault(x =>
				(!string.IsNullOrEmpty(model.Name) && x.Name ==model.Name) ||
				(model.Id.HasValue && x.Id == model.Id))
				?.GetViewModel;
		}
		// rewrite
		public List<WorkerViewModel> GetFilteredList(WorkerSearchModel model)
		{
			if (string.IsNullOrEmpty(model.Name))
			{
				return new();
			}
			using var context = new GPHDatabase();
			return context.Workers
			.Where(x => x.Name.Contains(model.Name))
			.Select(x => x.GetViewModel)
			.ToList();
		}

		public List<WorkerViewModel> GetFullList()
		{
			using var context = new GPHDatabase();
			return context.Workers
			.Select(x => x.GetViewModel)
			.ToList();
		}

		public WorkerViewModel? Insert(WorkerBindingModel model)
		{
			var newWorker = Worker.Create(model);
			if (newWorker == null)
			{
				return null;
			}
			using var context = new GPHDatabase();
			context.Workers.Add(newWorker);
			context.SaveChanges();
			return newWorker.GetViewModel;
		}

		public WorkerViewModel? Update(WorkerBindingModel model)
		{
			using var context = new GPHDatabase();
			var worker = context.Workers.FirstOrDefault(x => x.Id == model.Id);
			if (worker == null)
			{
				return null;
			}
			worker.Update(model);
			context.SaveChanges();
			return worker.GetViewModel;
		}
	}
}
