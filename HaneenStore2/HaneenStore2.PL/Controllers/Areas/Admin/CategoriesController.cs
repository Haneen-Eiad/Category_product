using HaneenStore2.BLL.Service;
using HaneenStore2.DAL.DTOs.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HaneenStore2.PL.Controllers.Areas.Admin
{
    [Route("api/admin/[controller]")]
    [ApiController]
    [Authorize(Roles ="Admin")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        private readonly IStringLocalizer _localizer;

        public CategoriesController(ICategoryService categoryService, IStringLocalizer<SharedResource> localizer)
        {
            _categoryService = categoryService;
            _localizer = localizer;
        }
        [HttpPost("")]
        public async Task<IActionResult> Create([FromBody]CategoriesRequest request)
        {
          
          
            var response = await _categoryService.CreateCategory(request);
            return Ok(new { meesage = _localizer["success"].Value });
        }
        [HttpGet("")]

        public async Task<IActionResult> Index()
        {
            var response = await _categoryService.GetAllCategoriesForAdmin();
            return Ok(new { meesage = _localizer["success"].Value, response });
        }



        [HttpPatch("{Id}")]
        public async Task<IActionResult> UpdateCategory([FromRoute] int Id, [FromBody] CategoriesRequest request)
            
        {
            var result = await  _categoryService.UpdateCategoryAsync(Id, request);
            if (!result.Success)
            {
                if (result.Message.Contains("Not Found"))
                {
                    return NotFound(result);
                }

                return BadRequest(result);
            }

            return Ok(result); 
        }

        [HttpPatch("toggle_status/{Id}")]
        public async Task<IActionResult> ToggleStatus(int Id)
        {
            var result = await _categoryService.ToggleStatus(Id);
            if (!result.Success)
            {
                if (result.Message.Contains("Not Found"))
                {
                    return NotFound(result);
                }

                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpDelete("{Id}")]
        public async Task<IActionResult> DeleteCategory([FromRoute] int Id)
        {
            var result = await _categoryService.DeleteCategoryAsync(Id);

            if (!result.Success)
            {
                if (result.Message.Contains("Not Found"))
                {
                    return NotFound(result);
                }

                return BadRequest(result);
            }

            return Ok(result);
        }

    }
}
