using AccesoDatos;
using Entidades;
using Entidades.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace LogicaNegocios
{
    public class T_GENM_CONTACTO_AUTORIZACION_LN
    {
        public List<T_GENM_CONTACTO_AUTORIZACION> prd_pagina_Contacto(T_GENM_AUTORIZACION O_Genm_autorizacion, string filtro_Nombre, string filtro_Apellidos, int hdPag_otragrilla, int hdRegxPag_otragrilla)
        {
            return new T_GENM_CONTACTO_AUTORIZACION_DA().prd_pagina_Contacto(O_Genm_autorizacion, filtro_Nombre, filtro_Apellidos, hdPag_otragrilla, hdRegxPag_otragrilla);
        }
        public Dictionary<string, object> prd_inserta_contacto_autorizacion(T_GENM_CONTACTO_AUTORIZACION oContacto)
        {
            return new T_GENM_CONTACTO_AUTORIZACION_DA().prd_inserta_contacto_autorizacion(oContacto);
        }
        public T_GENM_CONTACTO_AUTORIZACION prd_detalle_contacto(T_GENM_CONTACTO_AUTORIZACION oContacto)
        {
            return new T_GENM_CONTACTO_AUTORIZACION_DA().prd_detalle_contacto(oContacto);
        }
        public Dictionary<string, object> prd_actualiza_contacto(T_GENM_CONTACTO_AUTORIZACION oContacto)
        {
            return new T_GENM_CONTACTO_AUTORIZACION_DA().prd_actualiza_contacto(oContacto);
        }
        public Dictionary<string, object> prd_elimina_contacto(T_GENM_CONTACTO_AUTORIZACION oContacto)
        {
            return new T_GENM_CONTACTO_AUTORIZACION_DA().prd_elimna_contacto(oContacto);
        }
        public T_GENM_PERSONA_NATURAL prd_detalle_persona_natural(string documento)
        {
            T_GENM_PERSONA_NATURAL oPersonaNatural = new T_GENM_CONTACTO_DA().prd_detalle_persona_natural(documento);
            return oPersonaNatural;
        }
    }
}
