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
        public List<OrderDTO> GetAll()
        {
            using var db = new PhoneCareDbContext();
            return db.Orders
                    .AsNoTracking()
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
                        TotalAmount = o.TotalAmount,
                        CreatedBy = o.CreatedBy,
                        EmployeeName = o.Employee.FullName,
                        StatusName = o.Status.StatusName,
                        //ServiceLevelId = o.ServiceLevelId,
                        DateCreated = o.DateCreated
                    })
                    .ToList();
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
                    .Where(e => e.Role == "Technician")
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

        public PagedResult<OrderDTO> GetPaged(
                                    int pageIndex,
                                    int pageSize,
                                    int? serviceLevelId,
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

            // Search
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim().ToLower();
                query = query.Where(o =>
                    o.CusName.ToLower().Contains(keyword) ||
                    o.CusPhone.Contains(keyword) ||
                    o.ProductModel.ToLower().Contains(keyword) ||
                    o.ProductIMEI.Contains(keyword));
            }

            // Filter
            // ComboBox
            if (serviceLevelId.HasValue && serviceLevelId > 0)
                //query = query.Where(o => o.ServiceLevelId == serviceLevelId);

            if (statusId.HasValue && statusId > 0)
                query = query.Where(o => o.StatusId == statusId);

            if (workplaceId.HasValue && workplaceId > 0)
                query = query.Where(o => o.WorkplaceId == workplaceId);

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
                    TotalAmount = o.TotalAmount,
                    CreatedBy = o.CreatedBy,
                    EmployeeName = o.Employee.FullName,
                    StatusName = o.Status.StatusName,
                    //ServiceLevelId = o.ServiceLevelId,
                    DateCreated = o.DateCreated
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
    }
}
