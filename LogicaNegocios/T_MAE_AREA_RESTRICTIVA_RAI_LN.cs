using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_AREA_RESTRICTIVA_RAI_LN
    {
        public List<T_MAE_AREA_RESTRICTIVA_RAI> prd_sel_pag_AreaRestrictiva(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_AREA_RESTRICTIVA_RAI_DA().prd_sel_pag_AreaRestrictiva(descripcion, NumPag, CantRegxPag);
        }
        public T_MAE_AREA_RESTRICTIVA_RAI prd_det_AreaRestrictiva(T_MAE_AREA_RESTRICTIVA_RAI o_MAE_AREA_RESTRICTIVA_RAI)
        {
            return new T_MAE_AREA_RESTRICTIVA_RAI_DA().prd_det_AreaRestrictiva(o_MAE_AREA_RESTRICTIVA_RAI);
        }
        public Dictionary<string, object> prd_inserta_AreaRestrictiva(T_MAE_AREA_RESTRICTIVA_RAI o_MAE_AREA_RESTRICTIVA_RAI)
        {
            return new T_MAE_AREA_RESTRICTIVA_RAI_DA().prd_inserta_AreaRestrictiva(o_MAE_AREA_RESTRICTIVA_RAI);
        }
        public Dictionary<string, object> prd_actualiza_AreaRestrictiva(T_MAE_AREA_RESTRICTIVA_RAI o_MAE_AREA_RESTRICTIVA_RAI)
        {
            return new T_MAE_AREA_RESTRICTIVA_RAI_DA().prd_actualiza_AreaRestrictiva(o_MAE_AREA_RESTRICTIVA_RAI);
        }
    }
}
