using Microsoft.EntityFrameworkCore;
using PhoneCareApp.Data;
using PhoneCareApp.DTO;
using PhoneCareApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneCareApp.Services
{
    public class OrderServices
    {
        private readonly Employee _currentUser;

        public OrderServices(Employee currentUser)
        {
            _currentUser = currentUser;
        }

        public List<ServiceLevel> GetServicesLevel()
        {
            using var db = new PhoneCareDbContext();
            return db.ServiceLevels.AsNoTracking().ToList();
        }

        public List<Status> GetStatuses()
        {
            using var db = new PhoneCareDbContext();
            return db.Statuses.AsNoTracking().ToList();
        }

        public List<EmployeeDTO> GetTechnician()
        {
            using var db = new PhoneCareDbContext();
            return db.Employees
                    .AsNoTracking()
                    .Where(e => e.Role == "technician")
                    .Select(e => new EmployeeDTO
                    {
                        EmployeeId = e.EmployeeId,
                        FullName = e.FullName,
                        Role = e.Role
                    })
                    .ToList();
        }

        public void Add(Order o)
        {
            using var db = new PhoneCareDbContext();
            db.Orders.Add(o);
            db.SaveChanges();
        }

        public void Update(Order o)
        {
            using var db = new PhoneCareDbContext();
            db.Orders.Update(o);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            using var db = new PhoneCareDbContext();
            var order = db.Orders.Find(id);
            if (order != null)
            {
                db.Orders.Remove(order);
                db.SaveChanges();
            }
        }

        public Order? GetById(int id)
        {
            using var db = new PhoneCareDbContext();
            return db.Orders
                .AsNoTracking()
                .FirstOrDefault(o => o.OrderId == id);
        }

        public PagedResult<OrderDTO> GetPaged(
                                    int pageIndex,
                                    int pageSize,
                                    string? serviceLevel,
                                    int? statusId,
                                    int? workplaceId,
                                    DateTime? fromDate,
                                    DateTime? toDate,
                                    string? keyword
                                    )
        {
            using var db = new PhoneCareDbContext();

            IQueryable<Order> query = db.Orders
                .AsNoTracking()
                .Include(o => o.Employee)
                .Include(o => o.Status);

            if (_currentUser.Role != "admin")
                query = query.Where(o => o.WorkplaceId == _currentUser.WorkplaceId);

            // Search
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim().ToLower();
                query = query.Where(o =>
                    (o.CusName != null && o.CusName.ToLower().Contains(keyword)) ||
                    (o.CusPhone != null && o.CusPhone.Contains(keyword)) ||
                    (o.ProductModel != null && o.ProductModel.ToLower().Contains(keyword)) ||
                    (o.ProductIMEI != null && o.ProductIMEI.Contains(keyword))
                );
            }

            // Filter
            // ComboBox
            if (!string.IsNullOrWhiteSpace(serviceLevel) && serviceLevel != "-")
            {
                var level = serviceLevel.Trim().ToLower();

                query = query.Where(o =>
                    o.ServiceLevel != null &&
                    o.ServiceLevel.Trim().ToLower() == level
                );
            }

            if (statusId.HasValue && statusId.Value > 0)
                query = query.Where(o => o.StatusId == statusId.Value);

            if (workplaceId.HasValue && workplaceId.Value > 0)
                query = query.Where(o => o.WorkplaceId == workplaceId.Value);

            // Date
            if (fromDate.HasValue)
                query = query.Where(o => o.DateCreated >= fromDate.Value);

            if (toDate.HasValue)
                query = query.Where(o => o.DateCreated < toDate.Value.AddDays(1));

            // Tổng dòng
            int totalRecords = query.Count();

            // Phân trang
            var items = query
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .Select(o => new OrderDTO
                {
                    OrderId = o.OrderId,
                    CusName = o.CusName,
                    CusPhone = o.CusPhone,
                    CusAddress = o.CusAddress,
                    ProductModel = o.ProductModel,
                    ProductIMEI = o.ProductIMEI,
                    ProductColor = o.ProductColor,
                    ProductPassword = o.ProductPassword,
                    OrderNote = o.OrderNote,
                    ServiceName = o.ServiceName,
                    ServiceLevel = o.ServiceLevel,
                    Technician = o.Technician,
                    StatusName = o.Status.StatusName,
                    TotalAmount = o.TotalAmount,
                    CreatedBy = o.CreatedBy,
                    ModifyBy = o.ModifyBy,
                    DateCreated = o.DateCreated,
                    DateModify = o.DateModify
                })
                .ToList();

            return new PagedResult<OrderDTO>
            {
                Items = items,
                TotalRecords = totalRecords,
                PageIndex = pageIndex,
                PageSize = pageSize
            };
        }

        public bool IsImeiInActiveOrder(string imei, int? excludeOrderId = null)
        {
            using var db = new PhoneCareDbContext();

            var query = db.Orders
                .Include(o => o.Status)
                .Where(o =>
                    o.ProductIMEI == imei &&
                    o.Status.StatusId != 7
                );

            if (excludeOrderId.HasValue)
            {
                query = query.Where(o => o.OrderId != excludeOrderId.Value);
            }

            return query.Any();
        }
    }
}
