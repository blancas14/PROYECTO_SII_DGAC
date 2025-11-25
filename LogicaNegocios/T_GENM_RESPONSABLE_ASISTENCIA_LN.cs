using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_RESPONSABLE_ASISTENCIA_LN
    {
        public List<T_GENM_RESPONSABLE_ASISTENCIA> prd_pagina_responsable_asistencia(T_GENM_RESPONSABLE_ASISTENCIA s_Genm_Responsable_Asistencia)
        {
            return new T_GENM_RESPONSABLE_ASISTENCIA_DA().prd_pagina_responsable_asistencia(s_Genm_Responsable_Asistencia);
        }
        public T_GENM_RESPONSABLE_ASISTENCIA prd_obtener_responsable_asistencia(int ID_RESPONSABLE_ASISTENCIA)
        {
            return new T_GENM_RESPONSABLE_ASISTENCIA_DA().prd_obtener_responsable_asistencia(ID_RESPONSABLE_ASISTENCIA);
        }

        public Dictionary<string, object> prd_inserta_responsable_asistencia(T_GENM_RESPONSABLE_ASISTENCIA o_Genm_Responsable_Asistencia)
        {
            return new T_GENM_RESPONSABLE_ASISTENCIA_DA().prd_inserta_responsable_asistencia(o_Genm_Responsable_Asistencia);
        }

        public Dictionary<string, object> prd_modifica_responsable_asistencia(T_GENM_RESPONSABLE_ASISTENCIA o_Genm_Responsable_Asistencia)
        {
            return new T_GENM_RESPONSABLE_ASISTENCIA_DA().prd_modifica_responsable_asistencia(o_Genm_Responsable_Asistencia);
        }

        public List<T_GENM_TRABAJADOR> prd_select_trabajador(int ID_COORDINACION_TECNICA)
        {
            return new T_GENM_RESPONSABLE_ASISTENCIA_DA().prd_select_trabajador(ID_COORDINACION_TECNICA);
        }

        public List<T_GENM_RESPONSABLE_ASISTENCIA> prd_select_responsable_asistencia(int ID_COORDINACION_TECNICA)
        {
            return new T_GENM_RESPONSABLE_ASISTENCIA_DA().prd_select_responsable_asistencia(ID_COORDINACION_TECNICA);
        }
    }
}
