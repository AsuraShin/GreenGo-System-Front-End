using Microsoft.Owin;
using Owin;
using Microsoft.Owin.Security.Cookies;
using Microsoft.AspNet.Identity;

// This attribute tells your project: "Here is the startup file!"
[assembly: OwinStartup(typeof(GreenGo.Startup))]

namespace GreenGo
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            // This is the essential part. It tells your frontend project
            // how to use Cookies to know if a user is logged in.
            app.UseCookieAuthentication(new CookieAuthenticationOptions
            {
                AuthenticationType = DefaultAuthenticationTypes.ApplicationCookie,

                // IMPORTANT: Change "/Account/Login" to the real URL 
                // of your frontend's login page.
                LoginPath = new PathString("/Account/Login")
            });
        }
    }
}