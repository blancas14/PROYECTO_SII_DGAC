using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilFactoria;

namespace LogicaNegocios
{
    public class T_GENM_PV_AUTOR_EVALUACION_LN
    {
        public List<T_GENM_PV_AUTOR_EVALUACION> Prd_Pagina_Autor_Evaluacion(string Id_PvAreaEvaluacion, string Str_Usuario, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_PV_AUTOR_EVALUACION_DA().Prd_Pagina_Autor_Evaluacion(Id_PvAreaEvaluacion, Str_Usuario, NumPag, CantRegxPag);
        }
        public T_GENM_PV_AUTOR_EVALUACION Prd_Detalle_Autor_Evaluacion(T_GENM_PV_AUTOR_EVALUACION o_GENM_PV_AUTOR_EVALUACION)
        {
            return new T_GENM_PV_AUTOR_EVALUACION_DA().Prd_Detalle_Autor_Evaluacion(o_GENM_PV_AUTOR_EVALUACION);
        }
        public Dictionary<string, object> Prd_Insertar_Autor_Evaluacion(T_GENM_PV_AUTOR_EVALUACION o_GENM_PV_AUTOR_EVALUACION)
        {
            return new T_GENM_PV_AUTOR_EVALUACION_DA().Prd_Insertar_Autor_Evaluacion(o_GENM_PV_AUTOR_EVALUACION);
        }
        public Dictionary<string, object> Prd_Actualiza_Autor_Evaluacion(T_GENM_PV_AUTOR_EVALUACION o_GENM_PV_AUTOR_EVALUACION)
        {
            return new T_GENM_PV_AUTOR_EVALUACION_DA().Prd_Actualiza_Autor_Evaluacion(o_GENM_PV_AUTOR_EVALUACION);
        }
        public List<T_GENM_PERSONA_NATURAL> Prd_Select_Colaborador(string NOMBRE_COMPLETO)
        {
            return new T_GENM_PV_AUTOR_EVALUACION_DA().Prd_Select_Colaborador(NOMBRE_COMPLETO);
        }
        public T_GENM_TRABAJADOR Prd_Detalle_Colaborador(string xid_usuario)
        {
            return new T_GENM_PV_AUTOR_EVALUACION_DA().Prd_Detalle_Colaborador(xid_usuario);
        }    
    }
}
