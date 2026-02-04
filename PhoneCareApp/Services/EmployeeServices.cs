using Microsoft.EntityFrameworkCore;
using PhoneCareApp.Data;
using PhoneCareApp.DTO;
using PhoneCareApp.Helpers;
using PhoneCareApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneCareApp.Services
{
    public class EmployeeServices
    {
        private readonly Employee _currentUser;

        public EmployeeServices(Employee currentUser)
        {
            _currentUser = currentUser;
        }

        public List<EmployeeDTO> GetAll()
        {
            using var db = new PhoneCareDbContext();

            IQueryable<Employee> query = db.Employees
                                           .AsNoTracking()
                                           .Include(e => e.Workplace);

            if (_currentUser.Role == "Manager")
                query = query.Where(e => e.WorkplaceId == _currentUser.WorkplaceId &&
                                         e.EmployeeId != _currentUser.EmployeeId &&
                                         e.Role != "Admin");

            return query
                    .OrderBy(e => e.IsDeleted)
                    .ThenBy(e => e.EmployeeId)
                    .Select(e => new EmployeeDTO
                    {
                        EmployeeId = e.EmployeeId,
                        FullName = e.FullName,
                        Username = e.Username,
                        Password = e.Password,
                        Email = e.Email,
                        Phone = e.Phone,
                        Role = e.Role,
                        WorkplaceName = e.Workplace.Name,
                        IsDeleted = e.IsDeleted
                    })
                    .ToList();
        }

        public void Add(Employee e)
        {
            using var db = new PhoneCareDbContext();
            db.Employees.Add(e);
            db.SaveChanges();
        }

        public void Update(Employee e)
        {
            using var db = new PhoneCareDbContext();
            db.Employees.Update(e);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            using var db = new PhoneCareDbContext();
            var employee = db.Employees.Find(id);
            if (employee != null)
            {
                employee.IsDeleted = true;
                db.SaveChanges();
            }
        }

        public List<EmployeeDTO> Search(string keyword)
        {
            using var db = new PhoneCareDbContext();

            keyword = keyword.Trim().ToLower();

            IQueryable<Employee> query = db.Employees
                                           .AsNoTracking()
                                           .Include(e => e.Workplace);

            // Phân quyền giống GetAll
            if (_currentUser.Role == "Manager")
            {
                query = query.Where(e =>
                    e.WorkplaceId == _currentUser.WorkplaceId &&
                    e.EmployeeId != _currentUser.EmployeeId &&
                    e.Role != "Admin"
                );
            }

            // Search
            query = query.Where(e =>
                e.FullName.ToLower().Contains(keyword) ||
                e.Phone.ToLower().Contains(keyword) ||
                e.Role.ToLower().Contains(keyword) ||
                e.Workplace.Name.ToLower().Contains(keyword)
            );

            return query
                    .OrderBy(e => e.IsDeleted)
                    .ThenBy(e => e.EmployeeId)
                    .Select(e => new EmployeeDTO
                    {
                        EmployeeId = e.EmployeeId,
                        FullName = e.FullName,
                        Username = e.Username,
                        Password = e.Password,
                        Email = e.Email,
                        Phone = e.Phone,
                        Role = e.Role,
                        WorkplaceName = e.Workplace.Name,
                        IsDeleted = e.IsDeleted
                    })
                    .ToList();
        }

        public Employee GetById(int id)
        {
            using var db = new PhoneCareDbContext();
            return db.Employees.Find(id);
        }

        public bool IsUsernameExists(string username, int? excludeId = -1)
        {
            using var db = new PhoneCareDbContext();
            return db.Employees.Any(e =>
                e.Username == username &&
                !e.IsDeleted &&
                (excludeId == -1 || e.EmployeeId != excludeId)
            );
        }

        public bool IsEmailExists(string email, int? excludeId = -1)
        {
            using var db = new PhoneCareDbContext();
            return db.Employees.Any(e =>
                e.Email == email &&
                !e.IsDeleted &&
                (excludeId == -1 || e.EmployeeId != excludeId)
            );
        }

        public bool IsPhoneExists(string phone, int? excludeId = -1)
        {
            using var db = new PhoneCareDbContext();
            return db.Employees.Any(e =>
                e.Phone == phone &&
                !e.IsDeleted &&
                (excludeId == -1 || e.EmployeeId != excludeId)
            );
        }

        public bool ChangePassword(
                    int employeeId,
                    string oldPassword,
                    string newPassword)
        {
            using var db = new PhoneCareDbContext();

            var emp = db.Employees
                        .FirstOrDefault(e => e.EmployeeId == employeeId && !e.IsDeleted);

            if (!PasswordHelper.VerifyPassword(oldPassword, emp.Password)) return false;

            emp.Password = PasswordHelper.HashPassword(newPassword);
            emp.UpdatedAt = DateTime.Now;

            db.SaveChanges();

            return true;
        }
    }
}
