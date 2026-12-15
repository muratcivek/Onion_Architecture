using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionArcApp.Application.Features.Categories.Results
{
    public record  GetCategoryByIdQueryResult(int Id, string CategoryName, DateTime CreatedAt);
    
    
}
