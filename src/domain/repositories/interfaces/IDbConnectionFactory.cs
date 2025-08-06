using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace t2mbackend.src.domain.repositories.interfaces
{
    public interface IDbConnectionFactory
    {
        public IDbConnection CreateConnection();
    }
}