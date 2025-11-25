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
    public class T_GENM_CONTACTO_LN
    {
        public List<T_GENM_CONTACTO> prd_pagina_Contacto(string Id_Persona_juridica, string filtro_Nombre, string filtro_Apellidos, int hdPag_otragrilla, int hdRegxPag_otragrilla)
        {
            return new T_GENM_CONTACTO_DA().prd_pagina_Contacto(Id_Persona_juridica,  filtro_Nombre, filtro_Apellidos, hdPag_otragrilla, hdRegxPag_otragrilla);
        }
        public List<BEAutocomplete> prd_lista_contacto_emp(string XPERSONA_JURIDICA, string CRITERIO)
        {
            return new T_GENM_CONTACTO_DA().prd_lista_contacto_emp(XPERSONA_JURIDICA, CRITERIO);
        }
        public List<T_GENM_PERSONA_NATURAL> prd_select_personas(string txtNombres, string txtApePaterno, string txtApeMaterno, string txtNro)
        {
            return new T_GENM_CONTACTO_DA().prd_select_personas(txtNombres, txtApePaterno, txtApeMaterno, txtNro);
        }
        public List<BEAutocomplete> prd_select_personas(string Filtro)
        {
            return new T_GENM_CONTACTO_DA().prd_select_personas(Filtro);
        }

        public List<BEAutocomplete> prd_BuscaPersonaJuridica(string Filtro)
        {
            return new T_GENM_CONTACTO_DA().prd_BuscaPersonaJuridica(Filtro);
        }

        public Dictionary<string, object> prd_inserta_contacto(T_GENM_CONTACTO oContacto)
        {
            return new T_GENM_CONTACTO_DA().prd_inserta_contacto(oContacto);
        }
        public T_GENM_CONTACTO prd_detalle_contacto(T_GENM_CONTACTO oContacto)
        {
            return new T_GENM_CONTACTO_DA().prd_detalle_contacto(oContacto);
        }
        public Dictionary<string, object> prd_actualiza_contacto(T_GENM_CONTACTO oContacto)
        {
            return new T_GENM_CONTACTO_DA().prd_actualiza_contacto(oContacto);
        }
        public Dictionary<string, object> prd_elimina_contacto(T_GENM_CONTACTO oContacto)
        {
            return new T_GENM_CONTACTO_DA().prd_elimna_contacto(oContacto);
        }
        public T_GENM_PERSONA_NATURAL prd_detalle_persona_natural(string documento)
        {
            T_GENM_PERSONA_NATURAL oPersonaNatural = new T_GENM_CONTACTO_DA().prd_detalle_persona_natural(documento);
            return oPersonaNatural;
        }
        public List<T_GENM_CONTACTO> prd_select_contacto_cargo(string XCONTACTO)
        {
            return new T_GENM_CONTACTO_DA().prd_select_contacto_cargo(XCONTACTO);
        }
        public List<T_GENM_CONTACTO> prd_sel_dist_contacto_cargo(string XPERSONAJURIDICA, string XCONTACTO)
        {
            return new T_GENM_CONTACTO_DA().prd_sel_dist_contacto_cargo(XPERSONAJURIDICA, XCONTACTO);
        }
        public List<string> prd_sel_contacto_ofic_refer(string X_CONTACTO, string XOFICIO_INSPECCION)
        {
            return new T_GENM_CONTACTO_DA().prd_sel_contacto_ofic_refer(X_CONTACTO, XOFICIO_INSPECCION);
        }

        public List<BEAutocomplete> prd_BuscaPersonaJuridicaCert(string Filtro)
        {
            return new T_GENM_CONTACTO_DA().prd_BuscaPersonaJuridicaCert(Filtro);
        }
        public List<T_GENM_CONTACTO> prd_pagina_Contacto_Rep_Legales(string Id_Persona_juridica)
        {
            return new T_GENM_CONTACTO_DA().prd_pagina_Contacto_Rep_Legales(Id_Persona_juridica);
        }
        public List<BEAutocomplete> prd_BuscaPersonaJuridicaFase(string Filtro, string obj_OrdenFase)
        {
            return new T_GENM_CONTACTO_DA().prd_BuscaPersonaJuridicaFase(Filtro, obj_OrdenFase);
        }
        public List<T_GENM_CONTACTO> prd_select_contacto_oficio(string In_Id_PJ)
        {
            return new T_GENM_CONTACTO_DA().prd_select_contacto_oficio(In_Id_PJ);
        }

        public List<T_GENM_CONTACTO> prd_lista_contacto_pa()
        {
            return new T_GENM_CONTACTO_DA().prd_rpt_contacto_pa();
        }

        public StringBuilder prd_rpt_contacto_pa()
        {
            StringBuilder strTableHeader = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();
            StringBuilder strTableFooter = new StringBuilder();
            StringBuilder strTableTotal = new StringBuilder();

            StringBuilder strBodyBegin = new StringBuilder();
            StringBuilder strBodyBeginEnd = new StringBuilder();

            List<T_GENM_CONTACTO> l_Contacto = new T_GENM_CONTACTO_DA().prd_rpt_contacto_pa();


            strBodyBegin.Append("<html>");
            strBodyBegin.Append("<head>");
            strBodyBegin.Append("<title>Plan de Vigilancia Anual</title>");
            strBodyBegin.Append("</head>");
            strBodyBegin.Append("<body>");

            strBodyBegin.Append("<img src='http://www.codigopostal.gob.pe/images/mtcLogo.png' style='float:left'/>");
            strBodyBegin.Append("<br>");
            strBodyBegin.Append("<br>");

            strBodyBegin.Append("<h4 style='font-family: Calibri;'>");
            strBodyBegin.Append("<center><b>LISTADO DE CONTACTOS DEL PARQUE AÉREO</b></center>");
            strBodyBegin.Append("</h4>");
            strBodyBeginEnd.Append("</body>");
            strBodyBeginEnd.Append("</html>");

            strTableBody.Append("<table border='3' class='table table-striped table-bordered table-hover table-condensed'>");
            strTableBody.Append("<tr>");

            strTableBody.Append("<td width='50px' style='text-align: center; background-color: #A1C1DE;'>");
            strTableBody.Append("<strong>ITEM</strong>");
            strTableBody.Append("</td>");

            strTableBody.Append("<td width='300px' style='text-align: center; background-color: #A1C1DE;'>");
            strTableBody.Append("<strong>EMPRESA</strong>");
            strTableBody.Append("</td>");

            strTableBody.Append("<td width='300px' style='text-align: center; background-color: #A1C1DE;'>");
            strTableBody.Append("<strong>DIRECCIÓN</strong>");
            strTableBody.Append("</td>");

            strTableBody.Append("<td width='300px' style='text-align: center; background-color: #A1C1DE;'>");
            strTableBody.Append("<strong>REPRESENATNTE</strong>");
            strTableBody.Append("</td>");

            strTableBody.Append("<td width='200px' style='text-align: center; background-color: #A1C1DE;'>");
            strTableBody.Append("<strong>CARGO</strong>");
            strTableBody.Append("</td>");

            strTableBody.Append("<td width='100px' style='text-align: center;background-color: #A1C1DE;'>");
            strTableBody.Append("<strong>CELULAR</strong>");
            strTableBody.Append("</td>");

            strTableBody.Append("<td width='180px' style='text-align: center;background-color: #A1C1DE;'>");
            strTableBody.Append("<strong>CORREO</strong>");
            strTableBody.Append("</td>");

            strTableBody.Append("</tr>");

            int contador = 0;
            foreach (T_GENM_CONTACTO objContacto in l_Contacto)
            {
                contador = contador + 1;
                strTableBody.Append("<tr>");
                strTableBody.Append("<td style='text-align: center;'>" + contador + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + objContacto.XPERSONA_NATURAL + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + objContacto.DIRECCION + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + objContacto.NOMBRE_COMPLETO + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + objContacto.CARGO_DESCRIPCION + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + objContacto.TELEFONO + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + objContacto.CORREO + "</td>");

                strTableBody.Append("</tr>");
            }


            strTableBody.Append("</table>");


            strTableTotal.Append(strBodyBegin.ToString());
            strTableTotal.Append(strTableBody.ToString());
            strTableTotal.Append(strBodyBeginEnd.ToString());


            return strTableTotal;
        }
    }
}
