using HaneenStore2.BLL;
using HaneenStore2.BLL.Service;
using HaneenStore2.DAL.Repository;
using HaneenStore2.DAL.Utilities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace HaneenStore2.PL
{
    public static class AppConfiguration
    {
        public static void Config(IServiceCollection Services)
        {

      Services.AddScoped<ICategoryService, CategoryService>();
         Services.AddScoped<ICategoryRepository, CategoryRepository>();
            Services.AddScoped<ISeedData, UserSeedData>();
           Services.AddScoped<ISeedData, RoleSeedData>();
            
           Services.AddScoped<IAuthenticationService, AuthentucationService>();
           Services.AddTransient<IEmailSender, EmailSender>();
        }
    }
}
