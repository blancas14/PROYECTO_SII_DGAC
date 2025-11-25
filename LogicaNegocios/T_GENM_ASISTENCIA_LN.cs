using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_ASISTENCIA_LN
    {
        //public List<T_GENM_ASISTENCIA> prd_lista_curso()
        //{
        //    return new T_GENM_ASISTENCIA_DA().prd_lista_curso();
        //}
        public List<T_GENM_ASISTENCIA> prd_pagina_asistencia(T_GENM_ASISTENCIA s_Genm_Asistencia, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_ASISTENCIA_DA().prd_pagina_asistencia(s_Genm_Asistencia, NumPag, CantRegxPag);
        }
        public T_GENM_TRABAJADOR prd_validando_trabajador(string EMP_NO, string AC_NO)
        {
            return new T_GENM_ASISTENCIA_DA().prd_validando_trabajador(EMP_NO, AC_NO);
        }
        //public T_GENM_ASISTENCIA prd_detalle_curso(T_GENM_ASISTENCIA o_MAE_INSTRUCCION)
        //{
        //    return new T_GENM_ASISTENCIA_DA().prd_detalle_curso(o_MAE_INSTRUCCION);
        //}
        public Dictionary<string, object> prd_inserta_asistencia(T_GENM_ASISTENCIA o_Genm_Asistencia)
        {
            return new T_GENM_ASISTENCIA_DA().prd_inserta_asistencia(o_Genm_Asistencia);
        }
        //public Dictionary<string, object> prd_update_curso(T_GENM_ASISTENCIA o_MAE_ESFERA_INSTRUCCION)
        //{
        //    return new T_GENM_ASISTENCIA_DA().prd_update_curso(o_MAE_ESFERA_INSTRUCCION);
        //}
    }
}
