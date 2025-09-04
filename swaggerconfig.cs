using System.Web.Http;
using WebActivatorEx;
using Swashbuckle.Application;

[assembly: PreApplicationStartMethod(typeof(T_Ecommerce.App_Start.SwaggerConfig), "Register")]

namespace T_Ecommerce.App_Start
{
    public class SwaggerConfig
    {
        public static void Register()
        {
            GlobalConfiguration.Configuration
                .EnableSwagger(c =>
                {
                    c.SingleApiVersion("v1", "T-Ecommerce API");
                   
                })
                .EnableSwaggerUi();
        }

        
    }
}
