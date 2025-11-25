using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_ARCHIVO_OACI_LN
    {
        public Dictionary<string, object> prd_inserta_file_oaci(T_GENM_ARCHIVO_OACI o_T_GENM_ARCHIVO_OACI)
        {
            return new T_GENM_ARCHIVO_OACI_DA().prd_inserta_file_oaci(o_T_GENM_ARCHIVO_OACI);
        }
        public T_GENM_ARCHIVO_OACI prd_det_files_oaci(string Index)
        {
            return new T_GENM_ARCHIVO_OACI_DA().prd_det_files_oaci(Index);
        }
    }
}
