using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Routing;
using Microsoft.AspNet.FriendlyUrls;

namespace OnlineShoppingCentreWebForm
{
    public static class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.MapPageRoute(
                "MyOrderDetails",
                "MyOrders/Details/{orderId}",
                "~/MyOrderDetails.aspx"
            );

            routes.MapPageRoute(
                "ProductDetails",
                "Products/Details/{productId}",
                "~/ProductDetails.aspx"
            );

            var settings = new FriendlyUrlSettings();
            settings.AutoRedirectMode = RedirectMode.Permanent;
            routes.EnableFriendlyUrls(settings);
        }
    }
}
