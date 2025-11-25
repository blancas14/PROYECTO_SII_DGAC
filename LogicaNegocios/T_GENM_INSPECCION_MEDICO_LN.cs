using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_INSPECCION_MEDICO_LN
    {
        public T_GENM_INSPECCION_MEDICO prd_get_datos_medico(T_GENM_INSPECCION_MEDICO o_ListaVerificacion)
        {
            return new T_GENM_INSPECCION_MEDICO_DA().prd_get_datos_medico(o_ListaVerificacion);
        }

        public T_GENM_INSPECCION_MEDICO prd_get_datos_inspeccion(T_GENM_INSPECCION_MEDICO o_ListaVerificacion)
        {
            return new T_GENM_INSPECCION_MEDICO_DA().prd_get_datos_inspeccion(o_ListaVerificacion);
        }

        public Dictionary<string, object> prd_inserta_inspeccion(T_GENM_INSPECCION_MEDICO o_T_GENM_INSPECCION_MEDICO)
        {
            return new T_GENM_INSPECCION_MEDICO_DA().prd_inserta_inspeccion(o_T_GENM_INSPECCION_MEDICO);
        }

        public Dictionary<string, object> prd_actualiza_inspeccion(T_GENM_INSPECCION_MEDICO o_T_GENM_INSPECCION_MEDICO)
        {
            return new T_GENM_INSPECCION_MEDICO_DA().prd_actualiza_inspeccion(o_T_GENM_INSPECCION_MEDICO);
        }

        public T_GENM_INSPECCION_MEDICO prd_detalle_inspeccion(string Index)
        {
            return new T_GENM_INSPECCION_MEDICO_DA().prd_detalle_inspeccion(Index);
        }
        public T_GENM_INSPECCION_MEDICO prd_get_datos_inspeccion_np(T_GENM_INSPECCION_MEDICO o_ListaVerificacion)
        {
            return new T_GENM_INSPECCION_MEDICO_DA().prd_get_datos_inspeccion_np(o_ListaVerificacion);
        }

        public Dictionary<string, object> prd_inserta_insp_no_prog(T_GENM_INSPECCION_MEDICO o_T_GENM_INSPECCION_MEDICO)
        {
            return new T_GENM_INSPECCION_MEDICO_DA().prd_inserta_insp_no_prog(o_T_GENM_INSPECCION_MEDICO);
        }
        public Dictionary<string, object> prd_update_insp_no_prog(T_GENM_INSPECCION_MEDICO o_T_GENM_INSPECCION_MEDICO)
        {
            return new T_GENM_INSPECCION_MEDICO_DA().prd_update_insp_no_prog(o_T_GENM_INSPECCION_MEDICO);
        }
        public bool prd_get_inspeccion_levantada(string In_Id_Actividad_DS)
        {
            return new T_GENM_INSPECCION_MEDICO_DA().prd_get_inspeccion_levantada(In_Id_Actividad_DS);
        }
    }
}
