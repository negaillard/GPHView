using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.BusinessLogicContracts
{
	public interface IAuthService
	{
		string? Login(string login, string password);
		void Logout(string token);
	}
}
