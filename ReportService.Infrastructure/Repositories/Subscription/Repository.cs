using ReportService.Core.Repository.Base;
using ReportService.Infrastructure.DBContext;
using ReportService.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportService.Infrastructure.Repositories.Subscription
{
    public class Repository<T> : IRepository<T> where T : class
    {
        
        public Repository()
        {
        }

        
    }
}
