using Microsoft.AspNetCore.Mvc;
using Project.BLL.ManagerServices.Abstracts;
using Project.COREMVC.Models.PageVms;
using X.PagedList;

namespace Project.COREMVC.Controllers
{
    public class ShoppingController : Controller
    {
        readonly ICategoryManager _categoryManager;
        readonly IProductManager _productManager;

        public ShoppingController(ICategoryManager categoryManager, IProductManager productManager)
        {
            _categoryManager = categoryManager;
            _productManager = productManager;
        }

        public IActionResult Index(int? page, int? categoryID)
        {
            ShoppingPageVM spVm = new ShoppingPageVM()
            {
                Products = categoryID == null ? _productManager.GetActives().ToPagedList(page ?? 1,5) : 
                _productManager.Where(x => x.CategoryID == categoryID).ToPagedList(page ?? 1,5),

                Categories = _categoryManager.GetActives()
            };

            if (categoryID != null) TempData["catID"] = categoryID;

            return View(spVm);
        }
    }
}
