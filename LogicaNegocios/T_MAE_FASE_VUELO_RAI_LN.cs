using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_FASE_VUELO_RAI_LN
    {
        public List<T_MAE_FASE_VUELO_RAI> prd_sel_pag_FaseVuelo(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_FASE_VUELO_RAI_DA().prd_sel_pag_FaseVuelo(descripcion, NumPag, CantRegxPag);
        }
        public T_MAE_FASE_VUELO_RAI prd_det_FaseVueloRai(T_MAE_FASE_VUELO_RAI o_MAE_FASE_VUELO_RAI)
        {
            return new T_MAE_FASE_VUELO_RAI_DA().prd_det_FaseVueloRai(o_MAE_FASE_VUELO_RAI);
        }
        public Dictionary<string, object> prd_inserta_FaseVueloRai(T_MAE_FASE_VUELO_RAI o_MAE_FASE_VUELO_RAI)
        {
            return new T_MAE_FASE_VUELO_RAI_DA().prd_inserta_FaseVueloRai(o_MAE_FASE_VUELO_RAI);
        }
        public Dictionary<string, object> prd_actualiza_FaseVueloRai(T_MAE_FASE_VUELO_RAI o_MAE_FASE_VUELO_RAI)
        {
            return new T_MAE_FASE_VUELO_RAI_DA().prd_actualiza_FaseVueloRai(o_MAE_FASE_VUELO_RAI);
        }
    }
}
