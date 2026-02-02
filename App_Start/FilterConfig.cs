using System.Web;
using System.Web.Mvc;

namespace Modo_Administrador_Sistema_Belleza
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
