using AssignmentBSC305.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AssignmentBSC305.Controllers
{
    public class ManageCustomerController : Controller
    {
        private readonly NorthwindContext _db;

        public ManageCustomerController(NorthwindContext db)
        {
            _db = db;
        }

        public IActionResult CustomerList()
        {
            var customers = _db.Customers.FromSqlRaw("SELECT * FROM Customers").ToList();
            return View(customers);
        }

        public IActionResult CreateCustomer()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateCustomer(Customer customer)
        {
            if (ModelState.IsValid)
            {
                _db.Database.ExecuteSqlRaw($"INSERT INTO Customers (CustomerID, CompanyName, ContactName, ContactTitle, Address, City, Region, PostalCode, Country, Phone, Fax) VALUES ('{customer.CustomerId}', '{customer.CompanyName}', '{customer.ContactName}', '{customer.ContactTitle}', '{customer.Address}', '{customer.City}', '{customer.Region}', '{customer.PostalCode}', '{customer.Country}', '{customer.Phone}', '{customer.Fax}')");
                return RedirectToAction("CustomerList");
            }
            return View(customer);
        }

        public IActionResult EditCustomer(string customerId)
        {
            var customer = _db.Customers.FromSqlRaw($"SELECT * FROM Customers WHERE CustomerID = '{customerId}'").FirstOrDefault();
            if (customer == null)
            {
                return NotFound();
            }
            return View(customer);
        }

        [HttpPost]
        public IActionResult EditCustomer(Customer customer)
        {
            if (ModelState.IsValid)
            {
                _db.Database.ExecuteSqlRaw($"UPDATE Customers SET CompanyName = '{customer.CompanyName}', ContactName = '{customer.ContactName}', ContactTitle = '{customer.ContactTitle}', Address = '{customer.Address}', City = '{customer.City}', Region = '{customer.Region}', PostalCode = '{customer.PostalCode}', Country = '{customer.Country}', Phone = '{customer.Phone}', Fax = '{customer.Fax}' WHERE CustomerID = '{customer.CustomerId}'");
                return RedirectToAction("CustomerList");
            }
            return View(customer);
        }

        public IActionResult Details(string customerId)
        {
            var customer = _db.Customers.FromSqlRaw($"SELECT * FROM Customers WHERE CustomerID = '{customerId}'").FirstOrDefault();
            if (customer == null)
            {
                return NotFound();
            }
            return View(customer);
        }

        public IActionResult DeleteCustomer(string customerId)
        {
            var customer = _db.Customers.FromSqlRaw($"SELECT * FROM Customers WHERE CustomerID = '{customerId}'").FirstOrDefault();
            if (customer == null)
            {
                return NotFound();
            }
            return View(customer);
        }

        [HttpPost, ActionName("DeleteCustomer")]
        public IActionResult DeleteCustomerConfirmed(string customerId)
        {
            _db.Database.ExecuteSqlRaw($"DELETE FROM [Order Details] WHERE OrderID IN (SELECT OrderID FROM Orders WHERE CUSTOMERID ='{customerId}' )");
            _db.Database.ExecuteSqlRaw($"DELETE FROM ORDERS WHERE CUSTOMERID = '{customerId}'");
            _db.Database.ExecuteSqlRaw($"DELETE FROM Customers WHERE CustomerID = '{customerId}'");
            return RedirectToAction("CustomerList");
        }
    }
}
