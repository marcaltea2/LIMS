using Data_Access.DbContext;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access.Repositories
{
    public class LogRepository : Repository<Log>, ILogRepository
    {
        private readonly ApplicationDbContext _db;

        public LogRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

    }
}
