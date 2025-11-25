using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_DECLA_CONFORMIDAD_PA_LN
    {
        public List<T_GENM_DECLA_CONFORMIDAD_PA> prd_pagina_decla_conformidad_pa(string Filtro_Descripcion, int NumPag, int CantRegxPag)
        {
            return new T_GENM_DECLA_CONFORMIDAD_PA_DA().prd_pagina_decla_conformidad_pa(Filtro_Descripcion, NumPag, CantRegxPag);
        }
        public List<T_GEND_ITEM_CONFORMIDAD_PA> prd_select_decla_conformidad()
        {
            return new T_GENM_DECLA_CONFORMIDAD_PA_DA().prd_select_decla_conformidad();
        }
        public T_GENM_DECLA_CONFORMIDAD_PA prd_detalle_decla_conformidad_pa(T_GENM_DECLA_CONFORMIDAD_PA o_TGENM_DECLACONFORMIDADPA)
        {
            return new T_GENM_DECLA_CONFORMIDAD_PA_DA().prd_detalle_decla_conformidad_pa(o_TGENM_DECLACONFORMIDADPA);
        }
        public Dictionary<string, object> prd_inserta_decla_conformidad_pa(T_GENM_DECLA_CONFORMIDAD_PA o_TGENM_DECLACONFORMIDADPA)
        {
            return new T_GENM_DECLA_CONFORMIDAD_PA_DA().prd_inserta_decla_conformidad_pa(o_TGENM_DECLACONFORMIDADPA);
        }
        public Dictionary<string, object> prd_actualiza_decla_conformidad_pa(T_GENM_DECLA_CONFORMIDAD_PA o_TGENM_DECLACONFORMIDADPA)
        {
            return new T_GENM_DECLA_CONFORMIDAD_PA_DA().prd_actualiza_decla_conformidad_pa(o_TGENM_DECLACONFORMIDADPA);
        }
    }
}
