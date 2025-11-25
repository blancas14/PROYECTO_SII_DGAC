using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_DISPOSICION_INFRACCION_LN
    {
        public Dictionary<string, object> prd_inserta_Sometimiento(T_GEND_DISPOSICION_INFRACCION objDisposicion)
        {
            return new T_GEND_DISPOSICION_INFRACCION_DA().prd_inserta_Sometimiento(objDisposicion);
        }
        public Dictionary<string, object> prd_actualiza_Sometimiento(T_GEND_DISPOSICION_INFRACCION objDisposicion)
        {
            return new T_GEND_DISPOSICION_INFRACCION_DA().prd_actualiza_Sometimiento(objDisposicion);
        }
        public T_GEND_DISPOSICION_INFRACCION prd_det_all_infraccion(string xid_detalle_infraccion)
        {
            return new T_GEND_DISPOSICION_INFRACCION_DA().prd_det_all_infraccion(xid_detalle_infraccion);
        }
        public Dictionary<string, object> prd_inserta_Dictamen(T_GEND_DISPOSICION_INFRACCION objDisposicion)
        {
            return new T_GEND_DISPOSICION_INFRACCION_DA().prd_inserta_Dictamen(objDisposicion);
        }
        public Dictionary<string, object> prd_actualiza_Dictamen(T_GEND_DISPOSICION_INFRACCION objDisposicion)
        {
            return new T_GEND_DISPOSICION_INFRACCION_DA().prd_actualiza_Dictamen(objDisposicion);
        }
        public Dictionary<string, object> prd_inserta_NotificacionRD(T_GEND_DISPOSICION_INFRACCION objDisposicion)
        {
            return new T_GEND_DISPOSICION_INFRACCION_DA().prd_inserta_NotificacionRD(objDisposicion);
        }
        public Dictionary<string, object> prd_actualiza_NotificacionRD(T_GEND_DISPOSICION_INFRACCION objDisposicion)
        {
            return new T_GEND_DISPOSICION_INFRACCION_DA().prd_actualiza_NotificacionRD(objDisposicion);
        }

        public Dictionary<string, object> prd_inserta_RecursoReconsideracion(T_GEND_DISPOSICION_INFRACCION objDisposicion)
        {
            return new T_GEND_DISPOSICION_INFRACCION_DA().prd_inserta_RecursoReconsideracion(objDisposicion);
        }
        public Dictionary<string, object> prd_actualiza_RecursoReconsideracion(T_GEND_DISPOSICION_INFRACCION objDisposicion)
        {
            return new T_GEND_DISPOSICION_INFRACCION_DA().prd_actualiza_RecursoReconsideracion(objDisposicion);
        }

        public Dictionary<string, object> prd_inserta_RecursoApelacion(T_GEND_DISPOSICION_INFRACCION objDisposicion)
        {
            return new T_GEND_DISPOSICION_INFRACCION_DA().prd_inserta_RecursoApelacion(objDisposicion);
        }
        public Dictionary<string, object> prd_actualiza_RecursoApelacion(T_GEND_DISPOSICION_INFRACCION objDisposicion)
        {
            return new T_GEND_DISPOSICION_INFRACCION_DA().prd_actualiza_RecursoApelacion(objDisposicion);
        }

        public decimal prd_det_monto_notif(string xid_detalle_infraccion)
        {
            return new T_GEND_DISPOSICION_INFRACCION_DA().prd_det_monto_notif(xid_detalle_infraccion);
        }

        public Dictionary<string, object> prd_inserta_ProntoPago(T_GEND_DISPOSICION_INFRACCION objDisposicion)
        {
            return new T_GEND_DISPOSICION_INFRACCION_DA().prd_inserta_ProntoPago(objDisposicion);
        }
        public Dictionary<string, object> prd_actualiza_ProntoPago(T_GEND_DISPOSICION_INFRACCION objDisposicion)
        {
            return new T_GEND_DISPOSICION_INFRACCION_DA().prd_actualiza_ProntoPago(objDisposicion);
        }

        public T_GEND_DISPOSICION_INFRACCION prd_det_disposicion_copiado(string xid_detalle_infraccion)
        {
            return new T_GEND_DISPOSICION_INFRACCION_DA().prd_det_disposicion_copiado(xid_detalle_infraccion);
        }
        public Dictionary<string, object> prd_inserta_ProcesoContencioso(T_GEND_DISPOSICION_INFRACCION objDisposicion)
        {
            return new T_GEND_DISPOSICION_INFRACCION_DA().prd_inserta_ProcesoContencioso(objDisposicion);
        }
        public Dictionary<string, object> prd_actualiza_ProcesoContencioso(T_GEND_DISPOSICION_INFRACCION objDisposicion)
        {
            return new T_GEND_DISPOSICION_INFRACCION_DA().prd_actualiza_ProcesoContencioso(objDisposicion);
        }
        public Dictionary<string, object> prd_inserta_ProcesoSuspencion(T_GEND_DISPOSICION_INFRACCION objDisposicion)
        {
            return new T_GEND_DISPOSICION_INFRACCION_DA().prd_inserta_ProcesoSuspencion(objDisposicion);
        }
        public Dictionary<string, object> prd_actualiza_ProcesoSuspencion(T_GEND_DISPOSICION_INFRACCION objDisposicion)
        {
            return new T_GEND_DISPOSICION_INFRACCION_DA().prd_actualiza_ProcesoSuspencion(objDisposicion);
        }


        public Dictionary<string, object> prd_inserta_PagoCoctivo(T_GEND_PAGOS_INFRACCION objDisposicion)
        {
            return new T_GEND_DISPOSICION_INFRACCION_DA().prd_inserta_PagoCoctivo(objDisposicion);
        }
        public Dictionary<string, object> prd_actualiza_PagoCoctivo(T_GEND_PAGOS_INFRACCION objDisposicion)
        {
            return new T_GEND_DISPOSICION_INFRACCION_DA().prd_actualiza_PagoCoctivo(objDisposicion);
        }

    }
}
