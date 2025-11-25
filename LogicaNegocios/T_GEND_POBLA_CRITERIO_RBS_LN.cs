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
    public class T_GEND_POBLA_CRITERIO_RBS_LN
    {
        public Dictionary<string, object> prd_insertar_dato_especifico(T_GEND_POBLA_CRITERIO_RBS o_GEND_POBLA_CRITERIO_RBS, XElement xEleContenido)
        {
            return new T_GEND_POBLA_CRITERIO_RBS_DA().prd_insertar_dato_especifico(o_GEND_POBLA_CRITERIO_RBS, xEleContenido);
        }
    }
}
