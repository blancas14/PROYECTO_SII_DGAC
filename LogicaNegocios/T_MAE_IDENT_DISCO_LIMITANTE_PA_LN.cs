using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_IDENT_DISCO_LIMITANTE_PA_LN
    {
        public List<T_MAE_IDENT_DISCO_LIMITANTE_PA> prd_select_disco_limitante_pa()
        {
            return new T_MAE_IDENT_DISCO_LIMITANTE_PA_DA().prd_select_disco_limitante_pa();
        }
        public List<T_MAE_IDENT_DISCO_LIMITANTE_PA> prd_pagina_disco_limitante_pa(string In_Filtro, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_IDENT_DISCO_LIMITANTE_PA_DA().prd_pagina_disco_limitante_pa(In_Filtro, NumPag, CantRegxPag);
        }
        public Dictionary<string, object> prd_inserta_tipo_lugar_ds(T_MAE_IDENT_DISCO_LIMITANTE_PA o_TMAE_IDENT_DISCO_LIMITANTE_PA)
        {
            return new T_MAE_IDENT_DISCO_LIMITANTE_PA_DA().prd_inserta_disco_limitante_pa(o_TMAE_IDENT_DISCO_LIMITANTE_PA);
        }
        public Dictionary<string, object> prd_actual_disco_limit_pa(T_MAE_IDENT_DISCO_LIMITANTE_PA o_TMAE_IDENT_DISCO_LIMITANTE_PA)
        {
            return new T_MAE_IDENT_DISCO_LIMITANTE_PA_DA().prd_actual_disco_limit_pa(o_TMAE_IDENT_DISCO_LIMITANTE_PA);
        }
        public T_MAE_IDENT_DISCO_LIMITANTE_PA prd_detalle_dis_limit_pa(T_MAE_IDENT_DISCO_LIMITANTE_PA o_TMAE_IDENT_DISCO_LIMITANTE_PA)
        {
            return new T_MAE_IDENT_DISCO_LIMITANTE_PA_DA().prd_detalle_dis_limit_pa(o_TMAE_IDENT_DISCO_LIMITANTE_PA);
        }
    }
}
