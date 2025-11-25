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
    public class T_MAE_TIPO_SERVICIO_PA_LN
    {
        public List<T_MAE_TIPO_SERVICIO_PA> prd_pagina_tipo_servicio_pa(string Filtro, int NumPag, int CantRegxPag)
        {
            return new T_MAE_TIPO_SERVICIO_PA_DA().prd_pagina_tipo_servicio_pa(Filtro, NumPag, CantRegxPag);
        }
        public List<T_MAE_TIPO_SERVICIO_PA> prd_select_tipo_servicio_pa()
        {
            return new T_MAE_TIPO_SERVICIO_PA_DA().prd_select_tipo_servicio_pa();
        }
        public T_MAE_TIPO_SERVICIO_PA prd_detalle_tipo_servicio_pa(T_MAE_TIPO_SERVICIO_PA o_TMAE_TIPOSERVICIOPA)
        {
            return new T_MAE_TIPO_SERVICIO_PA_DA().prd_detalle_tipo_servicio_pa(o_TMAE_TIPOSERVICIOPA);
        }
        public Dictionary<string, object> prd_inserta_tipo_servicio_pa(T_MAE_TIPO_SERVICIO_PA o_TMAE_TIPOSERVICIOPA)
        {
            return new T_MAE_TIPO_SERVICIO_PA_DA().prd_inserta_tipo_servicio_pa(o_TMAE_TIPOSERVICIOPA);
        }
        public Dictionary<string, object> prd_actualiza_tipo_servicio_pa(T_MAE_TIPO_SERVICIO_PA o_TMAE_TIPOSERVICIOPA)
        {
            return new T_MAE_TIPO_SERVICIO_PA_DA().prd_actualiza_tipo_servicio_pa(o_TMAE_TIPOSERVICIOPA);
        }

        public List<BEAutocomplete> prd_BuscaTipoServicio(string Filtro)
        {
            return new T_MAE_TIPO_SERVICIO_PA_DA().prd_BuscaTipoServicio(Filtro);
        }

        public Dictionary<string, object> prd_UpdateTipoServicio(T_MAE_TIPO_SERVICIO_PA o_MAE_TIPO_SERVICIO_PA)
        {
            return new T_MAE_TIPO_SERVICIO_PA_DA().prd_UpdateTipoServicio(o_MAE_TIPO_SERVICIO_PA);
        }

        public BEReporteSSP prd_rpt_tipo_servicio(int Index)
        {
            return new T_MAE_TIPO_SERVICIO_PA_DA().prd_rpt_tipo_servicio(Index);
        }


    }
}
