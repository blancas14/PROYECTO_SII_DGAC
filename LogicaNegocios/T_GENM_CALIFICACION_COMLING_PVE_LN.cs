using AccesoDatos;
using Entidades;
using Entidades.Partial;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_CALIFICACION_COMLING_PVE_LN
    {
        public List<T_GENM_CALIFICACION_COMLING_PVE> prd_Search_Calificacion_Comling_Pve(T_GENM_CALIFICACION_COMLING_PVE p_Genm_Examen_Comling_Pve, int NumPag, int CantRegxPag)
        {
            return new T_GENM_CALIFICACION_COMLING_PVE_DA().prd_Search_Calificacion_Comling_Pve(p_Genm_Examen_Comling_Pve, NumPag, CantRegxPag);
        }
        public T_GENM_CALIFICACION_RFORM prd_Get_Validar_PartialScore_Pve(string XID_EXAMEN_COMLING_PVE, string ID_USUARIO_CALIFICADOR)
        {
            return new T_GENM_CALIFICACION_COMLING_PVE_DA().prd_Get_Validar_PartialScore_Pve(XID_EXAMEN_COMLING_PVE, ID_USUARIO_CALIFICADOR);
        }
        public  Dictionary<string, object> prod_Insertar_Calificacion(T_GENM_CALIFICACION_RFORM calificacionn)
        {
            return new T_GENM_CALIFICACION_COMLING_PVE_DA().prod_Insertar_Calificacion(calificacionn);
        }
        public T_GENM_CALIFICACION_RFORM prd_Get_Calificacion_Comling_Pve(string XID_EXAMEN_COMLING_PVE, int NRO_PREGUNTA, string ID_USUARIO_CALIFICADOR)
        {
            return new T_GENM_CALIFICACION_COMLING_PVE_DA().prd_Get_Calificacion_Comling_Pve( XID_EXAMEN_COMLING_PVE,  NRO_PREGUNTA,  ID_USUARIO_CALIFICADOR);
        }
        public T_GENM_CALIFICACION_RFORM prd_Get_Calificacion_Evaluador_Pve(string XID_EXAMEN_COMLING_PVE, string ID_USUARIO_CALIFICADOR)
        {
            return new T_GENM_CALIFICACION_COMLING_PVE_DA().prd_Get_Calificacion_Evaluador_Pve(XID_EXAMEN_COMLING_PVE, ID_USUARIO_CALIFICADOR);
        }


        public Dictionary<string, object> prod_Insertar_InterRating(List<T_GENM_RESULTA_INTRA_RATING> IntraRating, List<T_GENM_COMENTARIO_INTER_RATING> comentarios)
        {
            return new T_GENM_CALIFICACION_COMLING_PVE_DA().prod_Insertar_InterRating(IntraRating, comentarios);
        }
        public Dictionary<string, object> prod_Insertar_IntraRating(List<T_GENM_RESULTA_INTRA_RATING> IntraRating)
        {
            return new T_GENM_CALIFICACION_COMLING_PVE_DA().prod_Insertar_IntraRating(IntraRating);
        }
        public Dictionary<string, object> prod_RegistrarAsignacion(T_GENM_CALIFICACION_USUARIO Asignacion)
        {
            return new T_GENM_CALIFICACION_COMLING_PVE_DA().prod_RegistrarAsignacion(Asignacion);
        }
        public Dictionary<string, object> prod_EliminarAsignacion(T_GENM_CALIFICACION_USUARIO Asignacion)
        {
            return new T_GENM_CALIFICACION_COMLING_PVE_DA().prod_EliminarAsignacion(Asignacion);
        }
        public List<T_GENM_RESULTA_INTRA_RATING> prd_Search_Resulta_Intra_Rating(string XID_EXAMEN_COMLING_PVE, string XID_USUARIO_CALIFICADOR)
        {
            return new T_GENM_CALIFICACION_COMLING_PVE_DA().prd_Search_Resulta_Intra_Rating(XID_EXAMEN_COMLING_PVE, XID_USUARIO_CALIFICADOR);
        }
        public T_GENM_RE_INTRA_RATING prd_Search_Resulta_Inter_Rating(string XID_EXAMEN_COMLING_PVE, string XID_USUARIO_CALIFICADOR)
        {
            return new T_GENM_CALIFICACION_COMLING_PVE_DA().prd_Search_Resulta_Inter_Rating(XID_EXAMEN_COMLING_PVE, XID_USUARIO_CALIFICADOR);
        }
        public List<T_GENM_CALIFICADOR_ASIGNADO> GetCalificadoresPorEvaluacion(string XID_EXAMEN_COMLING_PVE)
        {
            return new T_GENM_CALIFICACION_COMLING_PVE_DA().GetCalificadoresPorEvaluacion(XID_EXAMEN_COMLING_PVE);
        }
        public Dictionary<string, object> prod_updateNroCalificador(string XID_EVALUACION_COMLING_PVE, int nroCalificador)
        {
            return new T_GENM_CALIFICACION_COMLING_PVE_DA().prod_updateNroCalificador(XID_EVALUACION_COMLING_PVE, nroCalificador);
        }

        public Dictionary<string, object> prod_update_Conformidad_Evaluador_Interating(string XID_EVALUACION_COMLING_PVE, string XID_CONFORMIDAD_EVALUADOR, string XID_USUARIO_CALIFICADOR)
        {
            return new T_GENM_CALIFICACION_COMLING_PVE_DA().prod_update_Conformidad_Evaluador_Interating(XID_EVALUACION_COMLING_PVE, XID_CONFORMIDAD_EVALUADOR, XID_USUARIO_CALIFICADOR);
        }


    }
}
