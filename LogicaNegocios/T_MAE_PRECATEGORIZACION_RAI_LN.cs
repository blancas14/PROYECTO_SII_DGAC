using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_PRECATEGORIZACION_RAI_LN
    {
        public List<T_MAE_PRECATEGORIZACION_RAI> prd_sel_pag_Precategorizacion(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_PRECATEGORIZACION_RAI_DA().prd_sel_pag_Precategorizacion(descripcion, NumPag, CantRegxPag);
        }
        public T_MAE_PRECATEGORIZACION_RAI prd_det_Precategorizacion(T_MAE_PRECATEGORIZACION_RAI o_MAE_PRECATEGORIZACION_RAI)
        {
            return new T_MAE_PRECATEGORIZACION_RAI_DA().prd_det_Precategorizacion(o_MAE_PRECATEGORIZACION_RAI);
        }
        public Dictionary<string, object> prd_inserta_LugarTramo(T_MAE_PRECATEGORIZACION_RAI o_MAE_PRECATEGORIZACION_RAI)
        {
            return new T_MAE_PRECATEGORIZACION_RAI_DA().prd_inserta_Precategorizacion(o_MAE_PRECATEGORIZACION_RAI);
        }
        public Dictionary<string, object> prd_actualiza_LugarTramo(T_MAE_PRECATEGORIZACION_RAI o_MAE_PRECATEGORIZACION_RAI)
        {
            return new T_MAE_PRECATEGORIZACION_RAI_DA().prd_actualiza_Precategor(o_MAE_PRECATEGORIZACION_RAI);
        }
    }
}
