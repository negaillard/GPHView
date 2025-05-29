using GPHTelegramBot;

class Program
{
	static async Task Main()
	{
		var botToken = "7845853198:AAH4lwqQfuFw57TTNfK__Wbsd0OVltAhSwE";
		var baseApiUrl = "https://localhost:7135/"; // заменить на ваш адрес

		var httpClient = new HttpClient();
		var apiClient = new APIClient(httpClient);

		var bot = new Bot(botToken, apiClient);
		await bot.StartAsync();

		Console.ReadLine();
	}
}