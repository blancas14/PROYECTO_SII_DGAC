using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_ARCHIVO_PUBLICACION_LN
    {
        public Dictionary<string, object> prd_inserta_archivo_publica(T_GENM_ARCHIVO_PUBLICACION o_Archivo)
        {
            return new T_GENM_ARCHIVO_PUBLICACION_DA().prd_inserta_archivo_publica(o_Archivo);
        }
        
        
    }
}
