using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_ARCHIVO_OBS_CIAA_LN
    {
        public T_GEND_ARCHIVO_OBS_CIAA prd_get_archivo(string Index)
        {
            return new T_GEND_ARCHIVO_OBS_CIAA_DA().prd_get_archivo(Index);
        }
    }
}
