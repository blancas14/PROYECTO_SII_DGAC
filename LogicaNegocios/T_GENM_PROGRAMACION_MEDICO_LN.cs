using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_PROGRAMACION_MEDICO_LN
    {
        public T_GENM_PROGRAMACION_MEDICO prd_select_programacion(T_GENM_PROGRAMACION_MEDICO o_Programacion)
        {
            return new T_GENM_PROGRAMACION_MEDICO_DA().prd_select_programacion(o_Programacion);
        }
        public T_GENM_PROGRAMACION_MEDICO prd_sel_det_programacion()
        {
            return new T_GENM_PROGRAMACION_MEDICO_DA().prd_sel_det_programacion();
        }
        public Dictionary<string, object> prd_inserta_orden_inspeccion(T_GENM_PROGRAMACION_MEDICO o_Programacion)
        {
            return new T_GENM_PROGRAMACION_MEDICO_DA().prd_inserta_orden_inspeccion(o_Programacion);
        }
        public T_GENM_PROGRAMACION_MEDICO prd_get_programacion(string XID_PROGRAMACION_MEDICO)
        {
            return new T_GENM_PROGRAMACION_MEDICO_DA().prd_get_programacion(XID_PROGRAMACION_MEDICO);
        }
        public Dictionary<string, object> prd_edita_programacion(T_GENM_PROGRAMACION_MEDICO o_Programacion)
        {
            return new T_GENM_PROGRAMACION_MEDICO_DA().prd_edita_programacion(o_Programacion);
        }
    }
}
