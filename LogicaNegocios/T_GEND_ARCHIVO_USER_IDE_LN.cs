using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_ARCHIVO_USER_IDE_LN
    {
        public Dictionary<string, object> prd_inserta_file_user_ide(T_GEND_ARCHIVO_USER_IDE o_T_GEND_ARCHIVO_USER_IDE)
        {
            return new T_GEND_ARCHIVO_USER_IDE_DA().prd_inserta_file_user_ide(o_T_GEND_ARCHIVO_USER_IDE);
        }
        public T_GEND_ARCHIVO_USER_IDE prd_get_file_ide(int Id_Archivo)
        {
            return new T_GEND_ARCHIVO_USER_IDE_DA().prd_get_file_ide(Id_Archivo);
        }
        public Dictionary<string, object> prd_delete_file_user_ide(T_GEND_ARCHIVO_USER_IDE o_T_GEND_ARCHIVO_USER_IDE)
        {
            return new T_GEND_ARCHIVO_USER_IDE_DA().prd_delete_file_user_ide(o_T_GEND_ARCHIVO_USER_IDE);
        }
    }
}
