using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_ARCHIVO_VUELO_LN
    {
        public Dictionary<string, object> prd_inserta_file_vuelo(T_GEND_ARCHIVO_VUELO o_T_Gend_Archivo_Vuelo)
        {
            return new T_GEND_ARCHIVO_VUELO_DA().prd_inserta_file_vuelo(o_T_Gend_Archivo_Vuelo);
        }
        public T_GEND_ARCHIVO_VUELO prd_det_files_vuelo(string Index)
        {
            return new T_GEND_ARCHIVO_VUELO_DA().prd_det_files_vuelo(Index);
        }
    }
}
