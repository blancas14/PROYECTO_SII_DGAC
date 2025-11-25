using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_UNIDAD_MEDIDA_LN
    {
        public List<T_MAE_UNIDAD_MEDIDA> prd_select_unidad_medida()
        {
            return new T_MAE_UNIDAD_MEDIDA_DA().prd_select_unidad_medida();
        }
        public List<T_MAE_UNIDAD_MEDIDA> prd_pagina_unidad_medida(string Filtro_Descripcion, string Filtro_Tipo_Unidad_Medida, int NumPag, int CantRegxPag)
        {
            return new T_MAE_UNIDAD_MEDIDA_DA().prd_pagina_unidad_medida(Filtro_Descripcion, Filtro_Tipo_Unidad_Medida, NumPag, CantRegxPag);
        }
        public T_MAE_UNIDAD_MEDIDA prd_detalle_unidad_medida(T_MAE_UNIDAD_MEDIDA o_TMAE_UNIDADMEDIDA)
        {
            return new T_MAE_UNIDAD_MEDIDA_DA().prd_detalle_unidad_medida(o_TMAE_UNIDADMEDIDA);
        }
        public Dictionary<string, object> prd_inserta_unidad_medida(T_MAE_UNIDAD_MEDIDA o_TMAE_UNIDADMEDIDA)
        {
            return new T_MAE_UNIDAD_MEDIDA_DA().prd_inserta_unidad_medida(o_TMAE_UNIDADMEDIDA);
        }
        public Dictionary<string, object> prd_actualiza_unidad_medida(T_MAE_UNIDAD_MEDIDA o_TMAE_UNIDADMEDIDA)
        {
            return new T_MAE_UNIDAD_MEDIDA_DA().prd_actualiza_unidad_medida(o_TMAE_UNIDADMEDIDA);
        }
    }
}
