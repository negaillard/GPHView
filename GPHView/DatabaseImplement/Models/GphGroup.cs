using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseImplement.Models
{
	public class GphGroup
	{
		public int Id { get; set; }
		[Required]
		public int GphId { get; set; }
		public virtual Gph Gph { get; set; } = new();
		[Required]
		public int GroupId { get; set; }
		public virtual Group Group { get; set; } = new();
		
	}
}
