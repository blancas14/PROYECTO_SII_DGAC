using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_ARCHIVO_DIGITAL_JIAC_LN
    {
        public Dictionary<string, object> prd_inserta_expediente(T_GEND_ARCHIVO_DIGITAL_JIAC o_TGENM_EXPEDIENTE)
        {
            return new T_GEND_ARCHIVO_DIGITAL_JIAC_DA().prd_inserta_expediente(o_TGENM_EXPEDIENTE);
        }

        public List<T_GEND_ARCHIVO_DIGITAL_JIAC> prd_sel_Pag_ArchivosJIAC(string XID_INFRACCION, string XID_TIPO_ARCHIVO_JIAC, int page = 0, int pageSIze = 0)
        {
            return new T_GEND_ARCHIVO_DIGITAL_JIAC_DA().prd_sel_Pag_ArchivosJIAC(XID_INFRACCION, XID_TIPO_ARCHIVO_JIAC, page, pageSIze);
        }

        public T_GEND_ARCHIVO_DIGITAL_JIAC prd_detalle_Expediente (string XID_ARCHIVO_DIGITAL_JIAC)
        {
            return new T_GEND_ARCHIVO_DIGITAL_JIAC_DA().prd_detalle_Expediente(XID_ARCHIVO_DIGITAL_JIAC);
        }

        public Dictionary<string, object> prd_Eliminar_Expediente(T_GEND_ARCHIVO_DIGITAL_JIAC o_TGENM_EXPEDIENTE)
        {
            return new T_GEND_ARCHIVO_DIGITAL_JIAC_DA().prd_Eliminar_Expediente(o_TGENM_EXPEDIENTE);
        }

    }
}
