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
    public class T_GEND_ASIG_INSPECTOR_CERTIF_LN
    {
        public Dictionary<string, object> prd_inserta_asig_inspector(XElement xEleInspector, string XID_CERTIFICACION)
        {
            return new T_GEND_ASIG_INSPECTOR_CERTIF_DA().prd_inserta_asig_inspector(xEleInspector, XID_CERTIFICACION);
        }
        public List<T_GEND_ASIG_INSPECTOR_CERTIF> prd_select_GrupoInspectores(T_GEND_ASIG_INSPECTOR_CERTIF obj)
        {
            return new T_GEND_ASIG_INSPECTOR_CERTIF_DA().prd_select_GrupoInspectores(obj);
        }
    }
}
