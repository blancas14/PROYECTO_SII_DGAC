using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_FILE_RESPUESTA_RAI_LN
    {
        public T_GEND_FILE_RESPUESTA_RAI prd_get_archivo_main(string Index)
        {
            return new T_GEND_FILE_RESPUESTA_RAI_DA().prd_get_archivo_main(Index);
        }
    }
}
