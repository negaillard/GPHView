using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels
{
	public interface IBuhModel : IId
	{
		string Login { get; }
		string Password { get; }

		bool isAdmin { get; }
	}
}
