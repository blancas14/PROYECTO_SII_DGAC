using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace LogicaNegocios
{
    public class T_MAE_TIPO_EXAMEN_MEDICO_LN
    {
        public List<T_MAE_TIPO_EXAMEN_MEDICO> prd_sel_pag_tipo_examen_medico(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_TIPO_EXAMEN_MEDICO_DA().prd_sel_pag_tipo_examen_medico(descripcion, NumPag, CantRegxPag);
        }
        public Dictionary<string, object> prd_inserta_tip_examen_medico(T_MAE_TIPO_EXAMEN_MEDICO o_TMAE_NACIONALIDAD)
        {
            return new T_MAE_TIPO_EXAMEN_MEDICO_DA().prd_inserta_tip_examen_medico(o_TMAE_NACIONALIDAD);
        }
        public T_MAE_TIPO_EXAMEN_MEDICO prd_det_Tipo_Examen_Medico(T_MAE_TIPO_EXAMEN_MEDICO o_TMAE_NACIONALIDAD)
        {
            return new T_MAE_TIPO_EXAMEN_MEDICO_DA().prd_det_Tipo_Examen_Medico(o_TMAE_NACIONALIDAD);
        }
        public Dictionary<string, object> prd_act_tip_examen_medico(T_MAE_TIPO_EXAMEN_MEDICO o_TMAE_NACIONALIDAD)
        {
            return new T_MAE_TIPO_EXAMEN_MEDICO_DA().prd_act_tip_examen_medico(o_TMAE_NACIONALIDAD);
        }
    }
}
