using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;

namespace UtilFactoria
{
    public class HtmlHelperLibrary
    {
        public static StringBuilder HtmlTipoUnidadMenuCombox(List<T_MAE_UNIDAD_MEDIDA> lista, string Objeto, string defaultValue, string Href = "#", string valInicialDefecto = "" , string valUniDefecto = "")
        {
            StringBuilder cadHtml = new StringBuilder();

            valInicialDefecto = valInicialDefecto.Trim().Equals(string.Empty) == true ? string.Empty : CShrapEncryption.EncryptString(valInicialDefecto.Trim(), VariablesWeb.AuthKey);
            valUniDefecto = valUniDefecto.Trim().Equals(string.Empty) == true ? "[Tipo de Unidad]" : valUniDefecto;

            cadHtml.Append("<div class='input-group-btn'>");

            if (defaultValue.Trim().Equals(string.Empty))
            {
                cadHtml.Append("<button class='btn btn-default dropdown-toggle dropdown' type='button' name='" + Objeto + "' id='" + Objeto + "' uni-value='" + valInicialDefecto + "' data-toggle='dropdown' aria-haspopup='true' aria-expanded='true'>");
                cadHtml.Append(valUniDefecto);
                cadHtml.Append("<span class='caret'></span>");
                cadHtml.Append("</button>");
            }
            else
            {
                List<T_MAE_UNIDAD_MEDIDA> valueDefault = (from model in lista where model.XUNIDAD_MEDIDA == defaultValue select model).ToList();
                if (valueDefault.Count > 0)
                {
                    cadHtml.Append("<button class='btn btn-default dropdown-toggle' type='button' id='" + Objeto + "' uni-value='" + valueDefault[0].XUNIDAD_MEDIDA + "' data-toggle='dropdown' aria-haspopup='true' aria-expanded='true'>");
                    cadHtml.Append(valueDefault[0].UNI_MEDIDA);
                    cadHtml.Append("<span class='caret'></span>");
                    cadHtml.Append("</button>");
                }
                else
                {
                    cadHtml.Append("<button class='btn btn-default dropdown-toggle dropdown' type='button' name='" + Objeto + "' id='" + Objeto + "' uni-value='" + valInicialDefecto + "' data-toggle='dropdown' aria-haspopup='true' aria-expanded='true'>");
                    cadHtml.Append(valUniDefecto);
                    cadHtml.Append("<span class='caret'></span>");
                    cadHtml.Append("</button>");
                }
            }

            cadHtml.Append("<ul class='dropdown-menu pull-right'>");

            foreach (T_MAE_UNIDAD_MEDIDA objUnidad in lista)
            {
                cadHtml.Append("<li><a href='" + Href + "' btn-value='" + Objeto + "' uni-value='" + objUnidad.XUNIDAD_MEDIDA + "' >" + objUnidad.UNI_MEDIDA + "</a></li>");
            }

            cadHtml.Append("</ul>");
            cadHtml.Append("</div>");

            return cadHtml;
        }

        public static StringBuilder HtmlLista(string Objeto)
        {
            StringBuilder cadHtml = new StringBuilder();

            cadHtml.Append(Objeto);            

            return cadHtml;
        }

    }
}
