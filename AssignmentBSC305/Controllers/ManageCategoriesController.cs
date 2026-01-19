using AssignmentBSC305.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace AssignmentBSC305.Controllers
{
    public class ManageCategoriesController : Controller
    {
        NorthwindContext db;
        public ManageCategoriesController(NorthwindContext _db)
        {
            db = _db;
        }
        public IActionResult CategoriesList()
        {
            var data = db.Categories.FromSqlRaw($"select * from Categories").ToList();
            return View(data);
        }
        public IActionResult CreateCategory()
        {
            return View();
        }
        [HttpPost]
        public IActionResult CreateCategory(Category category, IFormFile? picture)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var existingCategory = db.Categories
                        .FromSqlRaw("SELECT * FROM Categories WHERE LOWER(CategoryName) = LOWER(@CategoryName)",
                            new SqlParameter("@CategoryName", category.CategoryName))
                        .FirstOrDefault();
                    if (existingCategory != null)
                    {
                        ModelState.AddModelError("CategoryName", "The category name already exists.");
                        return View(category);
                    }
                    if (picture != null && picture.Length > 0)
                    {
                        if (picture.ContentType.Contains("image"))
                        {
                            using (var memoryStream = new MemoryStream())
                            {
                                picture.CopyTo(memoryStream);
                                category.Picture = memoryStream.ToArray();
                            }
                        }
                        else
                        {
                            ModelState.AddModelError("Picture", "Please upload a valid image file (PNG, JPG, etc.).");
                            return View(category);
                        }
                    }
                    string sql = @"
                    INSERT INTO Categories (CategoryName, Description, Picture)
                    VALUES (@CategoryName, @Description, @Picture)";
                    var parameters = new[]
                    {
                        new SqlParameter("@CategoryName", category.CategoryName),
                        new SqlParameter("@Description", category.Description ?? (object)DBNull.Value),
                        new SqlParameter("@Picture", category.Picture ?? (object)DBNull.Value)
                    };
                    db.Database.ExecuteSqlRaw(sql, parameters);
                    return RedirectToAction("CategoriesList");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, $"An error occurred while creating the category: {ex.Message}");
                }
            }
            return View(category);
        }
        public IActionResult EditCategory(int categoryId)
        {
            var category = db.Categories.FromSqlRaw($"select * from Categories where CategoryID = {categoryId}").FirstOrDefault();
            return View(category);
        }

        [HttpPost]
        public IActionResult EditCategory(Category category, IFormFile? picture)
        {
            if (ModelState.IsValid)
            {
                using var transaction = db.Database.BeginTransaction();
                try
                {
                    // Check for existing category
                    var existingCategory = db.Categories
                        .FromSqlRaw("SELECT * FROM Categories WHERE LOWER(CategoryName) = LOWER(@CategoryName) AND CategoryId != @CategoryId",
                            new SqlParameter("@CategoryName", category.CategoryName.ToLower()),
                            new SqlParameter("@CategoryId", category.CategoryId))
                        .FirstOrDefault();

                    if (existingCategory != null)
                    {
                        ModelState.AddModelError("CategoryName", "The category name already exists.");
                        return View(category);
                    }

                    // Handle picture upload
                    if (picture != null && picture.Length > 0)
                    {
                        if (picture.ContentType.Contains("image"))
                        {
                            using (var memoryStream = new MemoryStream())
                            {
                                picture.CopyTo(memoryStream);
                                category.Picture = memoryStream.ToArray();
                            }
                        }
                        else
                        {
                            ModelState.AddModelError("Picture", "Please upload a valid image file (PNG, JPG, etc.).");
                            return View(category);
                        }
                    }
                    else
                    {
                        var existingCategoryFromDb = db.Categories
                            .FromSqlRaw("SELECT * FROM Categories WHERE CategoryID = @CategoryId",
                                new SqlParameter("@CategoryId", category.CategoryId))
                            .FirstOrDefault();

                        if (existingCategoryFromDb != null)
                        {
                            category.Picture = existingCategoryFromDb.Picture;
                        }
                    }

                    // Update category
                    string sql = @"
            UPDATE Categories 
            SET CategoryName = @CategoryName, Description = @Description, Picture = @Picture 
            WHERE CategoryId = @CategoryId";
                    var parameters = new[]
                    {
                new SqlParameter("@CategoryName", category.CategoryName),
                new SqlParameter("@Description", category.Description ?? (object)DBNull.Value),
                new SqlParameter("@Picture", category.Picture ?? (object)DBNull.Value),
                new SqlParameter("@CategoryId", category.CategoryId)
            };
                    db.Database.ExecuteSqlRaw(sql, parameters);

                    transaction.Commit();
                    return RedirectToAction("CategoriesList");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    ModelState.AddModelError(string.Empty, "An error occurred while updating the category.");
                }
            }
            return View(category);
        }
        public IActionResult Details(int categoryId)
        {
            //var filterr = db.Categories.FromSqlRaw($"select * from Categories where CategoryID = {categoryId}").FirstOrDefault();
            //return View(filterr);
            var category = db.Categories
                  .FromSqlRaw($"SELECT * FROM Categories WHERE CategoryId = {categoryId}")
                  .FirstOrDefault();
            if (category == null)
            {
                return NotFound();
            }
            var products = db.Products
                     .FromSqlRaw($"SELECT * FROM Products WHERE CategoryId = {categoryId}")
                     .ToList();
            ViewBag.Products = products;
            return View(category);

        }
        public IActionResult UnlinkProduct(int categoryId, int productId)
        {
            var products = db.Database.ExecuteSqlRaw($"UPDATE Products SET CategoryId = NULL WHERE ProductId = {productId} AND CategoryId = {categoryId}");
            return RedirectToAction("DeleteCategory", new { categoryId = categoryId });
        }
        public IActionResult DeleteCategory(int categoryId)
        {
            var category = db.Categories.FromSqlRaw($"SELECT * FROM Categories WHERE CategoryID = {categoryId}").FirstOrDefault();
            if (category == null)
            {
                return NotFound();
            }
            var products = db.Products
            .FromSqlRaw($"SELECT * FROM Products WHERE CategoryId = {categoryId}")
              .ToList();
            ViewBag.Products = products;
            return View(category);
        }

        [HttpPost, ActionName("DeleteCategory")]
        public IActionResult DeleteCategoryConfirmed(int categoryId)
        {
            db.Database.ExecuteSqlRaw($"DELETE FROM Categories WHERE CategoryID = {categoryId}");
            return RedirectToAction("CategoriesList");
        }
    }
}

