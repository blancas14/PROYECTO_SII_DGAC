using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_USUARIO_GIRO_LN    
    {
        public Dictionary<string, object> prd_inserta_usuario_giro(T_GEND_USUARIO_GIRO o_TGEND_USUARIO_GIRO)
        {
            return new T_GEND_USUARIO_GIRO_DA().prd_inserta_usuario_giro(o_TGEND_USUARIO_GIRO);
        }
    }

}
