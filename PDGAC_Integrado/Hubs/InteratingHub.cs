using Microsoft.AspNet.SignalR;
using PDGAC_Integrado.Security;
using System.Linq;
using System.Threading.Tasks;

namespace PDGAC_Integrado
{
    public class InteratingHub : Hub
    {

        public override Task OnConnected()
        {
            var pageKey = Context.QueryString["pageKey"];
            if (!string.IsNullOrEmpty(pageKey))
                return Groups.Add(Context.ConnectionId, pageKey);

            return base.OnConnected();
        }

        // Método opcional si quieres emitir desde el cliente (normalmente se emite desde el servidor/controlador)
        public void NotifyChanged(string pageKey, object payload)
        {
            // Enviar a todos MENOS al que originó (para que otros vean el cambio)
            Clients.OthersInGroup(pageKey).dataChanged(payload);
        }

        public void PingAll(string msg)
        {
            Clients.All.pong("pong: " + msg + " / " + Context.ConnectionId);
        }

    }
}
