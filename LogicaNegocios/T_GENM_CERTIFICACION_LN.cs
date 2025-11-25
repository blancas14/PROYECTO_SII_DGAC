using AccesoDatos;
using Entidades;
using Entidades.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace LogicaNegocios
{
    public class T_GENM_CERTIFICACION_LN
    {
        public List<T_GENM_CERTIFICACION> prd_pagina_certificacion(string Id_Persona_juridica, string tipo_usuario)
        {
            return new T_GENM_CERTIFICACION_DA().prd_pagina_certificacion(Id_Persona_juridica, tipo_usuario);
        }    
        public Dictionary<string, object> prd_inserta_certificacion(T_GENM_CERTIFICACION oCertificacion)
        {
            return new T_GENM_CERTIFICACION_DA().prd_inserta_certificacion(oCertificacion);
        }
        public Dictionary<string, object> prd_actualiza_certificacion(T_GENM_CERTIFICACION oCertificacion)
        {
            return new T_GENM_CERTIFICACION_DA().prd_actualiza_certificacion(oCertificacion);
        }
        public T_GENM_CERTIFICACION prd_detalle_certificacion(T_GENM_CERTIFICACION oCertificacion)
        {
            return new T_GENM_CERTIFICACION_DA().prd_detalle_certificacion(oCertificacion);
        }
        public string prd_select_gend_rap_certificacion(string id_Certificacion)
        {
            return new T_GENM_CERTIFICACION_DA().prd_select_gend_rap_certificacion(id_Certificacion);
        }
        public string prd_select_gend_Habilitacion_certificacion(string id_Certificacion)
        {
            return new T_GENM_CERTIFICACION_DA().prd_select_gend_Habilitacion_certificacion(id_Certificacion);
        }
        public Dictionary<string, object> prd_elimina_certificacion(T_GENM_CERTIFICACION oCertificacion)
        {
            return new T_GENM_CERTIFICACION_DA().prd_eliminar_certificacion(oCertificacion);
        }

        public List<T_GENM_CERTIFICACION> prd_pagina_certificacion_Det(string Id_Persona_juridica, string tipo_usuario)
        {
            return new T_GENM_CERTIFICACION_DA().prd_pagina_certificacion_Det(Id_Persona_juridica, tipo_usuario);
        }

        public Dictionary<string, object> prd_actualiza_Emision(T_GENM_CERTIFICACION oCertificacion, XElement xEleRap, XElement xEleHAbilitación)
        {
            return new T_GENM_CERTIFICACION_DA().prd_actualiza_Emision(oCertificacion, xEleRap, xEleHAbilitación);
        }
        public List<T_GENM_CERTIFICACION> prd_get_pj_certificacion(int Id_Persona_juridica)
        {
            return new T_GENM_CERTIFICACION_DA().prd_get_pj_certificacion(Id_Persona_juridica);
        }

        public T_MAE_TUPA PRD_GET_TUPA_FASE_F5(T_GENM_CERTIFICACION oCertificacion)
        {
            return new T_GENM_CERTIFICACION_DA().PRD_GET_TUPA_FASE_F5(oCertificacion);
        }
    }
}
