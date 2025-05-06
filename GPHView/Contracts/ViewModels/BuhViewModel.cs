using DataModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.ViewModels
{
	public class BuhViewModel : IBuhModel
	{
		[DisplayName("Логин бухгалтера")]
		public string Login { get; set; } = string.Empty;
		[DisplayName("Пароль бухгалтера")]
		public string Password { get; set; } = string.Empty;
		[DisplayName("Админ?")]
		public bool isAdmin { get; set; }
		public int Id { get; set; }

	}
}
