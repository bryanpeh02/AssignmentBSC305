using AssignmentBSC305.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AssignmentBSC305.Controllers
{
    public class ManageOrderController : Controller
    {
        private readonly NorthwindContext _db;

        public ManageOrderController(NorthwindContext db)
        {
            _db = db;
        }

        public IActionResult OrderList()
        {
            var orders = _db.Orders.FromSqlRaw("SELECT * FROM Orders").Include(o => o.Customer).Include(o => o.ShipViaNavigation).Include(o => o.Employee).ToList();
            return View(orders);
        }

        public IActionResult CreateOrder()
        {
            ViewBag.CustomerId = new SelectList(_db.Customers.ToList(), "CustomerId", "CustomerId");
            ViewBag.EmployeeId = new SelectList(_db.Employees.ToList(), "EmployeeId", "FirstName");
            ViewBag.ShipVia = new SelectList(_db.Shippers.ToList(), "ShipperId", "CompanyName");
            return View();
        }

        [HttpPost]
        public IActionResult CreateOrder(Order order)
        {

            if (ModelState.IsValid)
            {
                _db.Database.ExecuteSqlRaw($"INSERT INTO Orders (CustomerID, EmployeeID, OrderDate, RequiredDate, ShippedDate, ShipVia, Freight, ShipName, ShipAddress, ShipCity, ShipRegion, ShipPostalCode, ShipCountry) VALUES ('{order.CustomerId}', {order.EmployeeId}, '{order.OrderDate}', '{order.RequiredDate}', '{order.ShippedDate}', '{order.ShipVia}', '{order.Freight}', '{order.ShipName}', '{order.ShipAddress}', '{order.ShipCity}', '{order.ShipRegion}', '{order.ShipPostalCode}', '{order.ShipCountry}')");
                return RedirectToAction("OrderList");
            }
            return View(order);
        }

        public IActionResult EditOrder(int orderId)
        {
            ViewBag.CustomerId = new SelectList(_db.Customers.ToList(), "CustomerId", "CustomerId");
            ViewBag.EmployeeId = new SelectList(_db.Employees.ToList(), "EmployeeId", "FirstName");
            ViewBag.ShipVia = new SelectList(_db.Shippers.ToList(), "ShipperId", "CompanyName");

            var order = _db.Orders.FromSqlRaw($"SELECT * FROM Orders WHERE OrderID = {orderId}").FirstOrDefault();
            if (order == null)
            {
                return NotFound();
            } 
            return View(order);
        }

        [HttpPost]
        public IActionResult EditOrder(Order order)
        {
            if (ModelState.IsValid)
            {
                _db.Database.ExecuteSqlRaw($"UPDATE Orders SET CustomerID = '{order.CustomerId}', EmployeeID = {order.EmployeeId}, OrderDate = '{order.OrderDate}', RequiredDate = '{order.RequiredDate}', ShippedDate = '{order.ShippedDate}', ShipVia = {order.ShipVia}, Freight = {order.Freight}, ShipName = '{order.ShipName}', ShipAddress = '{order.ShipAddress}', ShipCity = '{order.ShipCity}', ShipRegion = '{order.ShipRegion}', ShipPostalCode = '{order.ShipPostalCode}', ShipCountry = '{order.ShipCountry}' WHERE OrderID = {order.OrderId}");
                return RedirectToAction("OrderList");
            }
            return View(order);
        }

        //public IActionResult Details(int orderId)
        //{
        //    //var order = _db.Orders.FromSqlRaw($"SELECT * FROM Orders WHERE OrderID = {orderId}").FirstOrDefault();
        //    //if (order == null)
        //    //{
        //    //    return NotFound();
        //    //}
        //    //return View(order);
        //    var filterlist = _db.OrderDetails.FromSqlRaw($"select * from [Order Details] where OrderID = {orderId}");

        //    return View(filterlist);
        //}
        public IActionResult Details(int orderId)
        {

            var filterlist = _db.OrderDetails
                .FromSqlRaw($"SELECT * FROM [Order Details] WHERE OrderID = {orderId}").Include(o=>o.Order)
                .ToList(); // Convert to a list for iteration

            if (!filterlist.Any())
            {
                return NotFound();
            }

            return View(filterlist);
        }

        //[HttpPost]
        //public IActionResult OrderDetailsDelete(int OrderId, int ProductId)
        //{

        //    _db.Database.ExecuteSqlRaw($"delete from [Order Details] where OrderId = {OrderId} and productId = {ProductId}");

        //    return RedirectToAction("Details", new { OrderId = OrderId });
        //}
        public IActionResult DeleteOrder(int orderId)
        {

            var order = _db.Orders.FromSqlRaw($"SELECT * FROM Orders WHERE OrderID = {orderId}").FirstOrDefault();
            if (order == null)
            {
                return NotFound();
            }
            return View(order);
        }

        [HttpPost, ActionName("DeleteOrder")]
        public IActionResult DeleteOrderConfirmed(int orderId)
        {
            _db.Database.ExecuteSqlRaw($"DELETE FROM [Order Details] WHERE OrderId={orderId}");
            _db.Database.ExecuteSqlRaw($"DELETE FROM Orders WHERE OrderID = {orderId}");
            return RedirectToAction("OrderList");
        }



        //
        public IActionResult ChooseProductToOrder(int OrderId)
        {
            // Fetch the order using FromSqlRaw
            var order = _db.Orders
                .FromSqlRaw($"SELECT * FROM Orders WHERE OrderId = {OrderId}")
                .FirstOrDefault();

            if (order == null)
            {
                return NotFound();
            }

            // Fetch order details using FromSqlRaw
            var orderDetails = _db.OrderDetails
                .FromSqlRaw($@"
          SELECT OrderId, ProductId, Quantity, UnitPrice, Discount
          FROM [Order Details]
             WHERE OrderId = {OrderId}")
                .ToList();

            // Fetch product names for the order details
            var productDetails = orderDetails.Select(od => new
            {
                od.ProductId,
                ProductName = _db.Products
                    .FromSqlRaw($"SELECT * FROM Products WHERE ProductId = {od.ProductId}")
                    .FirstOrDefault()?.ProductName,
                od.Quantity,
                od.UnitPrice
            });

            ViewBag.OrderId = order.OrderId;
            ViewBag.CustomerId = order.CustomerId;
            ViewBag.OrderDetails = productDetails;

            return View();
        }
        [HttpPost]
        public IActionResult AddProductToOrder(int OrderId, int ProductId, short Quantity)
        {
            // Fetch the product using FromSqlRaw
            var product = _db.Products
                .FromSqlRaw($"SELECT * FROM Products WHERE ProductId = {ProductId}")
                .FirstOrDefault();

            if (product == null)
            {
                return NotFound("Product not found.");
            }

            // Check if the order detail already exists
            var orderDetail = _db.OrderDetails
                .FromSqlRaw($"SELECT * FROM [Order Details] WHERE OrderId = {OrderId} AND ProductId = {ProductId}")
                .FirstOrDefault();

            if (orderDetail != null)
            {
                // Update the quantity if the product is already in the order
                orderDetail.Quantity += Quantity;
                _db.SaveChanges();
            }
            else
            {
                // Insert a new order detail
                _db.Database.ExecuteSqlRaw($@"
            INSERT INTO [Order Details] (OrderId, ProductId, Quantity, UnitPrice)
            VALUES ({OrderId}, {ProductId}, {Quantity}, {product.UnitPrice ?? 0})");
            }

            return Ok("Product added to order successfully.");
        }

        public IActionResult GetProductList()
        {
            var data = _db.Products.FromSqlRaw("select * from products");
            return Json(data);
        }

    }
}
