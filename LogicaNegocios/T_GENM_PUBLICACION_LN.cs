using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_PUBLICACION_LN
    {
        public Dictionary<string, object> prd_inserta_publicacion(T_GENM_PUBLICACION o_Publicacion)
        {
            return new T_GENM_PUBLICACION_DA().prd_inserta_publicacion(o_Publicacion);
        }
        public T_GENM_PUBLICACION prd_get_publicacion(T_GENM_PUBLICACION o_Publicacion)
        {
            return new T_GENM_PUBLICACION_DA().prd_get_publicacion(o_Publicacion);
        }
        public StringBuilder prd_get_contenido(T_GENM_PUBLICACION o_Publicacion)
        {
            List<StringBuilder> l_resultado = new List<StringBuilder>();
            
            StringBuilder strTableHeader = new StringBuilder();
            StringBuilder strTableFoot = new StringBuilder();
            StringBuilder strTable = new StringBuilder();
            StringBuilder strTableGroupExtranjero = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();
            StringBuilder strBody = new StringBuilder();
            StringBuilder strBodyEnd = new StringBuilder();

            

            T_GENM_PUBLICACION o_Genm_Publicacion = new T_GENM_PUBLICACION_DA().prd_get_publicacion(o_Publicacion);

            foreach(var item in o_Genm_Publicacion.l_T_GENM_PUBLICACION)
            {
                strBody.Clear();
                //strBody.Append("<h4 class='media-heading'>" + item.TITULO + "</h4>");
                strBody.Append(item.ID_PUBLICACION);
                strBody.Append("*");
                strBody.Append(item.HORA_PUBLICADA);
                //strBody.Append("<p>" + item.MENSAJE + "</p>");
                //strBody.Append("<div class='form-inline' style='margin-bottom:20px;'>");
                //strBody.Append("<div class='form-group'>");
                //strBody.Append("<i class='fa fa-file-pdf-o'></i>");
                //strBody.Append("<a href='javascript:void(0)' onclick='abrirArchivo('" + item.DESC_ARCHIVO + "', '" + item.ARCHIVO_PUBLICACION + "')'> " + item.ARCHIVO_PUBLICACION + "</a>");
                //strBody.Append("</div>");
                //strBody.Append("</div>");

                //strBody.Append("<p>");
                //strBody.Append("<a class='btn btn-warning' role='button' data-toggle='collapse' href='#collapseExample_" + item.ID_PUBLICACION + "' aria-expanded='false' aria-controls='collapseExample'>");
                //strBody.Append("<span class='glyphicon glyphicon-comment'>  </span> <span class='badge' id='CANTIDAD_MENSAJE_" + item.ID_PUBLICACION + "'> " + item.ORDEN_COMENTARIO + "</span>");
                //strBody.Append("</a>");
                //strBody.Append("</p>");

                //strBody.Append("<div class='collapse' id='collapseExample_" + item.ID_PUBLICACION + "'>");
                //foreach(var comentario in o_Genm_Publicacion.l_T_GENM_MENSAJE_PUBLICACION.Where(p => p.ID_PUBLICACION == item.ID_PUBLICACION && p.ID_MENSAJE_ORIGEN != 0))
                //{
                //    strBody.Append("<div class='well'>");
                //    strBody.Append("<div class='media'>");
                //    strBody.Append("<div class='media-left'>");
                //    strBody.Append("<a href='#'>");
                //    strBody.Append("<img class='media-object' alt='' src='/upload/foto_persona_natural?img=" + comentario.ARCHIVO_FOTO + "' style='width: 64px; height: 64px; border-radius:100%'>");
                //    strBody.Append("</a>");
                //    strBody.Append("</div>");
                //    strBody.Append("div class='media-body'");
                //    strBody.Append("<p>" + comentario.DESCRIPCION + "</p>");
                //    strBody.Append("</div>");
                //    strBody.Append("</div>");
                //    strBody.Append("</div>");

                //}
                
                strTable.Append(strBody.ToString());
                strTable.Append("|");
            }

            return strTable;

        }

    }
}
