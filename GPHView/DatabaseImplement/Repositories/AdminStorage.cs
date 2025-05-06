using Contracts.BindingModels;
using Contracts.SearchModels;
using Contracts.StorageContracts;
using Contracts.ViewModels;
using DatabaseImplement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseImplement.Implements
{
	/// делаем все в бухглатере и ставим флаг
	//public class AdminStorage : IAdminStorage
	//{
	//	public AdminViewModel? Delete(AdminBindingModel model)
	//	{
	//		using var context = new GPHDatabase();
	//		var element = context.Admins.FirstOrDefault(rec => rec.Id == model.Id);
	//		if (element != null)
	//		{
	//			context.Admins.Remove(element);
	//			context.SaveChanges();
	//			return element.GetViewModel;
	//		}
	//		return null;
	//	}

	//	public AdminViewModel? GetElement(AdminSearchModel model)
	//	{
	//		if (string.IsNullOrEmpty(model.Login) &&
	//		   !model.Id.HasValue)
	//		{
	//			return null;
	//		}
	//		using var context = new GPHDatabase();
	//		return context.Admins
	//		.FirstOrDefault(x => (!model.Id.HasValue || x.Id == model.Id) && 
	//							 (string.IsNullOrEmpty(model.Login) || x.Login == model.Login) &&
	//							 (string.IsNullOrEmpty(model.Password) || x.Password == model.Password))
	//		?.GetViewModel;
	//	}

	//	public List<AdminViewModel> GetFilteredList(AdminSearchModel model)
	//	{
	//		if (string.IsNullOrEmpty(model.Login) && string.IsNullOrEmpty(model.Password))
	//		{
	//			return new();
	//		}
	//		using var context = new GPHDatabase();
	//		return context.Admins
	//		.Where(x =>  (string.IsNullOrEmpty(model.Login) || x.Login.Contains(model.Login)) &&
	//					 (string.IsNullOrEmpty(model.Password) || x.Login.Contains(model.Password)))
	//	   .Select(x => x.GetViewModel)
	//	   .ToList();
	//	}

	//	public List<AdminViewModel> GetFullList()
	//	{
	//		using var context = new GPHDatabase();
	//		return context.Admins
	//		.Select(x => x.GetViewModel)
	//		.ToList();
	//	}

	//	public AdminViewModel? Insert(AdminBindingModel model)
	//	{
	//		var newAdmin = Admin.Create(model);
	//		if (newAdmin == null)
	//		{
	//			return null;
	//		}
	//		using var context = new GPHDatabase();
	//		context.Admins.Add(newAdmin);
	//		context.SaveChanges();
	//		return newAdmin.GetViewModel;
	//	}

	//	public AdminViewModel? Update(AdminBindingModel model)
	//	{
	//		using var context = new GPHDatabase();
	//		var admin = context.Admins.FirstOrDefault(x => x.Id == model.Id);
	//		if (admin == null)
	//		{
	//			return null;
	//		}
	//		admin.Update(model);
	//		context.SaveChanges();
	//		return admin.GetViewModel;
	//	}
	//}
}
