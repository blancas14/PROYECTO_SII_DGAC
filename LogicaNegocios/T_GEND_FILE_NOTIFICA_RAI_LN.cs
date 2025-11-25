using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_FILE_NOTIFICA_RAI_LN
    {
        public T_GEND_FILE_NOTIFICA_RAI prd_get_archivo_rai(string Index)
        {
            return new T_GEND_FILE_NOTIFICA_RAI_DA().prd_get_archivo_rai(Index);
        }
    }
}
