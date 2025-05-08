using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts
{
	public class Session
	{
		public string Token { get; set; } = string.Empty;
		public int BuhId { get; set; }
		public bool isAdmin { get; set; }
		public DateTime Expiration { get; set; }
	}
}
