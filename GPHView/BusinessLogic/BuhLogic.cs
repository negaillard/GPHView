using Contracts.BindingModels;
using Contracts.BusinessLogicContracts;
using Contracts.SearchModels;
using Contracts.StorageContracts;
using Contracts.ViewModels;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
	public class BuhLogic : IBuhLogic
	{
		private readonly ILogger _logger;
		private readonly IBuhStorage _adminStorage;
		public BuhLogic(ILogger<BuhLogic> logger, IBuhStorage adminStorage)
		{
			_logger = logger;
			_adminStorage = adminStorage;
		}

		public bool Create(BuhBindingModel model)
		{
			CheckModel(model);
			if (_adminStorage.Insert(HashPassword(model)) == null)
			{
				_logger.LogWarning("Insert operation failed");
				return false;
			}
			return true;
		}

		public bool Delete(BuhBindingModel model)
		{
			CheckModel(model, false);
			_logger.LogInformation("Delete. Id:{Id}", model.Id);
			if (_adminStorage.Delete(model) == null)
			{
				_logger.LogWarning("Delete operation failed");
				return false;
			}
			return true;
		}

		public BuhViewModel? ReadElement(BuhSearchModel model)
		{
			if (model == null)
			{
				throw new ArgumentNullException(nameof(model));
			}
			_logger.LogInformation("ReadElement. Login:{Login}.Id:{ Id}", model.Login, model.Id);

			var element = _adminStorage.GetElement(new BuhSearchModel
			{
				Login = model.Login,
			});

			if (element == null)
			{
				_logger.LogWarning("ReadElement element not found");
				return null;
			}
			if (!VerifyPassword(model.Password, element.Password))
			{
				return null;
			}
			element.Password = model.Password;
			_logger.LogInformation("ReadElement find. Id:{Id}", element.Id);
			return element;
		}

		public List<BuhViewModel>? ReadList(BuhSearchModel? model)
		{
			_logger.LogInformation("ReadList. Login:{Login}.Id:{ Id}", model?.Login, model?.Id);
			var list = model == null ? _adminStorage.GetFullList() : _adminStorage.GetFilteredList(model);
			if (list == null)
			{
				_logger.LogWarning("ReadList return null list");
				return null;
			}
			_logger.LogInformation("ReadList. Count:{Count}", list.Count);
			return list;
		}

		public bool Update(BuhBindingModel model)
		{
			CheckModel(model);
			if (_adminStorage.Update(model) == null)
			{
				_logger.LogWarning("Update operation failed");
				return false;
			}
			return true;
		}

		private void CheckModel(BuhBindingModel model, bool withParams = true)
		{
			if (model == null)
			{
				throw new ArgumentNullException(nameof(model));
			}
			if (!withParams)
			{
				return;
			}
			if (string.IsNullOrEmpty(model.Login))
			{
				throw new ArgumentNullException("Нет логина",
			   nameof(model.Login));
			}
			if (string.IsNullOrEmpty(model.Password))
			{
				throw new ArgumentNullException("Нет пароля",
			   nameof(model.Password));
			}
			_logger.LogInformation(
				"Login:{ Login}. Password:{ Password}. Id: { Id} ", model.Login, model.Password, model.Id);
			var element = _adminStorage.GetElement(new BuhSearchModel
			{
				Login = model.Login,
			});
			if (element != null && element.Id != model.Id)
			{
				throw new InvalidOperationException("Бухгалтер с таким же логином уже существует");
			}
		}

		public BuhBindingModel HashPassword(BuhBindingModel user)
		{
			if (user == null || string.IsNullOrEmpty(user.Password))
			{
				return user;
			}

			// Генерируем соль
			string salt = BCrypt.Net.BCrypt.GenerateSalt();

			// Хешируем пароль с солью
			user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password, salt);

			return user;
		}
		public bool VerifyPassword(string password, string hashedPasswordFromDB)
		{
			return BCrypt.Net.BCrypt.Verify(password, hashedPasswordFromDB);
		}
	}
}
