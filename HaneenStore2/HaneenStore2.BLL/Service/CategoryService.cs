using HaneenStore2.BLL.Service;
using HaneenStore2.DAL.DTOs.Request;
using HaneenStore2.DAL.DTOs.Response;
using HaneenStore2.DAL.Models;
using HaneenStore2.DAL.Repository;
using Mapster;
using Microsoft.AspNetCore.Http.HttpResults;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HaneenStore2.BLL
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }
        public async Task <CategoriesResponse> CreateCategory(CategoriesRequest request)
        {

            var categoris = request.Adapt<Category>();
          
            await _categoryRepository.CreateAync(categoris);
            return categoris.Adapt<CategoriesResponse>();
        }

        public async Task<List<CategoriesResponse>> GetAllCategoriesForAdmin()
        {
            var categories = await _categoryRepository.GetAllAsync();
           
            var response = categories.Adapt<List<CategoriesResponse>>();
            return response;
        }
        public async Task<List<CategoryUserResponse>> GetAllCategoriesForUser(string lang = "en")
        {
            var categories = await _categoryRepository.GetAllAsync();
            var response = categories.BuildAdapter().AddParameters("lang",lang).AdaptToType<List<CategoryUserResponse>>();
            //var response = categories.Adapt<List<CategoryUserResponse>>();
            return response;
        }
        public async Task<BaseResponse> DeleteCategoryAsync(int Id)
        {
            try
            {
                var categoty = await _categoryRepository.FindbyIdAsync(Id);
                if (categoty is null)
                {
                    return new BaseResponse
                    {
                        Success = false,
                        Message = "Category not found"
                    };
                }
                await _categoryRepository.DeleteAsync(categoty);
                return new BaseResponse
                {
                    Success = true,
                    Message = " category Deleted successfully"
                };
            }
            catch (Exception ex)
            {

                return new BaseResponse
                {
                    Success = false,
                    Message = "can not delete category",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task <BaseResponse> ToggleStatus(int Id)
        {
            try {
                var category = await _categoryRepository.FindbyIdAsync(Id);
                if (category is null)
                {
                    return new BaseResponse
                    {
                        Success = false,
                        Message = "Category Not Found"
                    };
                }
                category.Status = category.Status == Status.Active ? Status.InActive : Status.Active;
                await _categoryRepository.UpdateAsync(category);
                return new BaseResponse
                {
                    Success = true,
                    Message = "Category Status changes succssfully"
                };

            }
            catch (Exception ex)
            {
                return new BaseResponse
                {
                    Success = false,
                    Message = "Can't Delete Category",
                    Errors = new List<string> { ex.Message }
                };
            }
        }



            public async Task<BaseResponse> UpdateCategoryAsync(int Id, CategoriesRequest request)
        {
            try
            {
                var category = await _categoryRepository.FindbyIdAsync(Id);
                if (category is null)
                {
                    return new BaseResponse
                    {
                        Success = false,
                        Message = "Category Not Found"
                    };
                }

                if (request.Translations != null) {
                    foreach (var translation in request.Translations)
                    {
                        var exsisting = category.Translations.FirstOrDefault(t => t.Language == translation.Language);
                        if(exsisting is not null)
                        {
                            exsisting.Name = translation.Name;
                        }
                        else
                        {
                            return new BaseResponse
                            {
                                Success = true,
                                Message = $"language{translation.Language} not supported"
                            };
                        }
                    }
                }
                await _categoryRepository.UpdateAsync(category);
                return new BaseResponse
                {
                    Success = true,
                    Message = "Category Updated Successfully"
                };

            }
            catch (Exception ex)
            {
                return new BaseResponse
                {
                    Success = false,
                    Message = "Can't Delete Category",
                    Errors = new List<string> { ex.Message }
                };
            }
        


    }

}
}
