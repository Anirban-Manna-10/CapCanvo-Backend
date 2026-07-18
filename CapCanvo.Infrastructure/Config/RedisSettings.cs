using MongoDB.Driver.Core.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapCanvo.Infrastructure.Config
{
    public class RedisSettings
    {
        public string ConnectionString {get; set;} = string.Empty;
    }
}
