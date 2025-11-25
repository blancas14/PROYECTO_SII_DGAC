using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_LUGAR_INSPECCION_PA_LN
    {
        public List<T_MAE_LUGAR_INSPECCION_PA> prd_pagina_lugar_inspeccion_pa(string Filtro, int NumPag, int CantRegxPag)
        {
            return new T_MAE_LUGAR_INSPECCION_PA_DA().prd_pagina_lugar_inspeccion_pa(Filtro, NumPag, CantRegxPag);
        }
        public T_MAE_LUGAR_INSPECCION_PA prd_detalle_lugar_inspeccion_pa(T_MAE_LUGAR_INSPECCION_PA o_TMAE_LUGARINSPECCIONPA)
        {
            return new T_MAE_LUGAR_INSPECCION_PA_DA().prd_detalle_lugar_inspeccion_pa(o_TMAE_LUGARINSPECCIONPA);
        }
        public Dictionary<string, object> prd_inserta_lugar_inspeccion_pa(T_MAE_LUGAR_INSPECCION_PA o_TMAE_LUGARINSPECCIONPA)
        {
            return new T_MAE_LUGAR_INSPECCION_PA_DA().prd_inserta_lugar_inspeccion_pa(o_TMAE_LUGARINSPECCIONPA);
        }
        public Dictionary<string, object> prd_actualiza_lugar_inspeccion_pa(T_MAE_LUGAR_INSPECCION_PA o_TMAE_LUGARINSPECCIONPA)
        {
            return new T_MAE_LUGAR_INSPECCION_PA_DA().prd_actualiza_lugar_inspeccion_pa(o_TMAE_LUGARINSPECCIONPA);
        }
    }
}
