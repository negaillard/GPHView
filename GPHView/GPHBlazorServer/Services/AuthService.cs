using BusinessLogic.Authorization;
using Contracts.ViewModels;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using System.Net.Http.Headers;

namespace GPHBlazorServer.Services
{
	public class AuthService
	{
		private readonly APIClient _apiClient;
		private readonly ProtectedLocalStorage _storage;
		private readonly HttpClient _httpClient;

		public bool IsAuthenticated => !string.IsNullOrEmpty(_apiClient.Token);
		public BuhViewModel? CurrentUser => _apiClient.Buh;

		public AuthService(APIClient apiClient, ProtectedLocalStorage storage, HttpClient httpClient)
		{
			_apiClient = apiClient;
			_storage = storage;
			_httpClient = httpClient;
		}

		public async Task<bool> LoginAsync(string login, string password)
		{
			try
			{
				var response = await _apiClient.PostAnonymousRequest<LoginResponse>("auth/login", new
				{
					Login = login,
					Password = password
				});

				if (response == null || string.IsNullOrEmpty(response.Token))
					return false;

				_apiClient.Token = response.Token;
				_apiClient.Buh = response.Buh;

				await _storage.SetAsync("token", response.Token);
				await _storage.SetAsync("buh", response.Buh);

				return true;
			}
			catch
			{
				return false;
			}
		}

		public async Task LogoutAsync()
		{
			try
			{
				await _apiClient.PostRequest<string>("auth/logout", new { });
			}
			catch
			{
				// игнорируем ошибки выхода
			}

			_apiClient.Token = null;
			_apiClient.Buh = null;

			await _storage.DeleteAsync("token");
			await _storage.DeleteAsync("buh");
		}

		public async Task InitializeAsync()
		{
			var token = await _storage.GetAsync<string>("token");
			var buh = await _storage.GetAsync<BuhViewModel>("buh");

			if (token.Success && !string.IsNullOrWhiteSpace(token.Value))
			{
				_apiClient.Token = token.Value;
				_apiClient.Buh = buh.Value;
			}
		}
	}
}
