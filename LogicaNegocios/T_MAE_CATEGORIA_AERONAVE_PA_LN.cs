using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_CATEGORIA_AERONAVE_PA_LN
    {
        public List<T_MAE_CATEGORIA_AERONAVE_PA> prd_pagina_categoria_aeronave_pa(string Filtro, int NumPag, int CantRegxPag)
        {
            return new T_MAE_CATEGORIA_AERONAVE_PA_DA().prd_pagina_categoria_aeronave_pa(Filtro, NumPag, CantRegxPag);
        }
        public List<T_MAE_CATEGORIA_AERONAVE_PA> prd_select_categ_aer_pa()
        {
            return new T_MAE_CATEGORIA_AERONAVE_PA_DA().prd_select_categ_aer_pa();
        }
        public T_MAE_CATEGORIA_AERONAVE_PA prd_detalle_categoria_aeronave_pa(T_MAE_CATEGORIA_AERONAVE_PA o_TMAE_CATEGORIAAERONAVEPA)
        {
            return new T_MAE_CATEGORIA_AERONAVE_PA_DA().prd_detalle_categoria_aeronave_pa(o_TMAE_CATEGORIAAERONAVEPA);
        }
        public Dictionary<string, object> prd_inserta_categoria_aeronave_pa(T_MAE_CATEGORIA_AERONAVE_PA o_TMAE_CATEGORIAAERONAVEPA)
        {
            return new T_MAE_CATEGORIA_AERONAVE_PA_DA().prd_inserta_categoria_aeronave_pa(o_TMAE_CATEGORIAAERONAVEPA);
        }
        public Dictionary<string, object> prd_actualiza_categoria_aeronave_pa(T_MAE_CATEGORIA_AERONAVE_PA o_TMAE_CATEGORIAAERONAVEPA)
        {
            return new T_MAE_CATEGORIA_AERONAVE_PA_DA().prd_actualiza_categoria_aeronave_pa(o_TMAE_CATEGORIAAERONAVEPA);
        }
    }
}
