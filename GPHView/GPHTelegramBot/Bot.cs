//using Contracts.SearchModels;
using GPHTelegramBot.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;


namespace GPHTelegramBot
{
	public class Bot
	{
		private readonly TelegramBotClient _bot;
		private readonly APIClient _apiClient;

		private readonly Dictionary<long, string> _loginStages = new();
		private readonly Dictionary<long, string> _loginTemp = new();
		private readonly Dictionary<long, string> _reportStage = new();
		private readonly Dictionary<long, DateTime> _startDates = new();
		private readonly Dictionary<long, DateTime> _endDates = new();
		private readonly Dictionary<long, Dictionary<string, int>> _availableFacs = new();
		private readonly Dictionary<long, DateTime> _kafStartDates = new();
		private readonly Dictionary<long, DateTime> _kafEndDates = new();
		private readonly Dictionary<long, int> _selectedFacultyIds = new();
		private readonly Dictionary<long, Dictionary<string, int>> _availableKafs = new();

		private readonly Dictionary<long, string> _workerFullNames = new();
		private readonly Dictionary<long, DateTime> _workerStartDates = new();
		private readonly Dictionary<long, DateTime> _workerEndDates = new();

		public Bot(string botToken, APIClient apiClient)
		{
			_bot = new TelegramBotClient(botToken);
			_apiClient = apiClient;
		}

		public Task StartAsync()
		{
			_bot.StartReceiving(OnUpdate, OnError);
			Console.WriteLine("🤖 Бот запущен...");
			return Task.CompletedTask;
		}

