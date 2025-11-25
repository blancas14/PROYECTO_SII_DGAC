using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_HAB_URBANA_LN
    {
        public List<T_MAE_TIPO_HAB_URBANA> prd_pagina_tipo_hab_urbana(string Filtro, int NumPag, int CantRegxPag)
        {
            return new T_MAE_TIPO_HAB_URBANA_DA().prd_pagina_tipo_hab_urbana(Filtro, NumPag, CantRegxPag);
        }
        public T_MAE_TIPO_HAB_URBANA prd_detalle_tipo_hab_urbana(T_MAE_TIPO_HAB_URBANA o_TMAE_TIPOHABURBANA)
        {
            return new T_MAE_TIPO_HAB_URBANA_DA().prd_detalle_tipo_hab_urbana(o_TMAE_TIPOHABURBANA);
        }
        public Dictionary<string, object> prd_inserta_tipo_hab_urbana(T_MAE_TIPO_HAB_URBANA o_TMAE_TIPOHABURBANA)
        {
            return new T_MAE_TIPO_HAB_URBANA_DA().prd_inserta_tipo_hab_urbana(o_TMAE_TIPOHABURBANA);
        }
        public Dictionary<string, object> prd_actualiza_tipo_hab_urbana(T_MAE_TIPO_HAB_URBANA o_TMAE_TIPOHABURBANA)
        {
            return new T_MAE_TIPO_HAB_URBANA_DA().prd_actualiza_tipo_hab_urbana(o_TMAE_TIPOHABURBANA);
        }
    }
}
