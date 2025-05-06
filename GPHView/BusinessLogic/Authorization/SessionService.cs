using Contracts;
using Contracts.BusinessLogicContracts;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Authorization
{
	public class SessionService : ISessionService
	{
		private readonly ConcurrentDictionary<string, Session> _sessions = new();

		public void AddSession(Session session)
		{
			_sessions[session.Token] = session;
		}

		public Session? GetSession(string token)
		{
			return _sessions.TryGetValue(token, out var session) ? session : null;
		}

		public void RemoveSession(string token)
		{
			_sessions.TryRemove(token, out _);
		}

		public void ClearExpired()
		{
			var now = DateTime.UtcNow;
			foreach (var kvp in _sessions.Where(x => x.Value.Expiration < now).ToList())
			{
				_sessions.TryRemove(kvp.Key, out _);
			}
		}
	}
}
