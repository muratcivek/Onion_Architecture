using OnionArcApp.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionArcApp.Domain.Entities
{
    public class Category: BaseEntity
    {
        public string Name { get; set; }

        public IList<Product> Products { get; set; }
    }
}
