using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_PROGRAMACION_IDE_LN
    {
        public Dictionary<string, object> prd_inserta_programa_ide(T_GENM_PROGRAMACION_IDE o_Programacion)
        {
            return new T_GENM_PROGRAMACION_IDE_DA().prd_inserta_programa_ide(o_Programacion);
        }
        public Dictionary<string, object> prd_actualiza_programa_ide(T_GENM_PROGRAMACION_IDE o_Programacion)
        {
            return new T_GENM_PROGRAMACION_IDE_DA().prd_actualiza_programa_ide(o_Programacion);
        }
        public T_GENM_PROGRAMACION_IDE prd_detalle_programa_ide(string Index)
        {
            return new T_GENM_PROGRAMACION_IDE_DA().prd_detalle_programa_ide(Index);
        }
        public List<T_GENM_PROGRAMACION_IDE> prd_pagina_programa_ide(int Id_Persona_Natural, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_PROGRAMACION_IDE_DA().prd_pagina_programa_ide(Id_Persona_Natural, NumPag, CantRegxPag);
        }
        public Dictionary<string, object> prd_estado_programa_ide(T_GENM_PROGRAMACION_IDE o_Programacion)
        {
            return new T_GENM_PROGRAMACION_IDE_DA().prd_estado_programa_ide(o_Programacion);
        }
        public List<T_GENM_PROGRAMACION_IDE> prd_listar_bandeja_eval(int PAGE, int PAGESIZE, int MES_INICIO, int MES_FIN, int ANIO, int USUARIO_EVAL)
        {
            return new T_GENM_PROGRAMACION_IDE_DA().prd_listar_bandeja_eval(PAGE, PAGESIZE, MES_INICIO, MES_FIN, ANIO, USUARIO_EVAL);
        }
        public T_GENM_PROGRAMACION_IDE prd_get_datos_programacion(T_GENM_PROGRAMACION_IDE o_T_GENM_PROGRAMACION_IDE)
        {
            return new T_GENM_PROGRAMACION_IDE_DA().prd_get_datos_programacion(o_T_GENM_PROGRAMACION_IDE);
        }
        public T_GENM_PROGRAMACION_IDE prd_edit_programa_ide(T_GENM_PROGRAMACION_IDE o_T_GENM_PROGRAMACION_IDE)
        {
            return new T_GENM_PROGRAMACION_IDE_DA().prd_edit_programa_ide(o_T_GENM_PROGRAMACION_IDE);
        }
        public List<T_GENM_PROGRAMACION_IDE> prd_listar_bandeja_gen_eval(int PAGE, int PAGESIZE, int PERSONA_JURIDICA, int MES_INICIO, int MES_FIN, int LISTA_VERIFICACION, int Id_Anio, int Id_Inspector)
        {
            return new T_GENM_PROGRAMACION_IDE_DA().prd_listar_bandeja_gen_eval(PAGE, PAGESIZE, PERSONA_JURIDICA, MES_INICIO, MES_FIN, LISTA_VERIFICACION, Id_Anio, Id_Inspector);
        }
        public T_GENM_PROGRAMACION_IDE prd_filtros_bandeja_evaluacion(int In_CT)
        {
            return new T_GENM_PROGRAMACION_IDE_DA().prd_filtros_bandeja_evaluacion(In_CT);
        }
        public Dictionary<string, object> prd_baja_programa_ide(T_GENM_PROGRAMACION_IDE o_Programacion)
        {
            return new T_GENM_PROGRAMACION_IDE_DA().prd_baja_programa_ide(o_Programacion);
        }
        public List<T_GENM_PROGRAMACION_IDE> prd_listar_evaluaciones_IDE(int Id_Persona_Juridica, int Id_Inspector, int Id_Persona_Natural, int Id_Lista, int Id_Estado_Programacion, int Id_Tipo_Chequeo, string str_fec_ini, string str_fec_fin, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_PROGRAMACION_IDE_DA().prd_listar_evaluaciones_IDE(Id_Persona_Juridica, Id_Inspector, Id_Persona_Natural, Id_Lista, Id_Estado_Programacion, Id_Tipo_Chequeo, str_fec_ini, str_fec_fin, NumPag, CantRegxPag);
        }
        public List<BEPersonal> prd_lista_instructor(string In_Criterio, int Id_Persona_Juridica)
        {
            return new T_GENM_PROGRAMACION_IDE_DA().prd_lista_instructor(In_Criterio, Id_Persona_Juridica);
        }
        public T_GENM_PROGRAMACION_IDE prd_filtros_lista_evaluacion(int In_CT)
        {
            return new T_GENM_PROGRAMACION_IDE_DA().prd_filtros_lista_evaluacion(In_CT);
        }
        public Dictionary<string, object> prd_eliminar_evaluacion_ide(T_GENM_PROGRAMACION_IDE o_Programacion)
        {
            return new T_GENM_PROGRAMACION_IDE_DA().prd_eliminar_evaluacion_ide(o_Programacion);
        }
        public T_GENM_PROGRAMACION_IDE prd_view_programa_ide(string Index)
        {
            return new T_GENM_PROGRAMACION_IDE_DA().prd_view_programa_ide(Index);
        }
    }
}
