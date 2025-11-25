using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNet.SignalR;

namespace PDGAC_Integrado.Hubs
{
    public class ControlMaquinaHub : Hub
    {
        //public override Task OnDisconnected(bool stopCalled)
        //{
        //    string userToRemove = clientesConectados
        //       .FirstOrDefault(x => x.Value == Context.ConnectionId).Key;

        //    if (userToRemove != null)
        //    {
        //        clientesConectados.Remove(userToRemove);
        //    }

        //    return base.OnDisconnected(stopCalled);
        //}

        /**
         * MODULO DE EXAMENES TEORICOS
         */

        public void enableExamenTeoricoTo(string connectionId, string code)
        {
            Clients.Client(connectionId).enableExamenTeorico(code);
        }

        public void finishExamenTeoricoTo(string connectionId)
        {
            Clients.Client(connectionId).finishExamenTeorico(connectionId);
        }

        public void cancelExamenTeoricoTo(string connectionId)
        {
            Clients.Client(connectionId).cancelExamenTeorico(connectionId);
        }

        /**
         * MODULO DE COMPETENCIA LINGUISTICA
         */
        public void enableEvaluacionComlingTo(string connectionId, string code)
        {
            Clients.Client(connectionId).enableEvaluacionComling(code);
        }

        public void finishEvaluacionComlingTo(string connectionId)
        {
            Clients.Client(connectionId).finishEvaluacionComling();
        }

        public void cancelEvaluacionComlingTo(string connectionId)
        {
            Clients.Client(connectionId).cancelEvaluacionComling();
        }
    }
}