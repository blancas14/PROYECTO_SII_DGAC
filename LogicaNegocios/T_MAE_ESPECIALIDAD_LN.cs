using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_ESPECIALIDAD_LN
    {
        public List<T_MAE_ESPECIALIDAD> prd_lista_especialidad()
        {
            return new T_MAE_ESPECIALIDAD_DA().prd_lista_especialidad();
        }
        public List<T_MAE_ESPECIALIDAD> prd_pagina_especialidad(string In_Descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_ESPECIALIDAD_DA().prd_pagina_especialidad(In_Descripcion, NumPag, CantRegxPag);
        }
        public T_MAE_ESPECIALIDAD prd_detalle_especialidad(T_MAE_ESPECIALIDAD o_MAE_INSTRUCCION)
        {
            return new T_MAE_ESPECIALIDAD_DA().prd_detalle_especialidad(o_MAE_INSTRUCCION);
        }
        public Dictionary<string, object> prd_inserta_especialidad(T_MAE_ESPECIALIDAD o_MAE_ESFERA_INSTRUCCION)
        {
            return new T_MAE_ESPECIALIDAD_DA().prd_inserta_especialidad(o_MAE_ESFERA_INSTRUCCION);
        }
        public Dictionary<string, object> prd_update_especialidad(T_MAE_ESPECIALIDAD o_MAE_ESFERA_INSTRUCCION)
        {
            return new T_MAE_ESPECIALIDAD_DA().prd_update_especialidad(o_MAE_ESFERA_INSTRUCCION);
        }
        public List<T_MAE_ESPECIALIDAD> PRD_MSELECT_FUNC_DIR_COORD(int XID_DIRECCION_MTC, int XID_COORDINACION_TECNICA)
        {
            return new T_MAE_ESPECIALIDAD_DA().PRD_MSELECT_FUNC_DIR_COORD(XID_DIRECCION_MTC, XID_COORDINACION_TECNICA);
        }
    }
}
