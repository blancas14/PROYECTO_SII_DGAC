using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_ALERTA_JIAC_LN
    {
        public Dictionary<string, object> prd_inserta_alertaJIAC(T_GENM_ALERTA_JIAC o_TGENM_ALERTA_JIAC)
        {
            return new T_GENM_ALERTA_JIAC_DA().prd_inserta_alertaJIAC(o_TGENM_ALERTA_JIAC);
        }
        public Dictionary<string, object> prd_actualiza_alertaJIAC(T_GENM_ALERTA_JIAC o_TGENM_ALERTA_JIAC)
        {
            return new T_GENM_ALERTA_JIAC_DA().prd_actualiza_alertaJIAC(o_TGENM_ALERTA_JIAC);
        }
        public List<T_GENM_ALERTA_JIAC> prd_sel_pag_alertaJIAC(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_ALERTA_JIAC_DA().prd_sel_pag_alertaJIAC(descripcion, NumPag, CantRegxPag);
        }
        public T_GENM_ALERTA_JIAC prd_det_alertaJIAC(T_GENM_ALERTA_JIAC o_TGENM_ALERTA_JIAC)
        {
            return new T_GENM_ALERTA_JIAC_DA().prd_det_alertaJIAC(o_TGENM_ALERTA_JIAC);
        }
        public List<T_GENM_ALERTA_JIAC> prd_select_alertaJIAC()
        {
            return new T_GENM_ALERTA_JIAC_DA().prd_select_alertaJIAC();
        }
    }
}
