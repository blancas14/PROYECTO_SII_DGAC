using PDGAC_IntegradoWCF.Filters;
using PDGAC_IntegradoWCF.Interfaces;
using PDGAC_IntegradoWCF.Models;
using PDGAC_IntegradoWCF.Utils;
using System.Configuration;
using System.ServiceModel.Web;
using UPDGAC_IntegradoWCF.Utils;

namespace PDGAC_IntegradoWCF
{
    [AutomapServiceBehavior]
    public class LoginService : ILoginService
    {
        public StatusResponse Login(T_GENM_USUARIO_WCF o_GENM_USUARIO)
        {
            var response = new StatusResponse();

            if (!IsValidUser(o_GENM_USUARIO.USUARIO, o_GENM_USUARIO.PASSWORD))
            {
                WebOperationContext.Current.OutgoingResponse.StatusCode = System.Net.HttpStatusCode.Unauthorized;
                response.Success = false;
                response.Code = "401";
                response.Message = "Acceso no autorizado";
                return response;
            }

            var token = TokenGenerator.GenerateTokenJwt(o_GENM_USUARIO.USUARIO);
            response.Success = true;
            response.Code = "200";
            response.Message = token;

            return response;
        }

        private bool IsValidUser(string username, string password)
        {
            var usuarioTUPA = ConfigurationManager.AppSettings["UsuarioTUPA"].ToString();
            var passwordTUPA = ConfigurationManager.AppSettings["PasswordTUPA"].ToString();

            if (username == usuarioTUPA && password == passwordTUPA)
                return true;
            else
                return false;
        }
    }
}
