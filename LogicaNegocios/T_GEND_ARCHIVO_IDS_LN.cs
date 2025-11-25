using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_ARCHIVO_IDS_LN
    {
        public List<T_GEND_ARCHIVO_IDS> prd_lista_files_ids(string Index)
        {
            return new T_GEND_ARCHIVO_IDS_DA().prd_lista_files_ids(Index);
        }
        public Dictionary<string, object> prd_insert_file_ids(T_GEND_ARCHIVO_IDS o_T_Gend_Archivo_IDS)
        {
            return new T_GEND_ARCHIVO_IDS_DA().prd_insert_file_ids(o_T_Gend_Archivo_IDS);
        }
        public Dictionary<string, object> prd_delete_file_ids(string Index)
        {
            return new T_GEND_ARCHIVO_IDS_DA().prd_delete_file_ids(Index);
        }
        public T_GEND_ARCHIVO_IDS prd_get_files_ids(T_GEND_ARCHIVO_IDS o_Gend_Archivo_IDS)
        {
            return new T_GEND_ARCHIVO_IDS_DA().prd_get_files_ids(o_Gend_Archivo_IDS);
        }
    }
}
