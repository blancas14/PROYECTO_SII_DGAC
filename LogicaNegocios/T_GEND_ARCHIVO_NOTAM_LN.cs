using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_ARCHIVO_NOTAM_LN
    {
        public Dictionary<string, object> prd_inserta_archivo_notam(T_GEND_ARCHIVO_NOTAM o_T_Gend_Archivo)
        {
            return new T_GEND_ARCHIVO_NOTAM_DA().prd_inserta_archivo_notam(o_T_Gend_Archivo);
        }
        public T_GEND_ARCHIVO_NOTAM prd_det_file_notam(string Index)
        {
            return new T_GEND_ARCHIVO_NOTAM_DA().prd_det_file_notam(Index);
        }
    }
}
