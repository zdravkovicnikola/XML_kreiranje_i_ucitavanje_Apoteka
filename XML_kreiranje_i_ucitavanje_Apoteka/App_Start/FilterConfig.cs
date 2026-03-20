using System.Web;
using System.Web.Mvc;

namespace XML_kreiranje_i_ucitavanje_Apoteka
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
