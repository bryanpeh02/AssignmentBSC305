using AssignmentBSC305.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace AssignmentBSC305.Controllers
{
    public class ManageEmployeesController : Controller
    {
        private readonly NorthwindContext _db;

        public ManageEmployeesController(NorthwindContext db)
        {
            _db = db;
        }

        public IActionResult EmployeesList()
        {
            var employees = _db.Employees.FromSqlRaw("SELECT * FROM Employees").ToList();
            return View(employees);
        }

        public IActionResult Details(int id)
        {
            var employee = _db.Employees.FromSqlRaw($"SELECT * FROM Employees WHERE EmployeeID = {id}").FirstOrDefault();
            if (employee == null)
            {
                return NotFound();
            }
            return View(employee);
        }

        public IActionResult CreateEmployee()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateEmployee(Employee employee, IFormFile? photo)
        {
            //if (ModelState.IsValid)
            //{
            //    _db.Database.ExecuteSqlRaw($"INSERT INTO Employees (FirstName, LastName, Title, BirthDate, HireDate, Address, City) VALUES ('{employee.FirstName}', '{employee.LastName}', '{employee.Title}', '{employee.BirthDate}', '{employee.HireDate}', '{employee.Address}', '{employee.City}')");
            //    return RedirectToAction("EmployeesList");
            //}
            //return View(employee);
            if (ModelState.IsValid)
            {
                try
                {
                    var existingEmployee = _db.Employees
                        .FromSqlRaw("SELECT * FROM Employees WHERE LOWER(LastName) = LOWER(@LastName) AND LOWER(FirstName) = LOWER(@FirstName)",
                            new SqlParameter("@LastName", employee.LastName),
                            new SqlParameter("@FirstName", employee.FirstName))
                        .FirstOrDefault();
                    if (existingEmployee != null)
                    {
                        ModelState.AddModelError("Employee", "The employee already exists.");
                        return View(employee);
                    }

                    if (photo != null && photo.Length > 0)
                    {
                        var allowedTypes = new[] { "image/png", "image/jpeg", "image/jpg" };
                        if (allowedTypes.Contains(photo.ContentType))
                        {
                            using (var memoryStream = new MemoryStream())
                            {
                                photo.CopyTo(memoryStream);
                                employee.Photo = memoryStream.ToArray();
                            }
                        }
                        else
                        {
                            ModelState.AddModelError("Photo", "Please upload a valid image file (PNG, JPG, etc.).");
                            return View(employee);
                        }
                    }
                    string sql = @"
                    INSERT INTO Employees (LastName, FirstName, Title, TitleOfCourtesy, BirthDate, HireDate, Address, City, Region, PostalCode, Country, HomePhone, Extension, Photo, Notes, ReportsTo, PhotoPath)
                    VALUES (@LastName, @FirstName, @Title, @TitleOfCourtesy, @BirthDate, @HireDate, @Address, @City, @Region, @PostalCode, @Country, @HomePhone, @Extension, @Photo, @Notes, @ReportsTo, @PhotoPath)";

                    var parameters = new[]
                    {
                        new SqlParameter("@LastName", employee.LastName),
                        new SqlParameter("@FirstName", employee.FirstName),
                        new SqlParameter("@Title", employee.Title ?? (object)DBNull.Value),
                        new SqlParameter("@TitleOfCourtesy", employee.TitleOfCourtesy ?? (object)DBNull.Value),
                        new SqlParameter("@BirthDate", employee.BirthDate ?? (object)DBNull.Value),
                        new SqlParameter("@HireDate", employee.HireDate ?? (object)DBNull.Value),
                        new SqlParameter("@Address", employee.Address ?? (object)DBNull.Value),
                        new SqlParameter("@City", employee.City ?? (object)DBNull.Value),
                        new SqlParameter("@Region", employee.Region ?? (object)DBNull.Value),
                        new SqlParameter("@PostalCode", employee.PostalCode ?? (object)DBNull.Value),
                        new SqlParameter("@Country", employee.Country ?? (object)DBNull.Value),
                        new SqlParameter("@HomePhone", employee.HomePhone ?? (object)DBNull.Value),
                        new SqlParameter("@Extension", employee.Extension ?? (object)DBNull.Value),
                        new SqlParameter("@Photo", employee.Photo ?? (object)DBNull.Value),
                        new SqlParameter("@Notes", employee.Notes ?? (object)DBNull.Value),
                        new SqlParameter("@ReportsTo", employee.ReportsTo ?? (object)DBNull.Value),
                        new SqlParameter("@PhotoPath", employee.PhotoPath ?? (object)DBNull.Value)
                    };
                    _db.Database.ExecuteSqlRaw(sql, parameters);
                    return RedirectToAction("EmployeesList");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, $"An error occurred while creating the employee: {ex.Message}");
                }
            }
            return View(employee);
        }

        public IActionResult EditEmployee(int id)
        {
            var employee = _db.Employees
            .FromSqlRaw("SELECT * FROM Employees WHERE EmployeeID = @EmployeeID", new SqlParameter("@EmployeeID", id))
            .FirstOrDefault();

            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        [HttpPost]
        public IActionResult EditEmployee(int id, IFormFile photo, Employee employee)
        {
            //if (ModelState.IsValid)
            //{
            //    _db.Database.ExecuteSqlRaw($"UPDATE Employees SET FirstName = '{employee.FirstName}', LastName = '{employee.LastName}', Title = '{employee.Title}', BirthDate = '{employee.BirthDate}', HireDate = '{employee.HireDate}', Address = '{employee.Address}', City = '{employee.City}' WHERE EmployeeID = {employee.EmployeeId}");
            //    return RedirectToAction("EmployeesList");
            //}
            //return View(employee);
            //if (!ModelState.IsValid)
            //{
            //    ViewBag.ReportsTo = new SelectList(
            //        _db.Employees.FromSqlRaw("SELECT EmployeeId, LastName FROM Employees").ToList(),
            //        "EmployeeId",
            //        "LastName",
            //        employee.ReportsTo
            //    );
            //    return View(employee);
            //}

            // 查找现有的员工记录
            var existingEmployee = _db.Employees
                .FromSqlRaw("SELECT * FROM Employees WHERE EmployeeID = @EmployeeID", new SqlParameter("@EmployeeID", id))
                .FirstOrDefault();

            if (existingEmployee == null)
            {
                return NotFound();
            }

            // 使用原生 SQL 更新字段
            try
            {
                string updateQuery = @"
            UPDATE Employees 
            SET LastName = @LastName, 
                FirstName = @FirstName, 
                Title = @Title, 
                TitleOfCourtesy = @TitleOfCourtesy, 
                BirthDate = @BirthDate, 
                HireDate = @HireDate, 
                Address = @Address, 
                City = @City, 
                Region = @Region, 
                PostalCode = @PostalCode, 
                Country = @Country, 
                HomePhone = @HomePhone, 
                Extension = @Extension, 
                Notes = @Notes, 
                PhotoPath = @PhotoPath, 
                ReportsTo = @ReportsTo 
            WHERE EmployeeID = @EmployeeID";

                var parameters = new[]
                {
            new SqlParameter("@LastName", employee.LastName ?? (object)DBNull.Value),
            new SqlParameter("@FirstName", employee.FirstName ?? (object)DBNull.Value),
            new SqlParameter("@Title", employee.Title ?? (object)DBNull.Value),
            new SqlParameter("@TitleOfCourtesy", employee.TitleOfCourtesy ?? (object)DBNull.Value),
            new SqlParameter("@BirthDate", employee.BirthDate ?? (object)DBNull.Value),
            new SqlParameter("@HireDate", employee.HireDate ?? (object)DBNull.Value),
            new SqlParameter("@Address", employee.Address ?? (object)DBNull.Value),
            new SqlParameter("@City", employee.City ?? (object)DBNull.Value),
            new SqlParameter("@Region", employee.Region ?? (object)DBNull.Value),
            new SqlParameter("@PostalCode", employee.PostalCode ?? (object)DBNull.Value),
            new SqlParameter("@Country", employee.Country ?? (object)DBNull.Value),
            new SqlParameter("@HomePhone", employee.HomePhone ?? (object)DBNull.Value),
            new SqlParameter("@Extension", employee.Extension ?? (object)DBNull.Value),
            new SqlParameter("@Notes", employee.Notes ?? (object)DBNull.Value),
            new SqlParameter("@PhotoPath", employee.PhotoPath ?? (object)DBNull.Value),
            new SqlParameter("@ReportsTo", employee.ReportsTo ?? (object)DBNull.Value),
            new SqlParameter("@EmployeeID", id)
        };

                _db.Database.ExecuteSqlRaw(updateQuery, parameters);

                // 如果有新的照片，更新照片字段
                if (photo != null && photo.Length > 0)
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        photo.CopyTo(memoryStream);
                        byte[] photoBytes = memoryStream.ToArray();

                        string photoUpdateQuery = "UPDATE Employees SET Photo = @Photo WHERE EmployeeID = @EmployeeID";
                        _db.Database.ExecuteSqlRaw(photoUpdateQuery,
                            new SqlParameter("@Photo", photoBytes),
                            new SqlParameter("@EmployeeID", id));
                    }
                }

                return RedirectToAction("EmployeesList");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error updating employee: {ex.Message}");
            }

            ViewBag.ReportsTo = new SelectList(
                _db.Employees.FromSqlRaw("SELECT EmployeeId, LastName FROM Employees").ToList(),
                "EmployeeId",
                "LastName",
                employee.ReportsTo
            );

            return View(employee);
        }

        public IActionResult DeleteEmployee(int id)
        {
            var employee = _db.Employees.FromSqlRaw($"SELECT * FROM Employees WHERE EmployeeID = {id}").FirstOrDefault();
            if (employee == null)
            {
                return NotFound();
            }
            return View(employee);
        }

        [HttpPost, ActionName("DeleteEmployee")]
        public IActionResult DeleteConfirmed(int id)
        {
            _db.Database.ExecuteSqlRaw($"DELETE FROM [Order Details] WHERE OrderID IN (SELECT OrderID FROM Orders WHERE EmployeeID ='{id}' )");
            _db.Database.ExecuteSqlRaw($"DELETE FROM ORDERS WHERE EmployeeID = '{id}'");
            _db.Database.ExecuteSqlRaw($"DELETE FROM Employees WHERE EmployeeID = {id}");
            return RedirectToAction("EmployeesList");
        }
    }
}
