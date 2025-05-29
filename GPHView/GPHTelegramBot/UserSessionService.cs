using Contracts.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GPHTelegramBot
{
	public static class UserSessionService
	{
		private static readonly Dictionary<long, UserSession> _sessions = new();

		public static void SetSession(long userId, string token, BuhViewModel buh)
		{
			_sessions[userId] = new UserSession
			{
				Token = token,
				Buh = buh
			};
		}

		public static string? GetToken(long userId)
		{
			return _sessions.TryGetValue(userId, out var session) ? session.Token : null;
		}

		public static BuhViewModel? GetBuh(long userId)
		{
			return _sessions.TryGetValue(userId, out var session) ? session.Buh : null;
		}

		public static void ClearSession(long userId)
		{
			_sessions.Remove(userId);
		}

		private class UserSession
		{
			public string Token { get; set; }
			public BuhViewModel Buh { get; set; }
		}
	}
}
