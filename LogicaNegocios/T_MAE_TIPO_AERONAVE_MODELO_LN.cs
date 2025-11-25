using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_AERONAVE_MODELO_LN
    {
        public Dictionary<string, object> prd_inserta_tipo_aeronave_pa(T_MAE_TIPO_AERONAVE_MODELO o_T_MAE_TIPO_AERONAVE_MODELO)
        {
            return new T_MAE_TIPO_AERONAVE_MODELO_DA().prd_inserta_tipo_aeronave_pa(o_T_MAE_TIPO_AERONAVE_MODELO);
        }
        public List<T_MAE_TIPO_AERONAVE_MODELO> prd_sel_pag_tipo_aeronave_pa(string txtDescripcion, string txtAbreviacion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_TIPO_AERONAVE_MODELO_DA().prd_sel_pag_tipo_aeronave_pa(txtDescripcion, txtAbreviacion, NumPag, CantRegxPag);
        }
        public T_MAE_TIPO_AERONAVE_MODELO prd_sel_tipo_aero_modelo(string Id_Tipo_Aeronave_Modelo)
        {
            return new T_MAE_TIPO_AERONAVE_MODELO_DA().prd_sel_tipo_aero_modelo(Id_Tipo_Aeronave_Modelo);
        }
        public Dictionary<string, object> prd_actualiza_tipo_aeronave_pa(T_MAE_TIPO_AERONAVE_MODELO o_T_MAE_TIPO_AERONAVE_MODELO)
        {
            return new T_MAE_TIPO_AERONAVE_MODELO_DA().prd_actualiza_tipo_aeronave_pa(o_T_MAE_TIPO_AERONAVE_MODELO);
        }
        public List<T_MAE_TIPO_AERONAVE_MODELO> prd_sel_aeronave_modelo()
        {
            return new T_MAE_TIPO_AERONAVE_MODELO_DA().prd_sel_aeronave_modelo();
        }
        public List<T_GEND_TP_AERO_PERSONA_JUR> prd_sel_pag_tipo_aeronave_pj(string id_persona_juridica, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_TIPO_AERONAVE_MODELO_DA().prd_sel_pag_tipo_aeronave_pj(id_persona_juridica, NumPag, CantRegxPag);
        }
        public Dictionary<string, object> prd_inserta_Tipo_Modelo_PJ(T_GEND_TP_AERO_PERSONA_JUR o_GEND_TP_AERO_PERSONA_JUR)
        {
            return new T_MAE_TIPO_AERONAVE_MODELO_DA().prd_inserta_Tipo_Modelo_PJ(o_GEND_TP_AERO_PERSONA_JUR);
        }
        public Dictionary<string, object> prd_Eliminar_Tipo_Modelo_PJ(T_GEND_TP_AERO_PERSONA_JUR o_TGEND_TP_AERO_PERSONA_JUR)
        {
            return new T_MAE_TIPO_AERONAVE_MODELO_DA().prd_Eliminar_Tipo_Modelo_PJ(o_TGEND_TP_AERO_PERSONA_JUR);
        }
    }
}
