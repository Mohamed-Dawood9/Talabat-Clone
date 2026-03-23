using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Talabat.Core.Entities;
using Talabat.Core.Repositories;
using Talabat.DashBoard.Helpers;
using Talabat.DashBoard.Models;

namespace Talabat.DashBoard.Controllers
{
    public class ProductController(IUnitOfWork _unitOfWork , IMapper _mapper) : Controller
    {

        public async Task<IActionResult> Index()
        {
            var products = await _unitOfWork.Repository<Product>().GetAllAsync();
            var mappedProducts = _mapper.Map<IReadOnlyList<Product>, IReadOnlyList<ProductViewModel>>(products);
            return View(mappedProducts);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(ProductViewModel productViewModel)
        {
            if (ModelState.IsValid)
            {
                if (productViewModel.Image != null)
                {
                    productViewModel.PictureUrl = PictureSettings.UploadFile(productViewModel.Image, "products");
                }
                else
                    productViewModel.PictureUrl = "images/products/glazed-donuts.png";
                var mappedProduct = _mapper.Map<ProductViewModel,Product>(productViewModel);
                await _unitOfWork.Repository<Product>().AddAsync(mappedProduct);
                await _unitOfWork.Complete();
                return RedirectToAction("Index");
			}
    
            return View(productViewModel);
        }
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _unitOfWork.Repository<Product>().GetByIdAsync(id);
            var mappedProduct = _mapper.Map<Product,ProductViewModel>(product);
            return View(mappedProduct);
        }
        [HttpPost]
        [HttpPost]
        public async Task<IActionResult> Edit(int id, ProductViewModel productViewModel)
        {
            if (id != productViewModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                if (productViewModel.Image != null)
                {
                    if (productViewModel.PictureUrl != null)
                    {
                        PictureSettings.DeleteFile(productViewModel.PictureUrl, "products");
                    }

                    productViewModel.PictureUrl = PictureSettings.UploadFile(productViewModel.Image, "products");
                }

                var mappedProduct = _mapper.Map<ProductViewModel, Product>(productViewModel);
                _unitOfWork.Repository<Product>().Update(mappedProduct);

                var result = await _unitOfWork.Complete();
                if (result > 0)
                {
                    return RedirectToAction("Index");
                }
            }

            return View(productViewModel);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var product = await _unitOfWork.Repository<Product>().GetByIdAsync(id);
            var mappedProduct = _mapper.Map<Product,ProductViewModel>(product);
            return View(mappedProduct); 
        }
        [HttpPost]
        public async Task<IActionResult>Delete(int id , ProductViewModel productViewModel)
        {
            if (id != productViewModel.Id)
                return NotFound();
            try
            {
                var product = await _unitOfWork.Repository<Product>().GetByIdAsync(id);
                if(product.PictureUrl != null)
                {
                    PictureSettings.DeleteFile(product.PictureUrl, "products");
                }
                _unitOfWork.Repository<Product>().Delete(product);
                await _unitOfWork.Complete();
                return RedirectToAction("Index");
            }
            catch (System.Exception)
            {
                return View(productViewModel);
            }
        }
    }
}
