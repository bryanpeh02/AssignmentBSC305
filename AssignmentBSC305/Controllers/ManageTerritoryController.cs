using AssignmentBSC305.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AssignmentBSC305.Controllers
{
    public class ManageTerritoryController : Controller
    {
        private readonly NorthwindContext _db;

        public ManageTerritoryController(NorthwindContext db)
        {
            _db = db;
        }

        public IActionResult TerritoryList()
        {
            var territories = _db.Territories.FromSqlRaw("SELECT * FROM Territories").ToList();
            return View(territories);
        }

        public IActionResult Details(string id)
        {
            var territory = _db.Territories.FromSqlRaw($"SELECT * FROM Territories WHERE TerritoryID = '{id}'").FirstOrDefault();
            if (territory == null)
            {
                return NotFound();
            }
            return View(territory);
        }

        public IActionResult CreateTerritory()
        {
            return View();
        }

        // Create a new territory (POST)
        [HttpPost]
        public IActionResult CreateTerritory(Territory territory)
        {
            if (ModelState.IsValid)
            {
                _db.Database.ExecuteSqlRaw($"INSERT INTO Territories (TerritoryID, TerritoryDescription, RegionID) VALUES ('{territory.TerritoryId}', '{territory.TerritoryDescription}', {territory.RegionId})");
                return RedirectToAction("Index");
            }
            return View(territory);
        }

        public IActionResult EditTerritory(string id)
        {
            var territory = _db.Territories.FromSqlRaw($"SELECT * FROM Territories WHERE TerritoryID = '{id}'").FirstOrDefault();
            if (territory == null)
            {
                return NotFound();
            }
            return View(territory);
        }

        [HttpPost]
        public IActionResult EditTerritory(Territory territory)
        {
            if (ModelState.IsValid)
            {
                _db.Database.ExecuteSqlRaw($"UPDATE Territories SET TerritoryDescription = '{territory.TerritoryDescription}', RegionID = {territory.RegionId} WHERE TerritoryID = '{territory.TerritoryId}'");
                return RedirectToAction("Index");
            }
            return View(territory);
        }

        public IActionResult Delete(string id)
        {
            var territory = _db.Territories.FromSqlRaw($"SELECT * FROM Territories WHERE TerritoryID = '{id}'").FirstOrDefault();
            if (territory == null)
            {
                return NotFound();
            }
            return View(territory);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(string id)
        {
            _db.Database.ExecuteSqlRaw($"DELETE FROM Territories WHERE TerritoryID = '{id}'");
            return RedirectToAction("Index");
        }
    }
}
