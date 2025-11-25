using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_ANO_LN
    {
        public List<T_MAE_ANO> prd_pagina_Ano(string Filtro)
        {
            return new T_MAE_ANO_DA().prd_pagina_Ano(Filtro);
        }
        public Dictionary<string, object> prd_inserta_Ano(T_MAE_ANO o_TMAE_ANO)
        {
            return new T_MAE_ANO_DA().prd_inserta_Ano(o_TMAE_ANO);
        }
        public T_MAE_ANO prd_detalle_Ano(T_MAE_ANO o_TMAE_ANO)
        {
            return new T_MAE_ANO_DA().prd_detalle_Ano(o_TMAE_ANO);
        }
        public Dictionary<string, object> prd_actualiza_Ano(T_MAE_ANO o_TMAE_ANO)
        {
            return new T_MAE_ANO_DA().prd_actualiza_ano(o_TMAE_ANO);
        }
        public List<T_MAE_ANO> prd_cb_Ano()
        {
            return new T_MAE_ANO_DA().prd_cb_Ano();
        }
    }
}
