using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_ARCHIVO_LISTA_DSA_LN
    {
        public Dictionary<string, object> prd_inserta_file_lista_dsa(T_GEND_ARCHIVO_LISTA_DSA o_T_GEND_ARCHIVO_LISTA_DSA)
        {
            return new T_GEND_ARCHIVO_LISTA_DSA_DA().prd_inserta_file_lista_dsa(o_T_GEND_ARCHIVO_LISTA_DSA);
        }
        public List<T_GEND_ARCHIVO_LISTA_DSA> prd_sel_files_lista_dsa(T_GEND_ARCHIVO_LISTA_DSA o_T_GEND_ARCHIVO_LISTA_DSA)
        {
            return new T_GEND_ARCHIVO_LISTA_DSA_DA().prd_sel_files_lista_dsa(o_T_GEND_ARCHIVO_LISTA_DSA);
        }
        public T_GEND_ARCHIVO_LISTA_DSA prd_det_files_lista_dsa(string Index)
        {
            return new T_GEND_ARCHIVO_LISTA_DSA_DA().prd_det_files_lista_dsa(Index);
        }

        public Dictionary<string, object> prd_delete_files_lista_dsa(string Index)
        {
            return new T_GEND_ARCHIVO_LISTA_DSA_DA().prd_delete_files_lista_dsa(Index);
        }
        public int prd_get_cantidad_file(T_GEND_ARCHIVO_LISTA_DSA o_T_GEND_ARCHIVO_LISTA_DSA)
        {
            return new T_GEND_ARCHIVO_LISTA_DSA_DA().prd_get_cantidad_file(o_T_GEND_ARCHIVO_LISTA_DSA);
        }
    }
}
