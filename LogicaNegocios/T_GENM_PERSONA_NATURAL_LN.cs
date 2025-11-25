using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace LogicaNegocios
{
    public class T_GENM_PERSONA_NATURAL_LN
    {

        public List<T_GENM_PERSONA_NATURAL> prd_sel_pag_persona_natural(string objNombres, string objAmaterno, string objApaterno, string objDocumento, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_PERSONA_NATURAL_DA().prd_sel_pag_persona_natural(objNombres, objAmaterno, objApaterno, objDocumento, NumPag, CantRegxPag);
        }
        public List<T_GENM_PERSONA_NATURAL> prd_pagina_PersonaNatural(string filtro, string filtroMat, string filtroPat, string filtroDoc, int NumPag, int CantRegxPag)
        {
            return new T_GENM_PERSONA_NATURAL_DA().prd_pagina_PersonaNatural(filtro,filtroMat,filtroPat, filtroDoc, NumPag, CantRegxPag);
        }
        public Dictionary<string, object> prd_inserta_persona_natural(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural)
        {
            return new T_GENM_PERSONA_NATURAL_DA().prd_inserta_persona_natural(o_Genm_Persona_natural);
        }
        public Dictionary<string, object> prd_actualiza_persona_natural(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural)
        {
            return new T_GENM_PERSONA_NATURAL_DA().prd_actualiza_persona_natural(o_Genm_Persona_natural);
        }
        public T_GENM_PERSONA_NATURAL prd_detalle_persona_natural(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural)
        {
            T_GENM_PERSONA_NATURAL oPersonaNatural = new T_GENM_PERSONA_NATURAL_DA().prd_detalle_persona_natural(o_Genm_Persona_natural);
            oPersonaNatural.ListaDireccion = new T_GENM_DIRECCION_DA().prd_pagina_Direccion(o_Genm_Persona_natural.XPERSONANATURAL);
            return oPersonaNatural;
        }
        public Dictionary<string, object> prd_UpdateDatosPN(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural)
        {
            return new T_GENM_PERSONA_NATURAL_DA().prd_UpdateDatosPN(o_Genm_Persona_natural);
        }

        public Dictionary<string, object> prd_inserta_PN_DGAC(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural)
        {
            return new T_GENM_PERSONA_NATURAL_DA().prd_inserta_PN_DGAC(o_Genm_Persona_natural);
        }
        public T_GENM_PERSONA_NATURAL prd_lista_persona_dni(int Id_TipoDocumento, string NumeroDocumento)
        {
            return new T_GENM_PERSONA_NATURAL_DA().prd_lista_persona_dni(Id_TipoDocumento, NumeroDocumento);
        }
        public T_GENM_PERSONA_NATURAL prd_lista_persona_prevalidacion(int Id_TipoDocumento, string NumeroDocumento, int Id_Pais)
        {
            return new T_GENM_PERSONA_NATURAL_DA().prd_lista_persona_prevalidacion(Id_TipoDocumento, NumeroDocumento, Id_Pais);
        }
        /// <summary>
        /// Inserta Datos de la Persona Natural
        /// </summary>
        /// <param name="o_Genm_Persona_natural"></param>
        /// <returns></returns>
        public Dictionary<string, object> prd_insert_Datos_PN_Reniec(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural)
        {
            return new T_GENM_PERSONA_NATURAL_DA().prd_insert_Datos_PN_Reniec(o_Genm_Persona_natural);
        }
        /// <summary>
        /// lISTA LAS PERSONAS JURIDICAS SEGUN SU TIPO DE DOCUMENTO
        /// </summary>
        /// <param name="o_Genm_Persona_natural"></param>
        /// <returns></returns>
        public T_GENM_PERSONA_NATURAL prd_pagina_persona_natural(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural)
        {
            return new T_GENM_PERSONA_NATURAL_DA().prd_pagina_persona_natural(o_Genm_Persona_natural);
        }

        /// <summary>
        /// REGISTRA DATOS DE LA PERSONA NATURAL - ESCALAFON
        /// </summary>
        /// <param name="o_GENM_PERSONA_NATURAL"></param>
        /// <returns></returns>
        public Dictionary<string, object> prd_insertar_PN_Escalafon(T_GENM_PERSONA_NATURAL o_GENM_PERSONA_NATURAL)
        {
            return new T_GENM_PERSONA_NATURAL_DA().prd_insertar_PN_Escalafon(o_GENM_PERSONA_NATURAL);
        }

        /// <summary>
        /// OBTIENE DATOS DE LA PERSONA NATURAL - ESCALAFON
        /// </summary>
        /// <param name="o_GENM_PERSONA_NATURAL"></param>
        /// <returns></returns>
        public T_GENM_PERSONA_NATURAL PRD_MSELECT_PN_ESCALAFON(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural)
        {
            T_GENM_PERSONA_NATURAL oPersonaNatural = new T_GENM_PERSONA_NATURAL_DA().PRD_MSELECT_PN_ESCALAFON(o_Genm_Persona_natural);
            oPersonaNatural.ListaDireccion = new T_GENM_DIRECCION_DA().prd_pagina_Direccion(o_Genm_Persona_natural.XPERSONANATURAL);
            return oPersonaNatural;
        }

        /// <summary>
        /// REGISTRA DATOS DE LA PERSONA NATURAL - ESCALAFON
        /// </summary>
        /// <param name="o_GENM_PERSONA_NATURAL"></param>
        /// <returns></returns>
        public Dictionary<string, object> prd_insertar_PN_Escalafon_Familiar(T_GENM_PERSONA_NATURAL o_GENM_PERSONA_NATURAL)
        {
            return new T_GENM_PERSONA_NATURAL_DA().prd_insertar_PN_Escalafon_Familiar(o_GENM_PERSONA_NATURAL);
        }
        public Dictionary<string, object> prd_actualiza_email_persona(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural)
        {
            return new T_GENM_PERSONA_NATURAL_DA().prd_actualiza_email_persona(o_Genm_Persona_natural);
        }
        public List<T_GENM_PERSONA_NATURAL> prd_pagina_persona_avs(int Id_Persona_Juridica, string nombre_completo, int page = 1, int pageSize = 10)
        {
            return new T_GENM_PERSONA_NATURAL_DA().prd_pagina_persona_avs(Id_Persona_Juridica, nombre_completo, page, pageSize);
        }
        public Dictionary<string, object> prd_inserta_persona_usuario(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural, int Id_Perfil, int Id_Tipo_suceso)
        {
            return new T_GENM_PERSONA_NATURAL_DA().prd_inserta_persona_usuario(o_Genm_Persona_natural, Id_Perfil, Id_Tipo_suceso);
        }
        public T_GENM_PERSONA_NATURAL prd_get_user_nav_ssp(string Id_Usuario, int Id_PJ)
        {
            return new T_GENM_PERSONA_NATURAL_DA().prd_get_user_nav_ssp(Id_Usuario, Id_PJ);
        }
        public Dictionary<string, object> prd_update_persona_usuario(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural, int Id_Tipo_suceso)
        {
            return new T_GENM_PERSONA_NATURAL_DA().prd_update_persona_usuario(o_Genm_Persona_natural, Id_Tipo_suceso);
        }
        public T_GENM_PERSONA_NATURAL prd_get_user_ssp(string Id_Usuario, int Id_PJ)
        {
            return new T_GENM_PERSONA_NATURAL_DA().prd_get_user_ssp(Id_Usuario, Id_PJ);
        }
        public Dictionary<string, object> prd_inserta_usuario_ssp(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural, int Id_Perfil, int Id_Tipo_suceso)
        {
            return new T_GENM_PERSONA_NATURAL_DA().prd_inserta_usuario_ssp(o_Genm_Persona_natural, Id_Perfil, Id_Tipo_suceso);
        }
        public Dictionary<string, object> prd_update_usuario_ssp(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural, int Id_Tipo_suceso)
        {
            return new T_GENM_PERSONA_NATURAL_DA().prd_update_usuario_ssp(o_Genm_Persona_natural, Id_Tipo_suceso);
        }
        public Dictionary<string, object> prd_actualiza_email_avsec(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural)
        {
            return new T_GENM_PERSONA_NATURAL_DA().prd_actualiza_email_avsec(o_Genm_Persona_natural);
        }
        public Dictionary<string, object> prd_inserta_persona_avsec(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural)
        {
            return new T_GENM_PERSONA_NATURAL_DA().prd_inserta_persona_avsec(o_Genm_Persona_natural);
        }
        public List<T_GENM_PERSONA_NATURAL> prd_lista_director_dsa()
        {
            return new T_GENM_PERSONA_NATURAL_DA().prd_lista_director_dsa();
        }

        public List<T_GENM_PERSONA_NATURAL> prd_lista_persona(string In_Criterio)
        {
            return new T_GENM_PERSONA_NATURAL_DA().prd_lista_persona(In_Criterio);
        }
        public List<T_GENM_PERSONA_NATURAL> prd_get_medico()
        {
            return new T_GENM_PERSONA_NATURAL_DA().prd_get_medico();
        }
        public T_GENM_PERSONA_NATURAL prd_get_user_prevalidacion(string Id_Usuario, int Id_PJ)
        {
            return new T_GENM_PERSONA_NATURAL_DA().prd_get_user_prevalidacion(Id_Usuario, Id_PJ);
        }
        public Dictionary<string, object> prd_inserta_usuario_prevalidacion(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural)
        {
            return new T_GENM_PERSONA_NATURAL_DA().prd_inserta_usuario_prevalidacion(o_Genm_Persona_natural);
        }
        public Dictionary<string, object> prd_update_usuario_prevalidacion(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural)
        {
            return new T_GENM_PERSONA_NATURAL_DA().prd_update_usuario_prevalidacion(o_Genm_Persona_natural);
        }
    }
}
