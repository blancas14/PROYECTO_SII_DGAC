using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_ARCHIVO_EXTRANET_LN
    {
        public Dictionary<string, object> prd_update_archivo_extranet(T_GEND_ARCHIVO_EXTRANET o_T_GEND_ARCHIVO_EXTRANET)
        {
            return new T_GEND_ARCHIVO_EXTRANET_DA().prd_update_archivo_extranet(o_T_GEND_ARCHIVO_EXTRANET);
        }
    }
}
