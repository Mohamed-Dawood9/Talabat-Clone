using Microsoft.AspNetCore.Mvc;
using Talabat.Core.Entities;
using Talabat.Core.Repositories;

namespace Talabat.DashBoard.Controllers
{
	public class BrandController(IUnitOfWork _unitOfWork) : Controller
	{
		public async Task<IActionResult> Index()
		{
			var brands = await _unitOfWork.Repository<ProductBrand>().GetAllAsync();
			return View(brands);
		}
		public async Task<IActionResult> Create(ProductBrand brand)
		{
			try
			{
				await _unitOfWork.Repository<ProductBrand>().AddAsync(brand);
				await _unitOfWork.Complete();
				return RedirectToAction("Index");
			}
			catch (System.Exception)
			{
				ModelState.AddModelError("Name", "Please enter new name");
				return View("Index", await _unitOfWork.Repository<ProductBrand>().GetAllAsync());
			}
		}
		public async Task<IActionResult> Delete(int id)
		{
			var brand = await _unitOfWork.Repository<ProductBrand>().GetByIdAsync(id);
			_unitOfWork.Repository<ProductBrand>().Delete(brand);
			await _unitOfWork.Complete();
			return RedirectToAction("Index");
		}
	}
}
