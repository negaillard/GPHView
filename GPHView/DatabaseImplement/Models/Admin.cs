using Contracts.BindingModels;
using Contracts.ViewModels;
using DataModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseImplement.Models
{
	public class Admin : IAdminModel
	{
		public int Id { get; private set; }

		[Required]
		public string Login { get; set; } = string.Empty;
		[Required]
		public string Password { get; set; } = string.Empty;

		public static Admin? Create(AdminBindingModel model)
		{
			if (model == null)
			{
				return null;
			}
			return new Admin()
			{
				Id = model.Id,
				Login = model.Login,
				Password = model.Password
			};
		}
		public static Admin Create(AdminViewModel model)
		{
			return new Admin()
			{
				Id = model.Id,
				Login = model.Login,
				Password = model.Password
			};
		}
		public void Update(AdminBindingModel model)
		{
			if (model == null)
			{
				return;
			}
			Login = model.Login;
			Password = model.Password;
		}
		public AdminViewModel GetViewModel => new()
		{
			Id = Id,
			Login = Login,
			Password = Password
		};
	}
}
