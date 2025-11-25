using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_PERMISO_ASISTENCIA_LN
    {
        public List<T_MAE_TIPO_PERMISO_ASISTENCIA> prd_select_tipo_permiso()
        {
            return new T_MAE_TIPO_PERMISO_ASISTENCIA_DA().prd_select_tipo_permiso();
        }
        public List<T_MAE_TIPO_PERMISO_ASISTENCIA> prd_pagina_tipo_permiso(T_MAE_TIPO_PERMISO_ASISTENCIA sCargoPI)
        {
            return new T_MAE_TIPO_PERMISO_ASISTENCIA_DA().prd_pagina_tipo_permiso(sCargoPI);
        }
        public T_MAE_TIPO_PERMISO_ASISTENCIA prd_obtener_tipo_permiso(int ID_CARGO)
        {
            return new T_MAE_TIPO_PERMISO_ASISTENCIA_DA().prd_obtener_tipo_permiso(ID_CARGO);
        }
        public Dictionary<string, object> prd_inserta_tipo_permiso(T_MAE_TIPO_PERMISO_ASISTENCIA oMaeCargo)
        {
            return new T_MAE_TIPO_PERMISO_ASISTENCIA_DA().prd_inserta_tipo_permiso(oMaeCargo);
        }
        public Dictionary<string, object> prd_modificar_tipo_permiso(T_MAE_TIPO_PERMISO_ASISTENCIA oMaeCargo)
        {
            return new T_MAE_TIPO_PERMISO_ASISTENCIA_DA().prd_modificar_tipo_permiso(oMaeCargo);
        }
    }
}
