using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace LogicaNegocios
{
    public class T_GEND_ORP_NIVEL_RBS_LN
    {
        public Dictionary<string, object> prd_insertar_orp(T_GEND_ORP_NIVEL_RBS o_GEND_ORP_NIVEL_RBS, XElement xEleContenido, XElement xEleResultado)
        {
            return new T_GEND_ORP_NIVEL_RBS_DA().prd_insertar_orp(o_GEND_ORP_NIVEL_RBS, xEleContenido, xEleResultado);
        }
    }
}
