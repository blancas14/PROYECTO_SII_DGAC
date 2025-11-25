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
    public class T_GENM_TIPO_ADJUNTO_PERMISO_LN
    {
        public List<T_GENM_TIPO_ADJUNTO_PERMISO> PRD_PAG_ADJUNTO_PERMISO(string XID_PERMISO_AMBITO)
        {
            return new T_GENM_TIPO_ADJUNTO_PERMISO_DA().PRD_PAG_ADJUNTO_PERMISO(XID_PERMISO_AMBITO);        
        }
        public Dictionary<string, object> PRD_INSERT_ASOCIACION_DOCUMENTOS_PERMISO_AUT(string XID_PERMISO_AMBITO, XElement xEleDocuments)
        {
            return new T_GENM_TIPO_ADJUNTO_PERMISO_DA().PRD_INSERT_ASOCIACION_DOCUMENTOS_PERMISO_AUT(XID_PERMISO_AMBITO, xEleDocuments);
        }
    }
}
