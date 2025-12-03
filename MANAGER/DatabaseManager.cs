using BokHandeln.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BokHandeln.MANAGER
{
    public static class DatabaseManager
    {
        public static void Remove<T>(T entity, BokHandelnContext context) where T : class
        {
            context.Set<T>().Remove(entity);
            context.SaveChanges();
        }
    }
}
