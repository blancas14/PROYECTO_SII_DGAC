using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_UIT_LN
    {
        public T_MAE_UIT prd_det_anio_uit(T_MAE_UIT o_MAE_UIT)
        {
            return new T_MAE_UIT_DA().prd_det_anio_uit(o_MAE_UIT);
        }

        public List<T_MAE_UIT> prd_sel_pag_GestionUIT(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_UIT_DA().prd_sel_pag_GestionUIT(descripcion, NumPag, CantRegxPag);
        }

        public T_MAE_UIT prd_det_GestionUIT(string descripcion)
        {
            return new T_MAE_UIT_DA().prd_det_GestionUIT(descripcion);
        }
        public T_MAE_ANO prd_detalle_Ano(T_MAE_ANO o_T_MAE_ANO)
        {
            return new T_MAE_UIT_DA().prd_detalle_Ano(o_T_MAE_ANO);
        }

        public Dictionary<string, object> prd_inserta_UIT(T_MAE_UIT oT_MAE_UIT)
        {
            return new T_MAE_UIT_DA().prd_inserta_UIT(oT_MAE_UIT);
        }

        public Dictionary<string, object> prd_actualiza_UIT(T_MAE_UIT oT_MAE_UIT)
        {
            return new T_MAE_UIT_DA().prd_actualiza_UIT(oT_MAE_UIT);
        }
    }
}
