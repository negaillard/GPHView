using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;

namespace Contracts.BusinessLogicContracts
{
	public interface ISessionService
	{
		void AddSession(Session session);
		Session? GetSession(string token);
		void RemoveSession(string token);
		void ClearExpired();
	}
}
