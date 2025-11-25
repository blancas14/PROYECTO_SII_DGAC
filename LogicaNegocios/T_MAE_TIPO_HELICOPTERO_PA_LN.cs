using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_HELICOPTERO_PA_LN
    {
        public List<T_MAE_TIPO_HELICOPTERO_PA> prd_pagina_tip_helico_pa(string Filtro, int NumPag, int CantRegxPag)
        {
            return new T_MAE_TIPO_HELICOPTERO_PA_DA().prd_pagina_tip_helico_pa(Filtro, NumPag, CantRegxPag);
        }
        public List<T_MAE_TIPO_HELICOPTERO_PA> prd_select_tip_helico_pa()
        {
            return new T_MAE_TIPO_HELICOPTERO_PA_DA().prd_select_tip_helico_pa();
        }
        public T_MAE_TIPO_HELICOPTERO_PA prd_detalle_tip_helico_pa(T_MAE_TIPO_HELICOPTERO_PA o_TMAE_TIPOHELICOPTEROPA)
        {
            return new T_MAE_TIPO_HELICOPTERO_PA_DA().prd_detalle_tip_helico_pa(o_TMAE_TIPOHELICOPTEROPA);
        }
        public Dictionary<string, object> prd_inserta_tip_helico_pa(T_MAE_TIPO_HELICOPTERO_PA o_TMAE_TIPOHELICOPTEROPA)
        {
            return new T_MAE_TIPO_HELICOPTERO_PA_DA().prd_inserta_tip_helico_pa(o_TMAE_TIPOHELICOPTEROPA);
        }
        public Dictionary<string, object> prd_actualiza_tip_helico_pa(T_MAE_TIPO_HELICOPTERO_PA o_TMAE_TIPOHELICOPTEROPA)
        {
            return new T_MAE_TIPO_HELICOPTERO_PA_DA().prd_actualiza_tip_helico_pa(o_TMAE_TIPOHELICOPTEROPA);
        }
    }
}
