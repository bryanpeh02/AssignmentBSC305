using AssignmentBSC305.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AssignmentBSC305.Controllers
{
    public class ManageSupplierController : Controller
    {
        private readonly NorthwindContext _db;

        public ManageSupplierController(NorthwindContext db)
        {
            _db = db;
        }

        public IActionResult SupplierList()
        {
            var suppliers = _db.Suppliers.FromSqlRaw("SELECT * FROM Suppliers").ToList();
            return View(suppliers);
        }

        public IActionResult CreateSupplier()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateSupplier(Supplier supplier)
        {
            if (ModelState.IsValid)
            {
                _db.Database.ExecuteSqlRaw($"INSERT INTO Suppliers (CompanyName, ContactName, ContactTitle, Address, City, Region, PostalCode, Country, Phone, Fax, HomePage) VALUES ('{supplier.CompanyName}', '{supplier.ContactName}', '{supplier.ContactTitle}', '{supplier.Address}', '{supplier.City}', '{supplier.Region}', '{supplier.PostalCode}', '{supplier.Country}', '{supplier.Phone}', '{supplier.Fax}', '{supplier.HomePage}')");
                return RedirectToAction("SupplierList");
            }
            return View(supplier);
        }

        public IActionResult EditSupplier(int supplierId)
        {
            var supplier = _db.Suppliers.FromSqlRaw($"SELECT * FROM Suppliers WHERE SupplierID = {supplierId}").FirstOrDefault();
            if (supplier == null)
            {
                return NotFound();
            }
            return View(supplier);
        }

        [HttpPost]
        public IActionResult EditSupplier(Supplier supplier)
        {
            if (ModelState.IsValid)
            {
                _db.Database.ExecuteSqlRaw($"UPDATE Suppliers SET CompanyName = '{supplier.CompanyName}', ContactName = '{supplier.ContactName}', ContactTitle = '{supplier.ContactTitle}', Address = '{supplier.Address}', City = '{supplier.City}', Region = '{supplier.Region}', PostalCode = '{supplier.PostalCode}', Country = '{supplier.Country}', Phone = '{supplier.Phone}', Fax = '{supplier.Fax}', HomePage = '{supplier.HomePage}' WHERE SupplierID = {supplier.SupplierId}");
                return RedirectToAction("SupplierList");
            }
            return View(supplier);
        }

        public IActionResult Details(int supplierId)
        {
            var supplier = _db.Suppliers.FromSqlRaw($"SELECT * FROM Suppliers WHERE SupplierID = {supplierId}").FirstOrDefault();
            if (supplier == null)
            {
                return NotFound();
            }
            var products = _db.Products
                  .FromSqlRaw($"SELECT * FROM Products WHERE SupplierId = {supplierId}")
                  .ToList();
            ViewBag.Products = products;
            return View(supplier);
        }

        public IActionResult UnlinkProduct(int supplierId, int productId)
        {
            var products = _db.Database.ExecuteSqlRaw($"UPDATE Products SET SupplierId = NULL WHERE ProductId = {productId} AND SupplierId = {supplierId}");
            return RedirectToAction("DeleteSupplier", new { supplierId = supplierId });

        }
        public IActionResult DeleteSupplier(int supplierId)
        {
            var supplier = _db.Suppliers.FromSqlRaw($"SELECT * FROM Suppliers WHERE SupplierID = {supplierId}").FirstOrDefault();
            if (supplier == null)
            {
                return NotFound();
            }
            var products = _db.Products
                 .FromSqlRaw($"SELECT * FROM Products WHERE SupplierId = {supplierId}")
                 .ToList();
            ViewBag.Products = products;
            return View(supplier);
        }

        [HttpPost, ActionName("DeleteSupplier")]
        public IActionResult DeleteSupplierConfirmed(int supplierId)
        {
            //_db.Database.ExecuteSqlRaw($"DELETE FROM Suppliers WHERE SupplierID = {supplierId}");
            //return RedirectToAction("SupplierList");
            try
            {
                var products =_db.Products
                                  .FromSqlRaw($"SELECT * FROM Products WHERE SupplierId = {supplierId}").ToList();
                foreach (var product in products)
                {
                    product.SupplierId = null;
                    _db.Products.Update(product);
                }
                var supplier = _db.Suppliers
                                  .FromSqlRaw($"SELECT * FROM Suppliers WHERE supplierId = {supplierId}").FirstOrDefault();
                if (supplier!= null)
                {
                    _db.Suppliers.Remove(supplier);
                    _db.SaveChanges();
                }
                return RedirectToAction("SupplierList");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"An error occurred while deleting the category: {ex.Message}");
                return RedirectToAction("SupplierList");
            }
        }
    }
}
