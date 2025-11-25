using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_INSPECCION_MEDICO_LN
    {
        public List<T_MAE_TIPO_INSPECCION_MEDICO> prd_get_tipo_insp_med()
        {
            return new T_MAE_TIPO_INSPECCION_MEDICO_DA().prd_get_tipo_insp_med();
        }
        public List<T_MAE_TIPO_INSPECCION_MEDICO> prd_pagina_tipo_insp_med(string DESCRIPCION, int page = 1, int pageSize = 10)
        {
            return new T_MAE_TIPO_INSPECCION_MEDICO_DA().prd_pagina_tipo_insp_med(DESCRIPCION, page, pageSize);
        }
        public Dictionary<string, object> prd_inserta_tipo_insp_med(T_MAE_TIPO_INSPECCION_MEDICO objTipoInspMedico)
        {
            return new T_MAE_TIPO_INSPECCION_MEDICO_DA().prd_inserta_tipo_insp_med(objTipoInspMedico);
        }
        public Dictionary<string, object> prd_update_tipo_insp_med(T_MAE_TIPO_INSPECCION_MEDICO objTipoInspMedico)
        {
            return new T_MAE_TIPO_INSPECCION_MEDICO_DA().prd_update_tipo_insp_med(objTipoInspMedico);
        }
        public T_MAE_TIPO_INSPECCION_MEDICO prd_detalle_tipo_insp_med(T_MAE_TIPO_INSPECCION_MEDICO objTipoInspMedico)
        {
            return new T_MAE_TIPO_INSPECCION_MEDICO_DA().prd_detalle_tipo_insp_med(objTipoInspMedico);
        }
        public List<T_MAE_TIPO_INSPECCION_MEDICO> prd_get_tipo_insp_giro(int Id_Giro)
        {
            return new T_MAE_TIPO_INSPECCION_MEDICO_DA().prd_get_tipo_insp_giro(Id_Giro);
        }
        public List<T_MAE_TIPO_INSPECCION_MEDICO> prd_tip_insp_x_planif(string XID_PLAN_MEDICO, int ID_GIRO, int ID_PERSONA_JURIDICA, string XID_ANO, int ID_MES, int ID_HABILITACION = 0, int ID_PERSONA_NATRUAL = 0, int IdAerodromo = 0)
        {
            return new T_MAE_TIPO_INSPECCION_MEDICO_DA().prd_tip_insp_x_planif(XID_PLAN_MEDICO, ID_GIRO, ID_PERSONA_JURIDICA, XID_ANO, ID_MES, ID_HABILITACION, ID_PERSONA_NATRUAL, IdAerodromo);
        }
        public List<T_MAE_TIPO_INSPECCION_MEDICO> prd_get_tip_insp_pv(T_GENM_PROGRAMACION_MEDICO o_Programacion)
        {
            return new T_MAE_TIPO_INSPECCION_MEDICO_DA().prd_get_tip_insp_pv(o_Programacion);
        }
        public List<T_MAE_TIPO_INSPECCION_MEDICO> prd_get_tipo_insp_medico(int Id_Giro)
        {
            return new T_MAE_TIPO_INSPECCION_MEDICO_DA().prd_get_tipo_insp_medico(Id_Giro);
        }
    }
}
