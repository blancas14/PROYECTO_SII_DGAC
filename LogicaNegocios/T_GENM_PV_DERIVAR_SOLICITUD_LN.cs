using AccesoDatos;
using Entidades;
using System.Collections.Generic;
using System.Xml.Linq;

namespace LogicaNegocios
{
    public class T_GENM_PV_DERIVAR_SOLICITUD_LN
    {
        public Dictionary<string, object> Prd_Recepcionar_Derivacion(T_GENM_PV_DERIVAR_SOLICITUD o_GENM_PV_DERIVAR_SOLICITUD)
        {
            return new T_GENM_PV_DERIVAR_SOLICITUD_DA().Prd_Recepcionar_Derivacion(o_GENM_PV_DERIVAR_SOLICITUD);
        }
        public Dictionary<string, object> Prd_Inserta_Derivacion_Origen(T_GENM_PV_SOLICITUD_PERMISO o_GENM_PV_SOLICITUD_PERMISO)
        {
            return new T_GENM_PV_DERIVAR_SOLICITUD_DA().Prd_Inserta_Derivacion_Origen(o_GENM_PV_SOLICITUD_PERMISO);
        }
        public List<T_GENM_PV_DERIVAR_SOLICITUD> Prd_Sel_Pag_Derivar_Solicitud(T_GENM_PV_DERIVAR_SOLICITUD o_GENM_PV_DERIVAR_SOLICITUD, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_PV_DERIVAR_SOLICITUD_DA().Prd_Sel_Pag_Derivar_Solicitud(o_GENM_PV_DERIVAR_SOLICITUD, NumPag, CantRegxPag);
        }
        public T_GENM_PV_DERIVAR_SOLICITUD Prd_Obtener_Detalle_Solicitd_Derivada(T_GENM_PV_DERIVAR_SOLICITUD o_GENM_PV_DERIVAR_SOLICITUD)
        {
            return new T_GENM_PV_DERIVAR_SOLICITUD_DA().Prd_Obtener_Detalle_Solicitd_Derivada(o_GENM_PV_DERIVAR_SOLICITUD);
        }
        public Dictionary<string, object> Prd_Inserta_Derivacion_Respuesta(T_GENM_PV_DERIVAR_SOLICITUD o_GENM_PV_DERIVAR_SOLICITUD)
        {
            return new T_GENM_PV_DERIVAR_SOLICITUD_DA().Prd_Inserta_Derivacion_Respuesta(o_GENM_PV_DERIVAR_SOLICITUD);
        }
    }
}
