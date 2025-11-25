using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_HABILITACION_LIC_LN
    {
        public List<T_GENM_HABILITACION_LIC> prd_sel_pag_Habilitacion(string Id_Licencia)
        {
            return new T_GENM_HABILITACION_LIC_DA().prd_sel_pag_Habilitacion(Id_Licencia);
        }
        public Dictionary<string, object> prd_inserta_Habilitacion(T_GENM_HABILITACION_LIC o_TGENM_HABILITACION_LIC)
        {
            return new T_GENM_HABILITACION_LIC_DA().prd_inserta_Habilitacion(o_TGENM_HABILITACION_LIC);
        }
        public T_GENM_HABILITACION_LIC prd_det_habilitacion(T_GENM_HABILITACION_LIC o_TGENM_HABILITACION)
        {
            return new T_GENM_HABILITACION_LIC_DA().prd_det_habilitacion(o_TGENM_HABILITACION);
        }
        public Dictionary<string, object> prd_inserta_suspencion(T_GEND_SUSPENCION_HABILITACION o_TGEND_SUSPENCION_HABILITACION)
        {
            return new T_GENM_HABILITACION_LIC_DA().prd_inserta_suspencion(o_TGEND_SUSPENCION_HABILITACION);
        }
        public Dictionary<string, object> prd_activar_habilitacion(T_GENM_HABILITACION_LIC o_TGENM_HABILITACION_LIC)
        {
            return new T_GENM_HABILITACION_LIC_DA().prd_activar_habilitacion(o_TGENM_HABILITACION_LIC);
        }
        public Dictionary<string, object> prd_act_Habilitacion(T_GENM_HABILITACION_LIC o_TGENM_HABILITACION_LIC)
        {
            return new T_GENM_HABILITACION_LIC_DA().prd_act_Habilitacion(o_TGENM_HABILITACION_LIC);
        }

        public Dictionary<string, object> prd_Eliminar_Habilitacion(T_GENM_HABILITACION_LIC o_TGENM_HABILITACION_LIC)
        {
            return new T_GENM_HABILITACION_LIC_DA().prd_Eliminar_Habilitacion(o_TGENM_HABILITACION_LIC);
        }
    }
}
