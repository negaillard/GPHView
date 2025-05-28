using Contracts.ViewModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace AdminApp
{
	public static class APIClient
	{
		private static readonly HttpClient _client = new();
		public static string? Token { get; set; }
		public static BuhViewModel? Buh { get; set; }

		static APIClient()
		{
			_client.BaseAddress = new Uri("https://localhost:7135/"); // 💡 заменить на твой адрес
			_client.DefaultRequestHeaders.Accept.Clear();
			_client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
		}

		private static void SetToken()
		{
			_client.DefaultRequestHeaders.Authorization = null;

			if (!string.IsNullOrEmpty(Token))
			{
				_client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token);
			}
		}

		public static async Task<T?> GetRequest<T>(string requestUrl)
		{
			SetToken();
			var response = await _client.GetAsync(requestUrl);
			var result = await response.Content.ReadAsStringAsync();
			if (response.IsSuccessStatusCode)
				return JsonConvert.DeserializeObject<T>(result);

			throw new Exception(result);
		}

		

		public static async Task PutRequest<T>(string requestUrl, T model)
		{
			SetToken();
			var json = JsonConvert.SerializeObject(model);
			var data = new StringContent(json, Encoding.UTF8, "application/json");
			var response = await _client.PutAsync(requestUrl, data);
			var result = await response.Content.ReadAsStringAsync();
			if (!response.IsSuccessStatusCode)
				throw new Exception(result);
		}

		public static async Task DeleteRequest(string requestUrl)
		{
			SetToken();
			var response = await _client.DeleteAsync(requestUrl);
			var result = await response.Content.ReadAsStringAsync();
			if (!response.IsSuccessStatusCode)
				throw new Exception(result);
		}

		public static async Task<T?> PostAnonymousRequest<T>(string requestUrl, object model)
		{
			// Без токена!
			_client.DefaultRequestHeaders.Authorization = null;

			var json = JsonConvert.SerializeObject(model);
			var data = new StringContent(json, Encoding.UTF8, "application/json");
			// где то тут ошибка
			var response = await _client.PostAsync(requestUrl, data);
			var result = await response.Content.ReadAsStringAsync();

			if (response.IsSuccessStatusCode)
			{
				return JsonConvert.DeserializeObject<T>(result);
			}

			throw new Exception(result);
		}

		public static async Task<byte[]> GetFile(string requestUrl)
		{
			SetToken();
			using var client = new HttpClient();
			var response = await _client.GetAsync(requestUrl);
			response.EnsureSuccessStatusCode();
			return await response.Content.ReadAsByteArrayAsync();
		}

		public static async Task<T?> PostRequest<T>(string requestUrl, object model)
		{
			SetToken();

			var json = JsonConvert.SerializeObject(model);
			var data = new StringContent(json, Encoding.UTF8, "application/json");

			var response = await _client.PostAsync(requestUrl, data);
			var result = await response.Content.ReadAsStringAsync();

			if (response.IsSuccessStatusCode)
			{
				return JsonConvert.DeserializeObject<T>(result);
			}

			throw new Exception(result);
		}

		public static async Task<byte[]> PostForFileAsync<T>(string requestUrl, T model)
		{
			SetToken();


			var json = JsonConvert.SerializeObject(model);
			var content = new StringContent(json, Encoding.UTF8, "application/json");

			var response = await _client.PostAsync(requestUrl, content);
			response.EnsureSuccessStatusCode();

			return await response.Content.ReadAsByteArrayAsync();
		}

	}
}
