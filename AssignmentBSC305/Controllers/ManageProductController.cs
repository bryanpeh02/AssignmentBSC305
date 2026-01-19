using AssignmentBSC305.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace AssignmentBSC305.Controllers
{
    public class ManageProductController : Controller
    {
        private readonly NorthwindContext _db;

        public ManageProductController(NorthwindContext db)
        {
            _db = db;
        }

        public IActionResult ProductList()
        {
            var data = _db.Products.FromSqlRaw("SELECT * FROM Products").Include(p => p.Category).Include(p => p.Supplier).ToList();

            return View(data);
        }

        public IActionResult CreateProduct()
        {
            ViewBag.SupplierId = new SelectList(_db.Suppliers.ToList(), "SupplierId", "CompanyName");
            ViewBag.CategoryId = new SelectList(_db.Categories.ToList(), "CategoryId", "CategoryName");
            return View();
        }

        [HttpPost]
        public IActionResult CreateProduct(Product product)
        {
            if (ModelState.IsValid)
            {
                _db.Database.ExecuteSqlRaw($"INSERT INTO Products (ProductName, SupplierID, CategoryID, QuantityPerUnit, UnitPrice, UnitsInStock, Discontinued) VALUES ('{product.ProductName}', {product.SupplierId}, {product.CategoryId}, '{product.QuantityPerUnit}', {product.UnitPrice}, {product.UnitsInStock},{(product.Discontinued ? 1 : 0)})");
                return RedirectToAction("ProductList");
            }
            return View(product);
        }

        public IActionResult EditProduct(int productId)
        {
            ViewBag.SupplierId = new SelectList(_db.Suppliers.ToList(), "SupplierId", "CompanyName");
            ViewBag.CategoryId = new SelectList(_db.Categories.ToList(), "CategoryId", "CategoryName");

            var product = _db.Products.FromSqlRaw($"SELECT * FROM Products WHERE ProductID = {productId}").FirstOrDefault();
            return View(product);
        }

        [HttpPost]
        public IActionResult EditProduct(Product product)
        {
            if (ModelState.IsValid)
            {
                //_db.Database.ExecuteSqlRaw($"UPDATE Products SET ProductName = '{product.ProductName}', SupplierID = {product.SupplierId}, CategoryID = {product.CategoryId}, QuantityPerUnit = '{product.QuantityPerUnit}', UnitPrice = {product.UnitPrice}, UnitsInStock = {product.UnitsInStock}, UnitsOnOrder = {product.UnitsOnOrder}, ReorderLevel = {product.ReorderLevel}, Discontinued = {product.Discontinued} WHERE ProductID = {product.ProductId}");
                _db.Database.ExecuteSqlRaw($"UPDATE Products SET ProductName = '{product.ProductName}', SupplierID = {product.SupplierId}, CategoryID = {product.CategoryId}, QuantityPerUnit = '{product.QuantityPerUnit}', UnitPrice = {product.UnitPrice}, UnitsInStock = {product.UnitsInStock}, Discontinued = {(product.Discontinued ? 1 : 0)} WHERE ProductID = {product.ProductId}");
                return RedirectToAction("ProductList");
            }
            return View(product);
        }

        public IActionResult Details(int productId)
        {
            var product = _db.Products.FromSqlRaw($"SELECT * FROM Products WHERE ProductID = {productId}").FirstOrDefault();
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        public IActionResult DeleteProduct(int productId)
        {
            var product = _db.Products.FromSqlRaw($"SELECT * FROM Products WHERE ProductID = {productId}").Include(p => p.Category).Include(p => p.Supplier).FirstOrDefault();
            if (product == null)
            {
                return NotFound();
            }
           return View(product);
        }

        [HttpPost, ActionName("DeleteProduct")]
        public IActionResult DeleteProductConfirmed(int productId)
        {
            //_db.Database.ExecuteSqlRaw($"DELETE FROM Products WHERE ProductID = {productId}");
            //return RedirectToAction("ProductList");
            try
            {
                _db.Database.ExecuteSqlRaw($"DELETE FROM [Order Details] WHERE ProductID = {productId}");
                _db.Database.ExecuteSqlRaw($"DELETE FROM Products WHERE ProductID = {productId}");

                return RedirectToAction("ProductList");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"An error occurred while deleting the product: {ex.Message}");
                return RedirectToAction(nameof(ProductList));
            }
        }
    }
}
