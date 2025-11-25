using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_PRUEBA_SEGURIDAD_LN
    {
        public List<T_MAE_TIPO_PRUEBA_SEGURIDAD> prd_get_tipo_prueba_seguridad()
        {
            return new T_MAE_TIPO_PRUEBA_SEGURIDAD_DA().prd_get_tipo_prueba_seguridad();
        }
        public List<T_MAE_TIPO_PRUEBA_SEGURIDAD> prd_pagina_tipo_prueba_ps(string DESCRIPCION, int page = 1, int pageSize = 10)
        {
            return new T_MAE_TIPO_PRUEBA_SEGURIDAD_DA().prd_pagina_tipo_prueba_ps(DESCRIPCION, page, pageSize);
        }
        public Dictionary<string, object> prd_inserta_tipo_prueba_ps(T_MAE_TIPO_PRUEBA_SEGURIDAD objTipoPrueba)
        {
            return new T_MAE_TIPO_PRUEBA_SEGURIDAD_DA().prd_inserta_tipo_prueba_ps(objTipoPrueba);
        }
        public Dictionary<string, object> prd_update_tipo_prueba_ps(T_MAE_TIPO_PRUEBA_SEGURIDAD objTipoPrueba)
        {
            return new T_MAE_TIPO_PRUEBA_SEGURIDAD_DA().prd_update_tipo_prueba_ps(objTipoPrueba);
        }
        public T_MAE_TIPO_PRUEBA_SEGURIDAD prd_detalle_tipo_prueba(T_MAE_TIPO_PRUEBA_SEGURIDAD objTipoPrueba)
        {
            return new T_MAE_TIPO_PRUEBA_SEGURIDAD_DA().prd_detalle_tipo_prueba(objTipoPrueba);
        }
    }
}
