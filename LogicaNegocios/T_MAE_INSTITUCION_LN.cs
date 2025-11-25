using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_INSTITUCION_LN
    {
        public List<T_MAE_INSTITUCION> prd_lista_institucion()
        {
            return new T_MAE_INSTITUCION_DA().prd_lista_institucion();
        }
        public List<T_MAE_INSTITUCION> prd_pagina_institucion(string In_Descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_INSTITUCION_DA().prd_pagina_institucion(In_Descripcion, NumPag, CantRegxPag);
        }
        public T_MAE_INSTITUCION prd_detalle_institucion(T_MAE_INSTITUCION o_MAE_INSTITUCION)
        {
            return new T_MAE_INSTITUCION_DA().prd_detalle_institucion(o_MAE_INSTITUCION);
        }
        public Dictionary<string, object> prd_inserta_institucion(T_MAE_INSTITUCION o_MAE_INSTITUCION)
        {
            return new T_MAE_INSTITUCION_DA().prd_inserta_institucion(o_MAE_INSTITUCION);
        }
        public Dictionary<string, object> prd_update_institucion(T_MAE_INSTITUCION o_MAE_INSTITUCION)
        {
            return new T_MAE_INSTITUCION_DA().prd_update_institucion(o_MAE_INSTITUCION);
        }
    }
}
