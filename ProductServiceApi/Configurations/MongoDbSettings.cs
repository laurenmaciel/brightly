using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductServiceApi.Configurations
{
    public class MongoDbSettings
    {
        public string ConnectionString {get; set;} = null;
        public string DatabaseName {get; set;} = null;
        public string ProductsCollectionName {get; set;} = "Products";
    }
}