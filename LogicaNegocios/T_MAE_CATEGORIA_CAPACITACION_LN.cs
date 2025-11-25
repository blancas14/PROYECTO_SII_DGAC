using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_CATEGORIA_CAPACITACION_LN
    {
        public List<T_MAE_CATEGORIA_CAPACITACION> PRD_LISTA_CATEGORIA()
        {
            return new T_MAE_CATEGORIA_CAPACITACION_DA().PRD_LISTA_CATEGORIA();
        }
        public bool PRD_ACTUALIZA_MOVIMIENTO(string IN_ID_MENU_ORIGEN, string IN_ID_MENU_DESTINO, string IN_MODO, int IN_ID_USUARIO, DateTime IN_FECHA, string IN_COD_USUARIO = "")
        {
            return new T_MAE_CATEGORIA_CAPACITACION_DA().PRD_ACTUALIZA_MOVIMIENTO(IN_ID_MENU_ORIGEN,IN_ID_MENU_DESTINO,IN_MODO,IN_ID_USUARIO,IN_FECHA,IN_COD_USUARIO);
        }
        public T_MAE_CATEGORIA_CAPACITACION PRD_MSELECT_CATEGORIA(T_MAE_CATEGORIA_CAPACITACION o_MAE_CATEGORIA_CAPACITACION)
        {
            return new T_MAE_CATEGORIA_CAPACITACION_DA().PRD_MSELECT_CATEGORIA(o_MAE_CATEGORIA_CAPACITACION);
        }

        public Dictionary<string, object> PRD_INSERT_CATEGORIA(T_MAE_CATEGORIA_CAPACITACION o_MAE_CATEGORIA_CAPACITACION)
        {
            return new T_MAE_CATEGORIA_CAPACITACION_DA().PRD_INSERT_CATEGORIA(o_MAE_CATEGORIA_CAPACITACION);
        }
        public Dictionary<string, object> PRD_UPDATE_CATEGORIA(T_MAE_CATEGORIA_CAPACITACION o_MAE_CATEGORIA_CAPACITACION)
        {
            return new T_MAE_CATEGORIA_CAPACITACION_DA().PRD_UPDATE_CATEGORIA(o_MAE_CATEGORIA_CAPACITACION);
        }

        //LISTA CATEGORIA DE CAPACITACIÓN

        public StringBuilder PRD_SELECT_HTML_CATEGORIAS()
        {
            StringBuilder Html_Categorias = new StringBuilder();
            string value = "";

            List<T_MAE_CATEGORIA_CAPACITACION> l_MAE_CATEGORIA_CAPACITACION = new T_MAE_CATEGORIA_CAPACITACION_DA().PRD_LISTA_CATEGORIA().Where(p => p.FLG_ESTADO == true).OrderBy(x => x.ORDEN).ThenBy(t => t.DESCRIPCION).ToList();

            Html_Categorias.Append("<ul class='dropdown-menu'>");
            if(l_MAE_CATEGORIA_CAPACITACION.Count()>0)
            {
                foreach (T_MAE_CATEGORIA_CAPACITACION item in l_MAE_CATEGORIA_CAPACITACION)
	            {
                    value = "<li><a href='javascript:EventCategorizar(|" + item.XID_CATEGORIA_CAPACITACION + "|);' >" + item.DESCRIPCION + "</a></li>";
                    Html_Categorias.Append(value.Replace('|','"')); 
	            }
                
            }
            else
                Html_Categorias.Append("<li>No hay Categorias activas :(</li>");    

            Html_Categorias.Append("</ul>");

            return Html_Categorias;
        }

    }
}
