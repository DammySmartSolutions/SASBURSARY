using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(PayrollManager.Startup))]
namespace PayrollManager
{
    public partial class Startup {
        public void Configuration(IAppBuilder app) {
            ConfigureAuth(app);
        }
    }
}
