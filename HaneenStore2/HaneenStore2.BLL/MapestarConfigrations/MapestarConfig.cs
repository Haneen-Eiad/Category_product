using HaneenStore2.DAL.DTOs.Response;
using HaneenStore2.DAL.Models;
using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HaneenStore2.BLL.MapestarConfigrations
{
    public static class MapestarConfig
    {
        public static void MapesterConfRegister()
        {
            //TypeAdapterConfig<Category, CategoriesResponse>.NewConfig()
            //    .Map(dest => dest.Category_Id, source => source.Id).TwoWays();
            TypeAdapterConfig<Category, CategoriesResponse>.NewConfig()
                 .Map(dest => dest.CreatedBy, source => source.User.UserName);
            TypeAdapterConfig<Category, CategoryUserResponse>.NewConfig()
                 .Map(dest => dest.Name,source => source.Translations.Where(t => t.Language == MapContext.Current.Parameters["lang"].ToString()).Select(t => t.Name).FirstOrDefault());
        }
    }
}
