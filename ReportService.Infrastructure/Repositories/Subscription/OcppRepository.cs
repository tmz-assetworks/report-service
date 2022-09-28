//using ReportService.Core.Repositories.Base;
//using ReportService.Core.Repositories.Base;
using ReportService.Core.Repositories.Base;
using ReportService.Infrastructure.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportService.Infrastructure.Repositories.Repository
{
    public class OcppRepository<T> : IOcppRepository<T> where T : class
    {
        protected readonly ReportService.Infrastructure.DBContext.dbContext _dbContext;
        protected readonly TokenBase _token;
        public OcppRepository(ReportService.Infrastructure.DBContext.dbContext dbContext,TokenBase token)
        {
            _dbContext = dbContext;
            _token = token;
        }
        

    }
}
