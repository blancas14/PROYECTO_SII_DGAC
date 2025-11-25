using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_ARCHIVO_SSP_LN
    {
        public Dictionary<string, object> prd_inserta_archivo(T_GEND_ARCHIVO_SSP o_T_Gend_Archivo)
        {
            return new T_GEND_ARCHIVO_SSP_DA().prd_inserta_archivo(o_T_Gend_Archivo);
        }
        public T_GEND_ARCHIVO_SSP prd_det_files_ssp(string Index)
        {
            return new T_GEND_ARCHIVO_SSP_DA().prd_det_files_ssp(Index);
        }
    }
}
