using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnionArcApp.Application.Features.Categories.Commands;
using OnionArcApp.Application.Features.Categories.Handlers;
using OnionArcApp.Application.Features.Categories.Queries;
using System.Threading.Tasks;

namespace OnionAppArc.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController(GetAllCategoriesQueryHandler _getAllCategoriesQueryHandler,
                                      CreateCategoryCommandHandler _createCategoryCommandHandler,
                                      GetCategoryByIdQueryHandler _getCategoryByIdQueryHandler,
                                      UpdateCategoryCommandHandler _updateCategoryCommandHandler,
                                      RemoveCategoryCommandHandler _removeCategoryCommandHandler) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _getAllCategoriesQueryHandler.Handle();

            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create (CreateCategoryCommand command)
        {
            var result = await _createCategoryCommandHandler.Handle(command);
            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _getCategoryByIdQueryHandler.Handle(new GetCategoryByIdQuery(id));
            return result.IsSuccessful ? Ok(result) : NotFound(result);
        }

        [HttpPut]
       public async Task<IActionResult> Update(UpdateCategoryCommand command)
        {
            var result = await _updateCategoryCommandHandler.Handle(command);
            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Remove(int id)
        {
            var result = await _removeCategoryCommandHandler.Handle(new RemoveCategoryCommand(id));
            return result.IsSuccessful ? Ok(result) : NotFound(result);
        }
    }
}
