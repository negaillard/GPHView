using Contracts.ViewModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace GPHTelegramBot
{
	public class APIClient
	{
		private readonly HttpClient _client;

		public APIClient(HttpClient client)
		{
			_client = client;
			_client.BaseAddress = new Uri("https://localhost:7135/"); // Заменить на твой API
			_client.DefaultRequestHeaders.Accept.Clear();
			_client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
		}

		private void SetToken(string? token)
		{
			_client.DefaultRequestHeaders.Authorization = null;
			if (!string.IsNullOrEmpty(token))
				_client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
		}

		public async Task<(bool Success, string? Token, BuhViewModel? Buh)> LoginAsync(string login, string password)
		{
			_client.DefaultRequestHeaders.Authorization = null;

			var json = JsonConvert.SerializeObject(new { login, password });
			var data = new StringContent(json, Encoding.UTF8, "application/json");

			var response = await _client.PostAsync("api/Auth/login", data);
			var result = await response.Content.ReadAsStringAsync();

			if (response.IsSuccessStatusCode)
			{
				var parsed = JsonConvert.DeserializeObject<LoginResponse>(result);
				return (true, parsed?.Token, parsed?.Buh);
			}

			return (false, null, null);
		}

		public async Task<T?> GetAsync<T>(string url, string? token)
		{
			SetToken(token);
			var response = await _client.GetAsync(url);
			var result = await response.Content.ReadAsStringAsync();

			if (response.IsSuccessStatusCode)
				return JsonConvert.DeserializeObject<T>(result);

			throw new Exception(result);
		}

		public async Task<TResponse?> PostAsync<TRequest, TResponse>(string url, TRequest request, string? token)
		{
			SetToken(token);
			var json = JsonConvert.SerializeObject(request);
			var data = new StringContent(json, Encoding.UTF8, "application/json");

			var response = await _client.PostAsync(url, data);
			var result = await response.Content.ReadAsStringAsync();

			if (response.IsSuccessStatusCode)
				return JsonConvert.DeserializeObject<TResponse>(result);

			throw new Exception(result);
		}

		public async Task<byte[]> PostForFileAsync<T>(string url, T model, string? token)
		{
			SetToken(token);

			var json = JsonConvert.SerializeObject(model);
			var content = new StringContent(json, Encoding.UTF8, "application/json");

			var response = await _client.PostAsync(url, content);
			response.EnsureSuccessStatusCode();

			return await response.Content.ReadAsByteArrayAsync();
		}

		public async Task<byte[]> GetFileAsync(string url, string? token)
		{
			SetToken(token);
			var response = await _client.GetAsync(url);
			response.EnsureSuccessStatusCode();
			return await response.Content.ReadAsByteArrayAsync();
		}

		public async Task<int?> GetWorkerIdByFullName(string fullName, string? token)
		{
			var url = $"api/Worker/search?WorkerFullName={Uri.EscapeDataString(fullName)}";
			var result = await GetAsync<WorkerSearchResponse>(url, token);

			// Берём первого совпавшего
			return result?.Workers?.FirstOrDefault()?.Id;
		}

		private class LoginResponse
		{
			public string Token { get; set; }
			public BuhViewModel Buh { get; set; }
		}

		public class WorkerSearchResponse
		{
			public List<WorkerShortDto> Workers { get; set; }
		}

		public class WorkerShortDto
		{
			public int Id { get; set; }
			public string FullName { get; set; }
		}

	}
}
