using Contracts.BindingModels;
using Contracts.ViewModels;
using DataModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseImplement.Models
{
	public class Buh : IBuhModel
	{
		public int Id { get; private set; }
		[Required]
		public string Login { get; set; } = string.Empty;
		[Required]
		public string Password { get; set; } = string.Empty;

		public static Buh? Create(BuhBindingModel model)
		{
			if (model == null)
			{
				return null;
			}
			return new Buh()
			{
				Id = model.Id,
				Login = model.Login,
				Password = model.Password
			};
		}
		public static Buh Create(BuhViewModel model)
		{
			return new Buh()
			{
				Id = model.Id,
				Login = model.Login,
				Password = model.Password
			};
		}
		public void Update(BuhBindingModel model)
		{
			if (model == null)
			{
				return;
			}
			Login = model.Login;
			Password = model.Password;
		}
		public BuhViewModel GetViewModel => new()
		{
			Id = Id,
			Login = Login,
			Password = Password
		};

	}
}
