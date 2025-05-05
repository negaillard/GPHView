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
	public class Gph : IGphModel
	{
		public int Id { get; private set; }
		[Required]
		public int SubjectId { get; private set; }
		public virtual Subject? Subject { get; private set; }
		[Required]
		public int WorkerId { get; private set; }
		public virtual Worker? Worker { get; private set; }
		[Required]
		public DateTime DateStart { get; private set; }
		[Required]
		public DateTime DateFinish { get; private set; }
		[Required]
		public double SalaryPerHour { get; private set; }
		[Required]
		public bool Status { get; private set; }
		/// <summary>
		/// /////////////////////
		/// </summary>

		private Dictionary<int, IGroupModel>? _gphGroups = null;
		[NotMapped]
		public Dictionary<int, IGroupModel> GphGroups
		{
			get
			{
				if (_gphGroups == null)
				{
					_gphGroups = Groups
					.ToDictionary(recPC => recPC.Id, recPC =>
				   (recPC.Group as IGroupModel));
				}
				return _gphGroups;
			}
		}
		[ForeignKey("GphId")]
		public virtual List<GphGroup> Groups { get; set; } = new();

		/// <summary>
		/// 
		/// </summary>


		public static Gph? Create(GphBindingModel model)
		{
			if (model == null)
			{
				return null;
			}
			return new Gph()
			{
				Id = model.Id,
				WorkerId = model.WorkerId,
				SubjectId = model.SubjectId,
				DateStart = model.DateStart,
				DateFinish = model.DateFinish,
				SalaryPerHour = model.SalaryPerHour,
				Status = model.Status,
			};
		}
		public static Gph Create(GphViewModel model)
		{
			return new Gph
			{
				Id = model.Id,
				WorkerId = model.WorkerId,
				SubjectId = model.SubjectId,
				DateStart = model.DateStart,
				DateFinish = model.DateFinish,
				SalaryPerHour = model.SalaryPerHour,
				Status = model.Status,
			};
		}
		public void Update(GphBindingModel model)
		{
			if (model == null)
			{
				return;
			}
			Status = model.Status;
		}
		public GphViewModel GetViewModel => new()
		{
			Id = Id,
			WorkerId = WorkerId,
			SubjectId = SubjectId,
			DateStart = DateStart,
			DateFinish = DateFinish,
			SalaryPerHour = SalaryPerHour,
			Status = Status,
		};
	}
}
