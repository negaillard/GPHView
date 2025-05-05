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
	public class Worker : IWorkerModel
	{
		public int Id { get; private set; }
		[Required]
		public string Name { get; set; } = string.Empty;
		[Required]
		public string Post { get; set; } = string.Empty;
		[Required]
		public string Rank { get; set; } = string.Empty;

		[ForeignKey("WorkerId")]
		public virtual List<Gph> Gphs { get; set; } = new();

		public static Worker? Create(WorkerBindingModel model)
		{
			if (model == null)
			{
				return null;
			}
			return new Worker()
			{
				Id = model.Id,
				Name = model.Name,
				Post = model.Post,
				Rank = model.Rank,	
			};
		}
		public static Worker Create(WorkerViewModel model)
		{
			return new Worker
			{
				Id = model.Id,
				Name = model.Name,
				Post = model.Post,
				Rank = model.Rank,
			};
		}
		public void Update(WorkerBindingModel model)
		{
			if (model == null)
			{
				return;
			}
			Name = model.Name;
			Post = model.Post;
			Rank = model.Rank;
		}
		public WorkerViewModel GetViewModel => new()
		{
			Id = Id,
			Name = Name,
			Post = Post,
			Rank = Rank,
		};
	}
}
