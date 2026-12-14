#if NETFRAMEWORK
using System.Web;
#endif

namespace eShopLegacy.Utilities
{
    public class WebHelper
    {
#if NETFRAMEWORK
        public static string UserAgent => HttpContext.Current.Request.UserAgent;
#endif
    }
}
