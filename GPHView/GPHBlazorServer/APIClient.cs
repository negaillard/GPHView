using Contracts.ViewModels;
using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;

namespace GPHBlazorServer
{
	public class APIClient
	{
		private readonly HttpClient _client;

		public string? Token { get; set; }
		public BuhViewModel? Buh { get; set; }

		public APIClient(HttpClient client)
		{
			_client = client;
			_client.DefaultRequestHeaders.Accept.Clear();
			_client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
		}

		private void SetToken()
		{
			_client.DefaultRequestHeaders.Authorization = null;

			if (!string.IsNullOrEmpty(Token))
				_client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token);
		}

		public async Task<T?> GetRequest<T>(string requestUrl)
		{
			SetToken();
			var response = await _client.GetAsync(requestUrl);
			var result = await response.Content.ReadAsStringAsync();

			if (response.IsSuccessStatusCode)
				return JsonConvert.DeserializeObject<T>(result);

			throw new Exception(result);
		}

		public async Task<T?> PostRequest<T>(string requestUrl, object model)
		{
			SetToken();
			var json = JsonConvert.SerializeObject(model);
			var data = new StringContent(json, Encoding.UTF8, "application/json");

			var response = await _client.PostAsync(requestUrl, data);
			var result = await response.Content.ReadAsStringAsync();

			if (response.IsSuccessStatusCode)
				return JsonConvert.DeserializeObject<T>(result);

			throw new Exception(result);
		}

		public async Task<T?> PostAnonymousRequest<T>(string requestUrl, object model)
		{
			_client.DefaultRequestHeaders.Authorization = null;

			var json = JsonConvert.SerializeObject(model);
			var data = new StringContent(json, Encoding.UTF8, "application/json");

			var response = await _client.PostAsync(requestUrl, data);
			var result = await response.Content.ReadAsStringAsync();

			if (response.IsSuccessStatusCode)
				return JsonConvert.DeserializeObject<T>(result);

			throw new Exception(result);
		}

		public async Task PutRequest<T>(string requestUrl, T model)
		{
			SetToken();
			var json = JsonConvert.SerializeObject(model);
			var data = new StringContent(json, Encoding.UTF8, "application/json");

			var response = await _client.PutAsync(requestUrl, data);
			var result = await response.Content.ReadAsStringAsync();

			if (!response.IsSuccessStatusCode)
				throw new Exception(result);
		}

		public async Task DeleteRequest(string requestUrl)
		{
			SetToken();
			var response = await _client.DeleteAsync(requestUrl);
			var result = await response.Content.ReadAsStringAsync();

			if (!response.IsSuccessStatusCode)
				throw new Exception(result);
		}

		public async Task<byte[]> GetFile(string requestUrl)
		{
			SetToken();
			var response = await _client.GetAsync(requestUrl);
			response.EnsureSuccessStatusCode();
			return await response.Content.ReadAsByteArrayAsync();
		}

		public async Task<byte[]> PostForFileAsync<T>(string requestUrl, T model)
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
