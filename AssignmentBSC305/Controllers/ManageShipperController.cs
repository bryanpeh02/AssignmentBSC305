using AssignmentBSC305.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AssignmentBSC305.Controllers
{
    public class ManageShipperController : Controller
    {
        private readonly NorthwindContext _db;

        public ManageShipperController(NorthwindContext db)
        {
            _db = db;
        }

        public IActionResult ShipperList()
        {
            var shippers = _db.Shippers.FromSqlRaw("SELECT * FROM Shippers").ToList();
            return View(shippers);
        }

        public IActionResult CreateShipper()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateShipper(Shipper shipper)
        {
            if (ModelState.IsValid)
            {
                _db.Database.ExecuteSqlRaw($"INSERT INTO Shippers (CompanyName, Phone) VALUES ('{shipper.CompanyName}', '{shipper.Phone}')");
                return RedirectToAction("ShipperList");
            }
            return View(shipper);
        }

        public IActionResult EditShipper(int shipperId)
        {
            var shipper = _db.Shippers.FromSqlRaw($"SELECT * FROM Shippers WHERE ShipperID = {shipperId}").FirstOrDefault();
            if (shipper == null)
            {
                return NotFound();
            }
            return View(shipper);
        }

        [HttpPost]
        public IActionResult EditShipper(Shipper shipper)
        {
            if (ModelState.IsValid)
            {
                _db.Database.ExecuteSqlRaw($"UPDATE Shippers SET CompanyName = '{shipper.CompanyName}', Phone = '{shipper.Phone}' WHERE ShipperID = {shipper.ShipperId}");
                return RedirectToAction("ShipperList");
            }
            return View(shipper);
        }

        public IActionResult Details(int shipperId)
        {
            var shipper = _db.Shippers.FromSqlRaw($"SELECT * FROM Shippers WHERE ShipperID = {shipperId}").FirstOrDefault();
            if (shipper == null)
            {
                return NotFound();
            }
            var products = _db.Orders
           .FromSqlRaw($"SELECT * FROM Orders WHERE shipVia = {shipperId}")
             .ToList();
            ViewBag.Orders = products;
            return View(shipper);
        }

        public IActionResult DeleteShipper(int shipperId)
        {
            var shipper = _db.Shippers.FromSqlRaw($"SELECT * FROM Shippers WHERE ShipperID = {shipperId}").FirstOrDefault();
            if (shipper == null)
            {
                return NotFound();
            }

            return View(shipper);
        }

        [HttpPost, ActionName("DeleteShipper")]
        public IActionResult DeleteShipperConfirmed(int shipperId)
        {
            _db.Database.ExecuteSqlRaw($"DELETE FROM [Order Details] WHERE OrderID IN (SELECT OrderID FROM Orders WHERE ShipVia ={shipperId} )");
            _db.Database.ExecuteSqlRaw($"DELETE FROM Orders WHERE ShipVia = {shipperId}");
            _db.Database.ExecuteSqlRaw($"DELETE FROM Shippers WHERE ShipperID = {shipperId}");
            return RedirectToAction("ShipperList");
        }
    }
}
