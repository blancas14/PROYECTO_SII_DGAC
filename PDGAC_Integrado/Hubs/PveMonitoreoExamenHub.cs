using Entidades;
using LogicaNegocios;
using Microsoft.AspNet.SignalR;
using PDGAC_Integrado.Security;
using System.Linq;
using System.Threading.Tasks;
using UtilFactoria;

namespace PDGAC_Integrado.Hubs
{
    public class PveMonitoreoExamenHub : Hub
    {
        [UserSystem]
        public void JoinAdmin(string USERNAME)
        {
            new T_GEND_EVALUADOR_EXAM_TEORICO_LN().prd_Join_Evaluador_Exam_Teorico(new T_GEND_EVALUADOR_EXAM_TEORICO
            {
                USERNAME = USERNAME,
                COD_EVALUADOR_EXAMEN_PVE = Context.ConnectionId,
                FEC_REG = Variables.FechaHoy
            });

            var l_Aux_Evaluador_Examen_Pve = new T_GEND_EVALUADOR_EXAM_TEORICO_LN().prd_Select_Evaluador_Exam_Teorico();

            foreach (var o_Aux_Evaluador_Examen_Pve in l_Aux_Evaluador_Examen_Pve)
            {
                Clients.Client(o_Aux_Evaluador_Examen_Pve.COD_EVALUADOR_EXAMEN_PVE).adminJoined(l_Aux_Evaluador_Examen_Pve.Select(o => o.NOMBRE_COMPLETO).Distinct());
            }
        }

        public void EnableQuiz(string CODEXAMENTEORICO)
        {
            Clients.All.quizEnabled(CODEXAMENTEORICO);
        }

        public void CancelQuiz(string CODEXAMENTEORICO)
        {
            Clients.All.quizCanceled(CODEXAMENTEORICO);
        }

        public void FinishQuiz(string CODEXAMENTEORICO)
        {
            Clients.All.quizFinished(CODEXAMENTEORICO);
        }

        public override Task OnDisconnected(bool stopCalled)
        {
            new T_GEND_EVALUADOR_EXAM_TEORICO_LN().prd_Leave_Evaluador_Exam_Teorico(new T_GEND_EVALUADOR_EXAM_TEORICO
            {
                COD_EVALUADOR_EXAMEN_PVE = Context.ConnectionId,
                FEC_ACT = Variables.FechaHoy
            });

            var l_Aux_Evaluador_Examen_Pve = new T_GEND_EVALUADOR_EXAM_TEORICO_LN().prd_Select_Evaluador_Exam_Teorico();

            foreach (var o_Aux_Evaluador_Examen_Pve in l_Aux_Evaluador_Examen_Pve)
            {
                Clients.Client(o_Aux_Evaluador_Examen_Pve.COD_EVALUADOR_EXAMEN_PVE).adminJoined(l_Aux_Evaluador_Examen_Pve.Select(o => o.NOMBRE_COMPLETO).Distinct());
            }

            return base.OnDisconnected(stopCalled);
        }
    }
}