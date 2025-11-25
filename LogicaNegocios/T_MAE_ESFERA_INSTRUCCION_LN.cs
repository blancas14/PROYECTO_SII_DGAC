using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_ESFERA_INSTRUCCION_LN
    {
        public List<T_MAE_ESFERA_INSTRUCCION> prd_lista_esfera()
        {
            return new T_MAE_ESFERA_INSTRUCCION_DA().prd_lista_esfera();
        }
        public List<T_MAE_ESFERA_INSTRUCCION> prd_pagina_esfera(string In_Descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_ESFERA_INSTRUCCION_DA().prd_pagina_esfera(In_Descripcion, NumPag, CantRegxPag);
        }
        public T_MAE_ESFERA_INSTRUCCION prd_detalle_instruccion(T_MAE_ESFERA_INSTRUCCION o_MAE_INSTRUCCION)
        {
            return new T_MAE_ESFERA_INSTRUCCION_DA().prd_detalle_instruccion(o_MAE_INSTRUCCION);
        }
        public Dictionary<string, object> prd_inserta_instruccion(T_MAE_ESFERA_INSTRUCCION o_MAE_ESFERA_INSTRUCCION)
        {
            return new T_MAE_ESFERA_INSTRUCCION_DA().prd_inserta_instruccion(o_MAE_ESFERA_INSTRUCCION);
        }
        public Dictionary<string, object> prd_update_instruccion(T_MAE_ESFERA_INSTRUCCION o_MAE_ESFERA_INSTRUCCION)
        {
            return new T_MAE_ESFERA_INSTRUCCION_DA().prd_update_instruccion(o_MAE_ESFERA_INSTRUCCION);
        }
    }
}