		private async Task OnUpdate(ITelegramBotClient client, Update update, CancellationToken cancellationToken)
		{
			if (update.Message is not { } message) return;
			var chatId = message.Chat.Id;


			if (message.Text == "/start")
			{
				await client.SendTextMessageAsync(chatId, "Привет! Используй команду /login для авторизации.");
				return;
			}

			if (message.Text == "/login")
			{
				_loginStages[chatId] = "awaiting_login";
				await client.SendTextMessageAsync(chatId, "Введите логин:");
				return;
			}

			if (_loginStages.TryGetValue(chatId, out var stage))
			{
				if (stage == "awaiting_login")
				{
					_loginTemp[chatId] = message.Text;
					_loginStages[chatId] = "awaiting_password";
					await client.SendTextMessageAsync(chatId, "Введите пароль:");
					return;
				}
				else if (stage == "awaiting_password")
				{
					var login = _loginTemp[chatId];
					var password = message.Text;

					try
					{
						var (success, token, buh) = await _apiClient.LoginAsync(login, password);
						if (success)
						{
							UserSessionService.SetSession(chatId, token!, buh!);
							await client.SendTextMessageAsync(chatId, $"✅ Успешная авторизация!\nID: {buh.Id}");
							await SendReportMenu(chatId);
						}
						else
						{
							await client.SendTextMessageAsync(chatId, "❌ Неверный логин или пароль.");
						}
					}
					catch (Exception ex)
					{
						await client.SendTextMessageAsync(chatId, $"⚠ Ошибка: {ex.Message}");
					}

					_loginStages.Remove(chatId);
					_loginTemp.Remove(chatId);
					return;
				}
			}

			if (message.Text == "📊 Отчёт по факультету")
			{
				_reportStage[chatId] = "report_fac";
				await _bot.SendTextMessageAsync(chatId, "Введите дату начала (в формате ГГГГ-ММ-ДД):");
				return;
			}
			else if (message.Text == "🏛️ Отчёт по кафедре")
			{
				_reportStage[chatId] = "report_kaf";
				await _bot.SendTextMessageAsync(chatId, "Введите дату начала (в формате ГГГГ-ММ-ДД):");
				return;
			}
			else if (message.Text == "👤 Отчёт по работнику")
			{
				_reportStage[chatId] = "report_worker";
				await _bot.SendTextMessageAsync(chatId, "Введите полное имя работника:");
				return;
			}


			if (_reportStage.TryGetValue(chatId, out var stage1))
			{
				if (stage1 == "report_fac")
				{
					if (DateTime.TryParse(message.Text, out var startDate))
					{
						_startDates[chatId] = startDate;
						_reportStage[chatId] = "report_fac_end";
						await _bot.SendTextMessageAsync(chatId, "Введите дату окончания (в формате ГГГГ-ММ-ДД):");
					}
					else
					{
						await _bot.SendTextMessageAsync(chatId, "Неверный формат даты. Попробуйте ещё раз:");
					}
					return;
				}

				if (stage1 == "report_fac_end")
				{
					if (DateTime.TryParse(message.Text, out var endDate))
					{
						var startDate = _startDates[chatId];
						if (endDate < startDate)
						{
							await _bot.SendTextMessageAsync(chatId, "❌ Дата окончания не может быть раньше даты начала. Введите корректную дату окончания:");
							return;
						}

						_endDates[chatId] = endDate;
						_reportStage[chatId] = "report_fac_faculty";

						// Загружаем факультеты с API
						var token = UserSessionService.GetToken(chatId);
						try
						{
							var faculties = await _apiClient.GetAsync<List<FacViewModel>>("api/Fac", token);
							if (faculties == null || faculties.Count == 0)
							{
								await _bot.SendTextMessageAsync(chatId, "❌ Не удалось загрузить список факультетов.");
								return;
							}

							// Сохраняем id-name словарь в память
							_availableFacs[chatId] = faculties.ToDictionary(f => f.Name, f => f.Id);

							var keyboard = new ReplyKeyboardMarkup(
								faculties.Select(f => new[] { new KeyboardButton(f.Name) }).ToArray())
							{
								ResizeKeyboard = true,
								OneTimeKeyboard = true
							};

							await _bot.SendTextMessageAsync(chatId, "Выберите факультет:", replyMarkup: keyboard);
						}
						catch (Exception ex)
						{
							await _bot.SendTextMessageAsync(chatId, $"Ошибка при получении факультетов: {ex.Message}");
						}
					}
					else
					{
						await _bot.SendTextMessageAsync(chatId, "Неверный формат даты. Попробуйте ещё раз:");
					}
					return;
				}

				if (stage1 == "report_fac_faculty")
				{
					if (_availableFacs.TryGetValue(chatId, out var map) && map.TryGetValue(message.Text, out var facId))
					{
						var start = _startDates[chatId];
						var end = _endDates[chatId];

						var requestModel = new Models.FacSearchModel
						{
							Id = facId,
							DateFrom = start,
							DateTo = end,
							Name = message.Text,
						};

						var token = UserSessionService.GetToken(chatId);

						try
						{
							var fileBytes = await _apiClient.PostForFileAsync("api/Report/byKaf", requestModel, token);
							var fileName = $"report_faculty_{facId}.pdf";

							using var stream = new MemoryStream(fileBytes);

							await _bot.SendDocumentAsync(
								chatId,
								new InputFileStream(stream, fileName),
								caption: "📄 Ваш отчёт");

							// Очистка состояния
							_reportStage.Remove(chatId);
							_startDates.Remove(chatId);
							_endDates.Remove(chatId);
							_availableFacs.Remove(chatId);
						}
						catch (Exception ex)
						{
							await _bot.SendTextMessageAsync(chatId, $"❌ Ошибка при генерации отчёта: {ex.Message}");
						}
					}
					else
					{
						await _bot.SendTextMessageAsync(chatId, "❌ Некорректный выбор факультета. Попробуйте ещё раз.");
					}
					await SendReportMenu(chatId);
					return;
				}
			}

			if (_reportStage.TryGetValue(chatId, out var stage2))
			{
				if (stage2 == "report_kaf")
				{
					if (DateTime.TryParse(message.Text, out var date))
					{

						_kafStartDates[chatId] = date;
						_reportStage[chatId] = "report_kaf_end";
						await _bot.SendTextMessageAsync(chatId, "Введите дату окончания (ГГГГ-ММ-ДД):");
					}
					else
					{
						await _bot.SendTextMessageAsync(chatId, "Неверный формат даты. Повторите:");
					}
					return;
				}

				if (stage2 == "report_kaf_end")
				{
					if (DateTime.TryParse(message.Text, out var dateEnd))
					{
						var startDate = _kafStartDates[chatId];
						if (dateEnd < startDate)
						{
							await _bot.SendTextMessageAsync(chatId, "❌ Дата окончания не может быть раньше даты начала. Введите корректную дату окончания:");
							return;
						}

						_kafEndDates[chatId] = dateEnd;
						_reportStage[chatId] = "report_kaf_faculty";

						// Загружаем факультеты
						var token = UserSessionService.GetToken(chatId);
						var faculties = await _apiClient.GetAsync<List<FacViewModel>>("api/Fac", token);
						_availableFacs[chatId] = faculties.ToDictionary(f => f.Name, f => f.Id);

						var keyboard = new ReplyKeyboardMarkup(
							faculties.Select(f => new[] { new KeyboardButton(f.Name) }).ToArray())
						{
							ResizeKeyboard = true,
							OneTimeKeyboard = true
						};

						await _bot.SendTextMessageAsync(chatId, "Выберите факультет:", replyMarkup: keyboard);
					}
					else
					{
						await _bot.SendTextMessageAsync(chatId, "Неверный формат даты. Повторите:");
					}
					return;
				}

				if (stage2 == "report_kaf_faculty")
				{
					if (_availableFacs.TryGetValue(chatId, out var facMap) && facMap.TryGetValue(message.Text, out var facId))
					{
						_selectedFacultyIds[chatId] = facId;
						_reportStage[chatId] = "report_kaf_kafedra";

						// Загружаем кафедры по факультету
						var token = UserSessionService.GetToken(chatId);
						var kafs = await _apiClient.GetAsync<List<KafViewModel>>($"api/Kaf/ByFacId/{facId}", token);
						_availableKafs[chatId] = kafs.ToDictionary(k => k.Name, k => k.Id);

						var keyboard = new ReplyKeyboardMarkup(
							kafs.Select(k => new[] { new KeyboardButton(k.Name) }).ToArray())
						{
							ResizeKeyboard = true,
							OneTimeKeyboard = true
						};

						await _bot.SendTextMessageAsync(chatId, "Выберите кафедру:", replyMarkup: keyboard);
					}
					else
					{
						await _bot.SendTextMessageAsync(chatId, "❌ Неверный факультет. Повторите:");
					}
					return;
				}

				if (stage2 == "report_kaf_kafedra")
				{
					if (_availableKafs.TryGetValue(chatId, out var kafMap) && kafMap.TryGetValue(message.Text, out var kafId))
					{
						var token = UserSessionService.GetToken(chatId);
						var requestModel = new Models.KafSearchModel
						{
							Id = kafId,
							DateFrom = _kafStartDates[chatId],
							DateTo = _kafEndDates[chatId],
							Name = message.Text,
						};

						try
						{
							var file = await _apiClient.PostForFileAsync("api/Report/byNap", requestModel, token);
							var fileName = $"report_kaf_{kafId}.pdf";

							using var stream = new MemoryStream(file);
							await _bot.SendDocumentAsync(
								chatId,
								new InputFileStream(stream, fileName),
								caption: "🏛️ Ваш отчёт по кафедре");

							// Очистка
							_reportStage.Remove(chatId);
							_kafStartDates.Remove(chatId);
							_kafEndDates.Remove(chatId);
							_selectedFacultyIds.Remove(chatId);
							_availableKafs.Remove(chatId);
						}
						catch (Exception ex)
						{
							await _bot.SendTextMessageAsync(chatId, $"❌ Ошибка: {ex.Message}");
						}
					}
					else
					{
						await _bot.SendTextMessageAsync(chatId, "❌ Неверный выбор кафедры. Повторите:");
					}
					await SendReportMenu(chatId);
					return;
				}
			}

			if (_reportStage.TryGetValue(chatId, out var stage3))
			{
				if (stage3 == "report_worker")
				{
					_workerFullNames[chatId] = message.Text;
					_reportStage[chatId] = "report_worker_start";
					await _bot.SendTextMessageAsync(chatId, "Введите дату начала (ГГГГ-ММ-ДД):");
					return;
				}

				if (stage3 == "report_worker_start")
				{
					if (DateTime.TryParse(message.Text, out var dateStart))
					{
						_workerStartDates[chatId] = dateStart;
						_reportStage[chatId] = "report_worker_end";
						await _bot.SendTextMessageAsync(chatId, "Введите дату окончания (ГГГГ-ММ-ДД):");
					}
					else
					{
						await _bot.SendTextMessageAsync(chatId, "Неверный формат даты. Повторите:");
					}
					return;
				}

				if (stage3 == "report_worker_end")
				{
					if (DateTime.TryParse(message.Text, out var dateEnd))
					{
						var startDate = _workerStartDates[chatId];
						if (dateEnd < startDate)
						{
							await _bot.SendTextMessageAsync(chatId, "❌ Дата окончания не может быть раньше даты начала. Повторите ввод:");
							return;
						}

						var token = UserSessionService.GetToken(chatId);
						var encoded = Uri.EscapeDataString(_workerFullNames[chatId]);
						var worker = await _apiClient.GetAsync<WorkerViewModel>($"api/worker/getbyname?name={encoded}", token);
						if (worker == null)
						{
							await _bot.SendTextMessageAsync(chatId, "Сотрудник не найден");
							return;
						}
						var model = new Models.WorkerReportSearchModel
						{
							WorkerId = worker.Id,
							WorkerName = _workerFullNames[chatId],
							StartDate = _workerStartDates[chatId],
							EndDate = dateEnd
						};

						

						try
						{
							var file = await _apiClient.PostForFileAsync("api/Report/byWorker", model, token);
							var fileName = $"report_worker_{DateTime.Now:yyyyMMddHHmm}.pdf";

							using var stream = new MemoryStream(file);
							await _bot.SendDocumentAsync(
								chatId,
								new InputFileStream(stream, fileName),
								caption: "👤 Ваш отчёт по работнику");

							// Очистка
							_reportStage.Remove(chatId);
							_workerFullNames.Remove(chatId);
							_workerStartDates.Remove(chatId);
							_workerEndDates.Remove(chatId);
						}
						catch (Exception ex)
						{
							await _bot.SendTextMessageAsync(chatId, $"❌ Ошибка при генерации отчёта: {ex.Message}");
						}
					}
					else
					{
						await _bot.SendTextMessageAsync(chatId, "Неверный формат даты. Повторите:");
					}
					await SendReportMenu(chatId);
					return;
				}
			}

			if (message.Text == "/logout")
			{
				UserSessionService.ClearSession(chatId);
				await client.SendTextMessageAsync(chatId, "Вы вышли из системы. До свидания!");
				return;
			}


			await client.SendTextMessageAsync(chatId, "Я не понимаю эту команду. Используйте /login.");
		}

		private Task OnError(ITelegramBotClient botClient, Exception exception, CancellationToken cancellationToken)
		{
			Console.WriteLine($"❗ Ошибка: {exception.Message}");
			return Task.CompletedTask;
		}

		private async Task SendReportMenu(long chatId)
		{
			var keyboard = new ReplyKeyboardMarkup(new[]
				{
					new KeyboardButton[] { "📊 Отчёт по факультету" },
					new KeyboardButton[] { "🏛️ Отчёт по кафедре" },
					new KeyboardButton[] { "👤 Отчёт по работнику" }
				})
			{
				ResizeKeyboard = true,
				OneTimeKeyboard = true
			};

			await _bot.SendTextMessageAsync(
				chatId: chatId,
				text: "Выберите тип отчёта:",
				replyMarkup: keyboard);
		}

	}
}
