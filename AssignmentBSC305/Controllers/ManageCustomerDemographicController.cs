using AssignmentBSC305.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AssignmentBSC305.Controllers
{
    public class ManageCustomerDemographicController : Controller
    {
        private readonly NorthwindContext _db;

        public ManageCustomerDemographicController(NorthwindContext db)
        {
            _db = db;
        }

        public IActionResult CustomerDemographicList()
        {
            var customerDemographics = _db.CustomerDemographics.FromSqlRaw("SELECT * FROM CustomerDemographics").ToList();
            return View(customerDemographics);
        }

        public IActionResult CreateCustomerDemographic()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateCustomerDemographic(CustomerDemographic customerDemographic)
        {
            if (ModelState.IsValid)
            {
                _db.Database.ExecuteSqlRaw($"INSERT INTO CustomerDemographics (CustomerTypeID, CustomerDesc) VALUES ('{customerDemographic.CustomerTypeId}', '{customerDemographic.CustomerDesc}')");
                return RedirectToAction("CustomerDemographicList");
            }
            return View(customerDemographic);
        }

        public IActionResult EditCustomerDemographic(string customerTypeId)
        {
            var customerDemographic = _db.CustomerDemographics.FromSqlRaw($"SELECT * FROM CustomerDemographics WHERE CustomerTypeID = '{customerTypeId}'").FirstOrDefault();
            if (customerDemographic == null)
            {
                return NotFound();
            }
            return View(customerDemographic);
        }

        [HttpPost]
        public IActionResult EditCustomerDemographic(CustomerDemographic customerDemographic)
        {
            if (ModelState.IsValid)
            {
                _db.Database.ExecuteSqlRaw($"UPDATE CustomerDemographics SET CustomerDesc = '{customerDemographic.CustomerDesc}' WHERE CustomerTypeID = '{customerDemographic.CustomerTypeId}'");
                return RedirectToAction("CustomerDemographicList");
            }
            return View(customerDemographic);
        }

        public IActionResult Details(string customerTypeId)
        {
            var customerDemographic = _db.CustomerDemographics.FromSqlRaw($"SELECT * FROM CustomerDemographics WHERE CustomerTypeID = '{customerTypeId}'").FirstOrDefault();
            if (customerDemographic == null)
            {
                return NotFound();
            }
            return View(customerDemographic);
        }

        public IActionResult DeleteCustomerDemographic(string customerTypeId)
        {
            var customerDemographic = _db.CustomerDemographics.FromSqlRaw($"SELECT * FROM CustomerDemographics WHERE CustomerTypeID = '{customerTypeId}'").FirstOrDefault();
            if (customerDemographic == null)
            {
                return NotFound();
            }
            return View(customerDemographic);
        }

        [HttpPost, ActionName("DeleteCustomerDemographic")]
        public IActionResult DeleteCustomerDemographicConfirmed(string customerTypeId)
        {
            _db.Database.ExecuteSqlRaw($"DELETE FROM CustomerDemographics WHERE CustomerTypeID = '{customerTypeId}'");
            return RedirectToAction("CustomerDemographicList");
        }
    }
}
