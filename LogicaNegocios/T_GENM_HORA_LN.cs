using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_HORA_LN
    {

        public T_GENM_HORA prd_tipo_aeronave_persona_juridica(string XPERSONA_JURIDICA)
        {
            return new T_GENM_HORA_DA().prd_tipo_aeronave_persona_juridica(XPERSONA_JURIDICA);
        }

        public List<T_MAE_TRIPULACION> prd_tipo_tripulacion(int ID_TIPO_AERONAVE_MODELO)
        {
            return new T_GENM_HORA_DA().prd_tipo_tripulacion(ID_TIPO_AERONAVE_MODELO);
        }

        public List<T_MAE_TIPO_AERONAVE_MODELO> prd_tipo_aeronave(int ID_PERSONA_JURIDICA)
        {
            return new T_GENM_HORA_DA().prd_tipo_aeronave(ID_PERSONA_JURIDICA);
        }

        public List<T_GENM_HORA> prd_pagina_hora(string XPERSONA_JURIDICA, int ID_TIPO_AERONAVE_MODELO, int ID_TRIPULACION, int ID_ANO, int ID_MES)
        {
            return new T_GENM_HORA_DA().prd_pagina_hora(XPERSONA_JURIDICA, ID_TIPO_AERONAVE_MODELO, ID_TRIPULACION, ID_ANO, ID_MES);
        }

        public List<T_GENM_PERSONAL_AERONAUTICO> prd_personal_aeronautico(string XPERSONA_JURIDICA, int ID_TRIPULACION)
        {
            return new T_GENM_HORA_DA().prd_personal_aeronautico(XPERSONA_JURIDICA, ID_TRIPULACION);
        }

        public List<T_GENM_HORA> prd_hora(int ID_PERSONA_JURIDICA, int ID_TIPO_AERONAVE_MODELO, int ID_TRIPULACION, int ID_ANO, int ID_MES)
        {
            return new T_GENM_HORA_DA().prd_hora(ID_PERSONA_JURIDICA, ID_TIPO_AERONAVE_MODELO, ID_TRIPULACION, ID_ANO, ID_MES);
        }

        public Dictionary<string, object> prd_insertar_hora(T_GENM_HORA o_GENM_HORA)
        {
            return new T_GENM_HORA_DA().prd_insertar_hora(o_GENM_HORA);
        }

        public Dictionary<string, object> prd_modifica_hora(T_GENM_HORA o_GENM_HORA)
        {
            return new T_GENM_HORA_DA().prd_modifica_hora(o_GENM_HORA);
        }

        public T_GENM_HORA prd_consulta_general_HV(int ID_PERSONAL_AERONAUTICO, int ID_TIPO_LICENCIA)
        {
            return new T_GENM_HORA_DA().prd_consulta_general_HV(ID_PERSONAL_AERONAUTICO, ID_TIPO_LICENCIA);
        }

        public T_GENM_HORA prd_detalle_anos_anteriores(string XID_PERSONAL_AERONAUTICO)
        {
            return new T_GENM_HORA_DA().prd_detalle_anos_anteriores(XID_PERSONAL_AERONAUTICO);
        }

        public T_GENM_HORA prd_hora_anos_anteriores(int ID_TRIPULACION, int ID_ANO, int ID_MES, int ID_PERSONAL_AERONAUTICO)
        {
            return new T_GENM_HORA_DA().prd_hora_anos_anteriores(ID_TRIPULACION, ID_ANO, ID_MES, ID_PERSONAL_AERONAUTICO);
        }

        public Dictionary<string, object> prd_insertar_horas_anos_anteriores(T_GENM_HORA o_GENM_HORA)
        {
            return new T_GENM_HORA_DA().prd_insertar_horas_anos_anteriores(o_GENM_HORA);
        }

        public Dictionary<string, object> prd_modifica_horas_anos_anteriores(T_GENM_HORA o_GENM_HORA)
        {
            return new T_GENM_HORA_DA().prd_modifica_horas_anos_anteriores(o_GENM_HORA);
        }

        public T_GENM_HORA prd_personal_tripu_periodo(int ID_TIPO_AERONAVE_MODELO, int ID_PERSONA_JURIDICA, int ID_TRIPULACION, DateTime FEC_REG)
        {
            return new T_GENM_HORA_DA().prd_personal_tripu_periodo(ID_TIPO_AERONAVE_MODELO, ID_PERSONA_JURIDICA, ID_TRIPULACION, FEC_REG);
        }

        public Dictionary<string, object> valida_registro_horas(T_GENM_HORA o_HORA)
        {
            return new T_GENM_HORA_DA().valida_registro_horas(o_HORA);
        }

        public T_GENM_HORA prd_obtener_hora(int ID_HORA)
        {
            return new T_GENM_HORA_DA().prd_obtener_hora(ID_HORA);
        }

        public T_GENM_HORA prd_obtener_hora_anos_anteriores(int ID_HORA)
        {
            return new T_GENM_HORA_DA().prd_obtener_hora_anos_anteriores(ID_HORA);
        }

        public T_GENM_HORA prd_horas_vuelo_ano(int ID_PERSONAL_AERONAUTICO, int ID_TIPO_LICENCIA, int ID_ANO)
        {
            return new T_GENM_HORA_DA().prd_horas_vuelo_ano(ID_PERSONAL_AERONAUTICO, ID_TIPO_LICENCIA, ID_ANO);
        }

        public T_GENM_HORA prd_detalle_horas(int ID_PERSONAL_AERONAUTICO)
        {
            return new T_GENM_HORA_DA().prd_detalle_horas(ID_PERSONAL_AERONAUTICO);
        }

        public T_GENM_HORA prd_hora_interno(int ID_PERSONA_JURIDICA, int ID_TIPO_AERONAVE_MODELO, int ID_TRIPULACION, int ID_ANO, int ID_MES, int ID_PERSONAL_AERONAUTICO)
        {
            return new T_GENM_HORA_DA().prd_hora_interno(ID_PERSONA_JURIDICA, ID_TIPO_AERONAVE_MODELO, ID_TRIPULACION, ID_ANO, ID_MES, ID_PERSONAL_AERONAUTICO);
        }

        public Dictionary<string, object> prd_procesar_acumulado(T_GENM_HORA o_GENM_HORA)
        {
            return new T_GENM_HORA_DA().prd_procesar_acumulado(o_GENM_HORA);
        }

        public T_GENM_HORA prd_horas_vuelo_historico(int v_ID_PERSONAL_AERONAUTICO, int v_ID_TIPO_LICENCIA)
        {
            return new T_GENM_HORA_DA().prd_horas_vuelo_historico(v_ID_PERSONAL_AERONAUTICO, v_ID_TIPO_LICENCIA);
        }

        public Dictionary<string, object> prd_eliminar_horas_vuelo(T_GENM_HORA objHora)
        {
            return new T_GENM_HORA_DA().prd_eliminar_horas_vuelo(objHora);
        }

        public IEnumerable<T_GENM_HORA> prd_reporte_inconsistencias_horas_vuelo()
        {
            return new T_GENM_HORA_DA().prd_reporte_inconsistencias_horas_vuelo();
        }
    }
}
