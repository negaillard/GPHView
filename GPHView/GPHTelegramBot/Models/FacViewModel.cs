using DataModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GPHTelegramBot.Models
{
	public class FacViewModel
	{
		[DisplayName("Название Факультета")]
		public string Name { get; set; } = string.Empty;

		public int Id { get; set; }
	}
}
