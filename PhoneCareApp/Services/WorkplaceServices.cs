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
                    .AsNoTracking()
                    .OrderBy(w => w.IsDeleted)
                    .ThenBy(w => w.WorkplaceId)
                    .Select(w => new WorkplaceDTO
                    {
                        WorkplaceId = w.WorkplaceId,
                        Code = w.Code,
                        Name = w.Name,
                        Address = w.Address,
                        HomePhone = w.HomePhone,
                        Hotline = w.Hotline,
                        IsDeleted = w.IsDeleted
                    })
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

        public List<WorkplaceDTO> Search(string keyword)
        {
            using var db = new PhoneCareDbContext();
            keyword = keyword.Trim().ToLower();
            return db.Workplaces
                    .AsNoTracking()
                    .OrderBy(w => w.IsDeleted)
                    .ThenBy(w => w.WorkplaceId)
                    .Where(w =>
                        w.Name.ToLower().Contains(keyword) ||
                        w.Address.ToLower().Contains(keyword) ||
                        w.Code.ToLower().Contains(keyword)
                    )
                    .Select(w => new WorkplaceDTO
                    {
                        WorkplaceId = w.WorkplaceId,
                        Code = w.Code,
                        Name = w.Name,
                        Address = w.Address,
                        HomePhone = w.HomePhone,
                        Hotline = w.Hotline,
                        IsDeleted = w.IsDeleted
                    })
                    .ToList();
        }

        public Workplace GetById(int id)
        {
            using var db = new PhoneCareDbContext();
            return db.Workplaces.Find(id);
        }

        public bool IsCodeExists(string code, int? excludeId = -1)
        {
            using var db = new PhoneCareDbContext();
            return db.Workplaces.Any(w =>
                w.Code == code &&
                !w.IsDeleted &&
                (excludeId == -1 || w.WorkplaceId != excludeId)
            );
        }

        public bool IsAddressExists(string address, int? excludeId = -1)
        {
            using var db = new PhoneCareDbContext();
            return db.Workplaces.Any(w =>
                w.Address == address &&
                !w.IsDeleted &&
                (excludeId == -1 || w.WorkplaceId != excludeId)
            );
        }

        public bool IsHomePhoneExists(string phone, int? excludeId = -1)
        {
            using var db = new PhoneCareDbContext();
            return db.Workplaces.Any(w =>
                w.HomePhone == phone &&
                !w.IsDeleted &&
                (excludeId == -1 || w.WorkplaceId != excludeId)
            );
        }

        public bool IsHotlineExists(string phone, int? excludeId = -1)
        {
            using var db = new PhoneCareDbContext();
            return db.Workplaces.Any(w =>
                w.Hotline == phone &&
                !w.IsDeleted &&
                (excludeId == -1 || w.WorkplaceId != excludeId)
            );
        }
    }
}
