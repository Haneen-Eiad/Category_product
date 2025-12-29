using HaneenStore2.DAL.DTOs.Request;
using HaneenStore2.DAL.DTOs.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HaneenStore2.BLL.Service
{
    public interface ICategoryService
    {
        Task<List<CategoriesResponse>> GetAllCategoriesForAdmin();
        Task<List<CategoryUserResponse>> GetAllCategoriesForUser(string lang = "en");
        Task<CategoriesResponse> CreateCategory(CategoriesRequest request);
        Task<BaseResponse> DeleteCategoryAsync(int id);
        Task<BaseResponse> UpdateCategoryAsync(int Id, CategoriesRequest request);
        Task<BaseResponse> ToggleStatus(int Id);
    }
}
