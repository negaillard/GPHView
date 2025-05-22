using Contracts;
using Contracts.BusinessLogicContracts;
using Contracts.SearchModels;
using Contracts.StorageContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Authorization
{
	public class AuthService : IAuthService
	{
		private readonly IBuhStorage _buhStorage;
		private readonly ISessionService _sessionService;

		public AuthService(IBuhStorage buhStorage, ISessionService sessionService)
		{
			_buhStorage = buhStorage;
			_sessionService = sessionService;
		}

		public string? Login(string login, string password)
		{
			var user = _buhStorage.GetElement(new BuhSearchModel
			{
				Login = login,
			});
			if (user == null)
				return null;

			// Здесь может быть BCrypt или другой механизм хэширования
			if (!VerifyPassword(password, user.Password))
				return null;

			var session = new Session
			{
				Token = Guid.NewGuid().ToString(),
				BuhId = user.Id,
				isAdmin = user.isAdmin,
				Expiration = DateTime.UtcNow.AddHours(2)
			};

			_sessionService.AddSession(session);
			return session.Token;
		}

		public void Logout(string token)
		{
			_sessionService.RemoveSession(token);
		}

		// Это упрощённый вариант — ты можешь подключить BCrypt, SHA256 и т.д.
		public bool VerifyPassword(string password, string hashedPasswordFromDB)
		{
			return BCrypt.Net.BCrypt.Verify(password, hashedPasswordFromDB);
		}
	}
}
