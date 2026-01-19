using AssignmentBSC305.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AssignmentBSC305.Controllers
{
    public class ManageOrderDetailController : Controller
    {
        private readonly NorthwindContext _db;

        public ManageOrderDetailController(NorthwindContext db)
        {
            _db = db;
        }

        public IActionResult OrderDetailList()
        {
            var orderDetails = _db.OrderDetails.FromSqlRaw("SELECT * FROM [Order Details]").ToList();
            return View(orderDetails);
        }

        public IActionResult CreateOrderDetail()
        {
            ViewBag.OrderId = new SelectList(_db.Orders.ToList(), "OrderId", "OrderId");
            ViewBag.ProductId = new SelectList(_db.Products.ToList(), "ProductId", "ProductName");

            return View();
        }

        [HttpPost]
        public IActionResult CreateOrderDetail(OrderDetail orderDetail)
        {

            var id = orderDetail.OrderId;
            if (ModelState.IsValid)
            {
                _db.Database.ExecuteSqlRaw($"INSERT INTO [Order Details] (OrderID, ProductID, UnitPrice, Quantity, Discount) VALUES ({id}, {orderDetail.ProductId}, {orderDetail.UnitPrice}, {orderDetail.Quantity}, {orderDetail.Discount})");
                return RedirectToAction("OrderDetailList");
            }
            return View(orderDetail);
        }

        public IActionResult EditOrderDetail(int orderId, int productId)
        {
            var orderDetail = _db.OrderDetails.FromSqlRaw($"SELECT * FROM [Order Details] WHERE OrderID = {orderId} AND ProductID = {productId}").FirstOrDefault();
            if (orderDetail == null)
            {
                return NotFound();
            }
            return View(orderDetail);
        }

        [HttpPost]
        public IActionResult EditOrderDetail(OrderDetail orderDetail)
        {
            if (ModelState.IsValid)
            {
                _db.Database.ExecuteSqlRaw($"UPDATE [Order Details] SET UnitPrice = {orderDetail.UnitPrice}, Quantity = {orderDetail.Quantity}, Discount = {orderDetail.Discount} WHERE OrderID = {orderDetail.OrderId} AND ProductID = {orderDetail.ProductId}");
                return RedirectToAction("OrderDetailList");
            }
            return View(orderDetail);
        }

        public IActionResult Details(int orderId, int productId)
        {
            var orderDetail = _db.OrderDetails.FromSqlRaw($"SELECT * FROM [Order Details] WHERE OrderID = {orderId} AND ProductID = {productId}").FirstOrDefault();
            if (orderDetail == null)
            {
                return NotFound();
            }
            return View(orderDetail);
        }

        public IActionResult DeleteOrderDetail(int orderId, int productId)
        {
            var orderDetail = _db.OrderDetails.FromSqlRaw($"SELECT * FROM [Order Details] WHERE OrderID = {orderId} AND ProductID = {productId}").FirstOrDefault();
            if (orderDetail == null)
            {
                return NotFound();
            }
            return View(orderDetail);
        }

        [HttpPost, ActionName("DeleteOrderDetail")]
        public IActionResult DeleteOrderDetailConfirmed(int orderId, int productId)
        {
            _db.Database.ExecuteSqlRaw($"DELETE FROM [Order Details] WHERE OrderID = {orderId} AND ProductID = {productId}");
            return RedirectToAction("OrderDetailList");
        }
    }
}
