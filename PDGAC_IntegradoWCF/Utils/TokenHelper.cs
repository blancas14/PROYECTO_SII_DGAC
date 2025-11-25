using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.ServiceModel.Web;
using System.Web;

namespace PDGAC_IntegradoWCF.Utils
{
    public static class TokenHelper
    {
        public static string GetUserIdFromToken()
        {
            var token = WebOperationContext.Current.IncomingRequest.Headers["Authorization"].Replace("Bearer ", string.Empty);

            if (string.IsNullOrEmpty(token))
                throw new Exception("Token no proporcionado.");

            var userClaims = GetUserClaimsFromToken(token);

            return userClaims.UserId;
        }

        private static UserClaims GetUserClaimsFromToken(string token)
        {
            var secretKey = ConfigurationManager.AppSettings["JWT_SECRET_KEY"];
            var audienceToken = ConfigurationManager.AppSettings["JWT_AUDIENCE_TOKEN"];
            var issuerToken = ConfigurationManager.AppSettings["JWT_ISSUER_TOKEN"];
            var securityKey = new SymmetricSecurityKey(System.Text.Encoding.Default.GetBytes(secretKey));
            var tokenHandler = new JwtSecurityTokenHandler();

            TokenValidationParameters validationParameters = new TokenValidationParameters()
            {
                ValidAudience = audienceToken,
                ValidIssuer = issuerToken,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = securityKey
            };

            var principal = tokenHandler.ValidateToken(token, validationParameters, out _);
            var userClaimsJson = principal.Claims.FirstOrDefault(c => c.Type == "UserClaims")?.Value;

            if (string.IsNullOrEmpty(userClaimsJson))
                throw new Exception("No se encontraron claims del usuario en el token.");

            return JsonConvert.DeserializeObject<UserClaims>(userClaimsJson);
        }
    }
}