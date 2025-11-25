using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_SITUACION_BANDEJA_LN
    {
        public List<T_MAE_SITUACION_BANDEJA> prd_pagina_situacion_bandeja(string Filtro, int NumPag, int CantRegxPag)
        {
            return new T_MAE_SITUACION_BANDEJA_DA().prd_pagina_situacion_bandeja(Filtro, NumPag, CantRegxPag);
        }
        public T_MAE_SITUACION_BANDEJA prd_detalle_situacion_bandeja(T_MAE_SITUACION_BANDEJA o_TMAE_SITUACIONBANDEJA)
        {
            return new T_MAE_SITUACION_BANDEJA_DA().prd_detalle_situacion_bandeja(o_TMAE_SITUACIONBANDEJA);
        }
        public Dictionary<string, object> prd_inserta_situacion_bandeja(T_MAE_SITUACION_BANDEJA o_TMAE_SITUACIONBANDEJA)
        {
            return new T_MAE_SITUACION_BANDEJA_DA().prd_inserta_situacion_bandeja(o_TMAE_SITUACIONBANDEJA);
        }
        public Dictionary<string, object> prd_actualiza_situacion_bandeja(T_MAE_SITUACION_BANDEJA o_TMAE_SITUACIONBANDEJA)
        {
            return new T_MAE_SITUACION_BANDEJA_DA().prd_actualiza_situacion_bandeja(o_TMAE_SITUACIONBANDEJA);
        }
    }
}
