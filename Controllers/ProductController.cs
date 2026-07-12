using DapperRepo.Models;
using DapperRepo.Repository.Infra;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DapperRepo.Controllers
{
    public class ProductController(IProductRepository _product) : Controller
    {
        // GET: ProductController
        public async Task<ActionResult> Index()
        {
            var result = await _product.GetAllAsync();
            return View(result);
        }

        public async Task<ActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> Create(Product reqInfo)
        {
            await _product.CreateAsync(reqInfo);
            return RedirectToAction(nameof(Index));
        }

        public async Task<ActionResult> Edit(int id)
        {
            var result = await _product.GetByIdAsync(id);
            return View(result);
        }

        [HttpPost]
        public async Task<ActionResult> Edit(Product reqInfo)
        {
            await _product.UpdateAsync(reqInfo);
            return RedirectToAction(nameof(Index));
        }

        [HttpDelete]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _product.GetByIdAsync(id);
            return View(result);
        }

        [HttpPost]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            await _product.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
       
    }
}
