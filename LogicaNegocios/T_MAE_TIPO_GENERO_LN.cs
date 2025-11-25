using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_GENERO_LN
    {
        public List<T_MAE_TIPO_GENERO> prd_pagina_tipo_genero(string Filtro, int NumPag, int CantRegxPag)
        {
            return new T_MAE_TIPO_GENERO_DA().prd_pagina_tipo_genero(Filtro, NumPag, CantRegxPag);
        }
        public T_MAE_TIPO_GENERO prd_detalle_tipo_genero(T_MAE_TIPO_GENERO o_TMAE_TIPOGENERO)
        {
            return new T_MAE_TIPO_GENERO_DA().prd_detalle_tipo_genero(o_TMAE_TIPOGENERO);
        }
        public Dictionary<string, object> prd_inserta_tipo_genero(T_MAE_TIPO_GENERO o_TMAE_TIPOGENERO)
        {
            return new T_MAE_TIPO_GENERO_DA().prd_inserta_tipo_genero(o_TMAE_TIPOGENERO);
        }
        public Dictionary<string, object> prd_actualiza_tipo_genero(T_MAE_TIPO_GENERO o_TMAE_TIPOGENERO)
        {
            return new T_MAE_TIPO_GENERO_DA().prd_actualiza_tipo_genero(o_TMAE_TIPOGENERO);
        }
    }
}
