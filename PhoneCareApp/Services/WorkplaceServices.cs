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
    public class WorkplaceServices
    {
        public List<WorkplaceDTO> GetAll()
        {
            using var db = new PhoneCareDbContext();
            return db.Workplaces
                    .Where(e => !e.IsDeleted)
                    .Select(e => new WorkplaceDTO
                    {
                        WorkplaceId = e.WorkplaceId,
                        Code = e.Code,
                        Name = e.Name,
                        Address = e.Address,
                        HomePhone = e.HomePhone,
                        Hotline = e.Hotline
                    })
                    .AsNoTracking()
                    .ToList();
        }

        public void Add(Workplace w)
        {
            using var db = new PhoneCareDbContext();
            db.Workplaces.Add(w);
            db.SaveChanges();
        }

        public void Update(Workplace w)
        {
            using var db = new PhoneCareDbContext();
            db.Workplaces.Update(w);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            using var db = new PhoneCareDbContext();
            var workplace = db.Workplaces.Find(id);
            if (workplace != null)
            {
                workplace.IsDeleted = true;
                db.SaveChanges();
            }
        }

        //public List<Employee> Search(string keyword)
        //{
        //    using var db = new PhoneCareDbContext();
        //    keyword = keyword.Trim().ToLower();
        //    return db.Employees
        //            .Include(e => e.Workplace)
        //            .AsNoTracking()
        //            .Where(e => !e.IsDeleted &&
        //                        (e.FullName.ToLower().Contains(keyword) ||
        //                         e.Username.ToLower().Contains(keyword) ||
        //                         e.Email.ToLower().Contains(keyword) ||
        //                         e.Phone.ToLower().Contains(keyword) ||
        //                         e.Role.ToLower().Contains(keyword) ||
        //                         e.Workplace.Name.ToLower().Contains(keyword)))
        //            .ToList();
        //}
    }
}
