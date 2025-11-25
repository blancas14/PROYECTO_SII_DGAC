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
    public class T_GENM_CONTACTO_CERTIFICACION_LN
    {
        public List<T_GENM_CONTACTO_CERTIFICACION> prd_pagina_Contacto(T_GENM_CERTIFICACION O_Genm_certificacion, string filtro_Nombre, string filtro_Apellidos, int hdPag_otragrilla, int hdRegxPag_otragrilla)
        {
            return new T_GENM_CONTACTO_CERTIFICACION_DA().prd_pagina_Contacto(O_Genm_certificacion, filtro_Nombre, filtro_Apellidos, hdPag_otragrilla, hdRegxPag_otragrilla);
        }
        public Dictionary<string, object> prd_inserta_contacto_certificacion(T_GENM_CONTACTO_CERTIFICACION oContacto)
        {
            return new T_GENM_CONTACTO_CERTIFICACION_DA().prd_inserta_contacto_certificacion(oContacto);
        }
        public T_GENM_CONTACTO_CERTIFICACION prd_detalle_contacto(T_GENM_CONTACTO_CERTIFICACION oContacto)
        {
            return new T_GENM_CONTACTO_CERTIFICACION_DA().prd_detalle_contacto(oContacto);
        }
        public Dictionary<string, object> prd_actualiza_contacto(T_GENM_CONTACTO_CERTIFICACION oContacto)
        {
            return new T_GENM_CONTACTO_CERTIFICACION_DA().prd_actualiza_contacto(oContacto);
        }
        public Dictionary<string, object> prd_elimina_contacto(T_GENM_CONTACTO_CERTIFICACION oContacto)
        {
            return new T_GENM_CONTACTO_CERTIFICACION_DA().prd_elimna_contacto(oContacto);
        }
        public T_GENM_PERSONA_NATURAL prd_detalle_persona_natural(string documento)
        {
            T_GENM_PERSONA_NATURAL oPersonaNatural = new T_GENM_CONTACTO_DA().prd_detalle_persona_natural(documento);
            return oPersonaNatural;
        }

        public Dictionary<string,object> prd_inserta_contacto_ProcesoCertificacion (T_GENM_CONTACTO_CERTIFICACION o_Contacto)
        {
            return new T_GENM_CONTACTO_CERTIFICACION_DA().prd_inserta_contacto_ProcesoCertificacion(o_Contacto);
        }

        public List<T_GENM_CONTACTO_CERTIFICACION> prd_pagina_Contacto_ProcesoCertificacion(string objProcesoCertificacion, int page = 0, int pageSize = 10)
        {
            return new T_GENM_CONTACTO_CERTIFICACION_DA().prd_pagina_Contacto_ProcesoCertificacion(objProcesoCertificacion, page, pageSize);
        }


        //ACTUALIZA EL LISTADO DE CONTACTOS
        public Dictionary<string, object> prd_Update_contacto_ProcesoCertificacion(XElement xEleContacto, int ID_USUARIO_REG = 0, int ID_PERSONA_JURIDICA = 0, int ID_CERTIFICACION = 0)
        {
            return new T_GENM_CONTACTO_CERTIFICACION_DA().prd_Update_contacto_ProcesoCertificacion(xEleContacto, ID_USUARIO_REG, ID_PERSONA_JURIDICA, ID_CERTIFICACION);
        }

    }
}