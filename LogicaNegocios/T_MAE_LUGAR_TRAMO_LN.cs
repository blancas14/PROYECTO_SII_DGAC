using AccesoDatos;
using Entidades;
using Entidades.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_LUGAR_TRAMO_LN
    {
        public List<T_MAE_LUGAR_TRAMO> prd_select_lugar_tramo()
        {
            return new T_MAE_LUGAR_TRAMO_DA().prd_select_lugar_tramo();
        }
        public List<T_MAE_LUGAR_TRAMO> prd_sel_pag_LugarTramo(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_LUGAR_TRAMO_DA().prd_sel_pag_LugarTramo(descripcion, NumPag, CantRegxPag);
        }
        public T_MAE_LUGAR_TRAMO prd_det_LugarTramo(T_MAE_LUGAR_TRAMO o_MAE_LUGAR_TRAMO)
        {
            return new T_MAE_LUGAR_TRAMO_DA().prd_det_LugarTramo(o_MAE_LUGAR_TRAMO);
        }
        public Dictionary<string, object> prd_inserta_LugarTramo(T_MAE_LUGAR_TRAMO o_MAE_LUGAR_TRAMO)
        {
            return new T_MAE_LUGAR_TRAMO_DA().prd_inserta_LugarTramo(o_MAE_LUGAR_TRAMO);
        }
        public Dictionary<string, object> prd_actualiza_LugarTramo(T_MAE_LUGAR_TRAMO o_MAE_LUGAR_TRAMO)
        {
            return new T_MAE_LUGAR_TRAMO_DA().prd_actualiza_LugarTramo(o_MAE_LUGAR_TRAMO);
        }
        public List<BEAutocomplete> prd_BuscaLugarTramo(string Filtro)
        {
            return new T_MAE_LUGAR_TRAMO_DA().prd_BuscaLugarTramo(Filtro);
        }
        

    }
}
