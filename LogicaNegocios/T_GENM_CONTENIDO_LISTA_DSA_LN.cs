using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_CONTENIDO_LISTA_DSA_LN
    {
        public Dictionary<string, object> prd_inserta_contenido(T_GENM_CONTENIDO_LISTA_DSA o_TGENM_CONTENIDO_LISTA_DSA)
        {
            return new T_GENM_CONTENIDO_LISTA_DSA_DA().prd_inserta_contenido(o_TGENM_CONTENIDO_LISTA_DSA);
        }

        public Dictionary<string, object> prd_actualiza_contenido(T_GENM_CONTENIDO_LISTA_DSA o_TGENM_CONTENIDO_LISTA_DSA)
        {
            return new T_GENM_CONTENIDO_LISTA_DSA_DA().prd_actualiza_contenido(o_TGENM_CONTENIDO_LISTA_DSA);
        }

        public T_GENM_CONTENIDO_LISTA_DSA prd_get_contenido_lista(T_GENM_CONTENIDO_LISTA_DSA o_TGENM_CONTENIDO_LISTA_DSA)
        {
            return new T_GENM_CONTENIDO_LISTA_DSA_DA().prd_get_contenido_lista(o_TGENM_CONTENIDO_LISTA_DSA);
        }

        public List<T_GENM_CONTENIDO_LISTA_DSA> prd_sel_contenido_lista_veri(string Index)
        {
            return new T_GENM_CONTENIDO_LISTA_DSA_DA().prd_sel_contenido_lista_veri(Index);
        }

        public bool prd_actualizar_movimiento_menu(string IN_ID_MENU_ORIGEN, string IN_ID_MENU_DESTINO, string IN_MODO, int IN_ID_USUARIO, DateTime IN_FECHA)
        {
            return new T_GENM_CONTENIDO_LISTA_DSA_DA().prd_actualizar_movimiento_menu(IN_ID_MENU_ORIGEN, IN_ID_MENU_DESTINO, IN_MODO, IN_ID_USUARIO, IN_FECHA);
        }

        public List<T_GENM_CONTENIDO_LISTA_DSA> prd_recursividad_lista(string Index)
        {
            return new T_GENM_CONTENIDO_LISTA_DSA_DA().prd_recursividad_lista(Index);
        }

        public StringBuilder prd_ver_lista_dsa(string Index)
        {
            StringBuilder strTable = new StringBuilder();

            List<T_GENM_CONTENIDO_LISTA_DSA> l_Contenido_Lista = new T_GENM_CONTENIDO_LISTA_DSA_DA().prd_recursividad_lista(Index);

            strTable.Append("<div class='table-responsive' >");
            strTable.Append("<table class='table table-striped table-bordered table-hover table-condensed'   >");
            
            strTable.Append("<thead>");
            strTable.Append("<tr>");            
            strTable.Append("<th colspan='3' >");
            strTable.Append("Listado");
            strTable.Append("</th>");            
            strTable.Append("</tr>");
            strTable.Append("</thead>");

            strTable.Append("<tbody>");
            foreach (T_GENM_CONTENIDO_LISTA_DSA objContenido in l_Contenido_Lista)
            {
                if(objContenido.FLG_TITULO)
                {
                    strTable.Append("<tr>");

                    strTable.Append("<td colspan='3' >");
                    strTable.Append(objContenido.REFERENCIA);
                    strTable.Append("</td>");

                    strTable.Append("</tr>");   

                }else{
                    strTable.Append("<tr>");
                    
                    strTable.Append("<td>");
                    strTable.Append(objContenido.REFERENCIA);
                    strTable.Append("</td>");

                    strTable.Append("<td>");
                    strTable.Append(objContenido.DESC_RAP_LISTA);
                    strTable.Append("</td>");

                    strTable.Append("<td>");
                    strTable.Append(objContenido.DESCRIPCION);
                    strTable.Append("</td>");
                    
                    strTable.Append("</tr>");   
                }     
            }

            strTable.Append("</tbody>");
            strTable.Append("</table>");
            strTable.Append("</div>");

            strTable.Append("<div class='btn-group'>");
            strTable.Append("<button type='button' class='btn btn-primary btn-lg' id='btnVerLista' ><span class='glyphicon glyphicon-save-file'></span> Ver Lista Verificación</button>");
            strTable.Append("</div>");

            return strTable;
        }
        public List<T_GENM_CONTENIDO_LISTA_DSA> prd_get_subdimension_ide(int Id_Lista_Verificacion, int Id_Dimension)
        {
            return new T_GENM_CONTENIDO_LISTA_DSA_DA().prd_get_subdimension_ide(Id_Lista_Verificacion, Id_Dimension);
        }

    }
}
