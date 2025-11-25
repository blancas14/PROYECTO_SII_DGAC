using Microsoft.Owin;
using Microsoft.Owin.Cors;
using Owin;
using System.Threading.Tasks;
using System.Web.Cors;
using UtilFactoria;

[assembly: OwinStartup(typeof(PDGAC_Integrado.Startup))]
namespace PDGAC_Integrado
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            string allowedOrigin = ConfigHelper.GetSetting("UrlPveDGAC");

            var corsPolicy = new CorsOptions
            {
                PolicyProvider = new CorsPolicyProvider
                {
                    PolicyResolver = context =>
                    {
                        var policy = new CorsPolicy();
                        policy.Origins.Add(allowedOrigin);
                        policy.AllowAnyMethod = true;
                        policy.AllowAnyHeader = true;
                        policy.SupportsCredentials = true;
                        return Task.FromResult(policy);
                    }
                }
            };

            app.UseCors(corsPolicy);
            app.MapSignalR();
        }
    }
}