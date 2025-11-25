using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TRIPULACION_LN
    {
        public List<T_MAE_TRIPULACION> prd_select_tipo_tripulacion()
        {
            return new T_MAE_TRIPULACION_DA().prd_select_tipo_tripulacion();
        }
        public List<T_MAE_TRIPULACION> prd_sel_pag_tripulacion(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_TRIPULACION_DA().prd_sel_pag_tripulacion(descripcion, NumPag, CantRegxPag);
        }
        public Dictionary<string, object> prd_inserta_Tripulacion(T_MAE_TRIPULACION o_TMAE_TRIPULACION)
        {
            return new T_MAE_TRIPULACION_DA().prd_inserta_Tripulacion(o_TMAE_TRIPULACION);
        }
        public T_MAE_TRIPULACION prd_det_Tripulacion(T_MAE_TRIPULACION o_MAE_TRIPULACION)
        {
            return new T_MAE_TRIPULACION_DA().prd_det_Tripulacion(o_MAE_TRIPULACION);
        }
        public Dictionary<string, object> prd_actualiza_Tripulacion(T_MAE_TRIPULACION o_TMAE_TRIPULACION)
        {
            return new T_MAE_TRIPULACION_DA().prd_actualiza_Tripulacion(o_TMAE_TRIPULACION);
        }
    }
}
