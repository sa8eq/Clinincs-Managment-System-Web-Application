using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMSData
{
    public class clsDataAccessSettings
    {
        public static string ConnectionString = "Server=.;Database=CMS;User Id = sa; Password=123456;";
        public static CMSDbContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<CMSDbContext>()
                .UseSqlServer()
                .Options;

            return new CMSDbContext(options);
        }
    }
}
