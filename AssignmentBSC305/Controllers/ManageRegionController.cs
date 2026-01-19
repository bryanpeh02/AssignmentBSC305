using AssignmentBSC305.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AssignmentBSC305.Controllers
{
    public class ManageRegionController : Controller
    {
        private readonly NorthwindContext _db;

        public ManageRegionController(NorthwindContext db)
        {
            _db = db;
        }

        public IActionResult RegionList()
        {
            var regions = _db.Regions.FromSqlRaw("SELECT * FROM Region").ToList();
            return View(regions);
        }

        // Display details of a single region
        public IActionResult Details(int id)
        {
            var region = _db.Regions.FromSqlRaw($"SELECT * FROM Region WHERE RegionID = {id}").FirstOrDefault();
            if (region == null)
            {
                return NotFound();
            }
            return View(region);
        }

        public IActionResult CreateRegion()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateRegion(Region region)
        {
            if (ModelState.IsValid)
            {
                _db.Database.ExecuteSqlRaw($"INSERT INTO Region (RegionID, RegionDescription) VALUES ({region.RegionId}, '{region.RegionDescription}')");
                return RedirectToAction("RegionList");
            }
            return View(region);
        }

        public IActionResult EditRegion(int id)
        {
            var region = _db.Regions.FromSqlRaw($"SELECT * FROM Region WHERE RegionID = {id}").FirstOrDefault();
            if (region == null)
            {
                return NotFound();
            }
            return View(region);
        }

        [HttpPost]
        public IActionResult EditRegion(Region region)
        {
            if (ModelState.IsValid)
            {
                _db.Database.ExecuteSqlRaw($"UPDATE Region SET RegionDescription = '{region.RegionDescription}' WHERE RegionID = {region.RegionId}");
                return RedirectToAction("RegionList");
            }
            return View(region);
        }

        public IActionResult DeleteRegion(int id)
        {
            var region = _db.Regions.FromSqlRaw($"SELECT * FROM Region WHERE RegionID = {id}").FirstOrDefault();
            if (region == null)
            {
                return NotFound();
            }
            return View(region);
        }

        [HttpPost, ActionName("DeleteRegion")]
        public IActionResult DeleteConfirmed(int id)
        {
            _db.Database.ExecuteSqlRaw($"DELETE FROM Region WHERE RegionID = {id}");
            return RedirectToAction("RegionList");
        }
    }
}
