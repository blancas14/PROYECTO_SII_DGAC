using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_ARCHIVO_PAC_DS_LN
    {
        public Dictionary<string, object> prd_inserta_archivo(T_GEND_ARCHIVO_PAC_DS o_T_Gend_Archivo)
        {
            return new T_GEND_ARCHIVO_PAC_DS_DA().prd_inserta_archivo(o_T_Gend_Archivo);
        }
        public T_GEND_ARCHIVO_PAC_DS prd_det_file_pac_ds(string Index)
        {
            return new T_GEND_ARCHIVO_PAC_DS_DA().prd_det_file_pac_ds(Index);
        }
        public Dictionary<string, object> prd_borrar_archivo(T_GEND_ARCHIVO_PAC_DS o_T_Gend_Archivo)
        {
            return new T_GEND_ARCHIVO_PAC_DS_DA().prd_borrar_archivo(o_T_Gend_Archivo);
        }
    }
}
