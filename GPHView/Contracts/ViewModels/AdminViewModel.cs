using DataModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.ViewModels
{
	public class AdminViewModel : IAdminModel
	{
		[DisplayName("Логин админа")]
		public string Login {get;set;} = string.Empty;
		[DisplayName("Пароль админа")]
		public string Password { get;set;} = string.Empty;	
		public int Id {get;set;}
	}
}
