using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

namespace GPHWeb
{
	public class APIClient
	{
		private readonly HttpClient _httpClient;
		private readonly IHttpContextAccessor _httpContextAccessor;

		public APIClient(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
		{
			_httpClient = httpClient;
			_httpContextAccessor = httpContextAccessor;

			_httpClient.BaseAddress = new Uri("https://localhost:7135/"); // замени на своё API
			_httpClient.DefaultRequestHeaders.Accept.Clear();
			_httpClient.DefaultRequestHeaders.Accept.Add(
				new MediaTypeWithQualityHeaderValue("application/json"));
		}

		private void SetToken()
		{
			var token = _httpContextAccessor.HttpContext?.Session.GetString("Token");

			_httpClient.DefaultRequestHeaders.Authorization = null;
			if (!string.IsNullOrEmpty(token))
			{
				_httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			}
		}

		public async Task<T?> GetAsync<T>(string url)
		{
			SetToken();
			var response = await _httpClient.GetAsync(url);
			var content = await response.Content.ReadAsStringAsync();
			if (!response.IsSuccessStatusCode)
				throw new Exception(content);
			return JsonConvert.DeserializeObject<T>(content);
		}

		public async Task<T?> PostAsync<T>(string url, object data)
		{
			SetToken();
			var json = JsonConvert.SerializeObject(data);
			var content = new StringContent(json, Encoding.UTF8, "application/json");
			var response = await _httpClient.PostAsync(url, content);
			var result = await response.Content.ReadAsStringAsync();

			if (!response.IsSuccessStatusCode)
				throw new Exception(result);

			return JsonConvert.DeserializeObject<T>(result);
		}

		public async Task<T?> PostAnonymousAsync<T>(string url, object data)
		{
			_httpClient.DefaultRequestHeaders.Authorization = null;

			var json = JsonConvert.SerializeObject(data);
			var content = new StringContent(json, Encoding.UTF8, "application/json");
			var response = await _httpClient.PostAsync(url, content);
			var result = await response.Content.ReadAsStringAsync();

			if (!response.IsSuccessStatusCode)
				throw new Exception(result);

			return JsonConvert.DeserializeObject<T>(result);
		}

		public async Task PutAsync<T>(string url, T model)
		{
			SetToken();
			var json = JsonConvert.SerializeObject(model);
			var content = new StringContent(json, Encoding.UTF8, "application/json");
			var response = await _httpClient.PutAsync(url, content);
			var result = await response.Content.ReadAsStringAsync();

			if (!response.IsSuccessStatusCode)
				throw new Exception(result);
		}

		public async Task DeleteAsync(string url)
		{
			SetToken();
			var response = await _httpClient.DeleteAsync(url);
			var result = await response.Content.ReadAsStringAsync();

			if (!response.IsSuccessStatusCode)
				throw new Exception(result);
		}

		public async Task<byte[]> GetFileAsync(string url)
		{
			SetToken();
			var response = await _httpClient.GetAsync(url);
			response.EnsureSuccessStatusCode();
			return await response.Content.ReadAsByteArrayAsync();
		}

		public async Task<byte[]> PostForFileAsync<T>(string url, T data)
		{
			SetToken();
			var json = JsonConvert.SerializeObject(data);
			var content = new StringContent(json, Encoding.UTF8, "application/json");
			var response = await _httpClient.PostAsync(url, content);
			response.EnsureSuccessStatusCode();
			return await response.Content.ReadAsByteArrayAsync();
		}
	}
}
