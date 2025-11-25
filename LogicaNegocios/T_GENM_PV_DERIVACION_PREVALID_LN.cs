using AccesoDatos;
using Entidades;
using System.Collections.Generic;
using System.Xml.Linq;

namespace LogicaNegocios
{
    public class T_GENM_PV_DERIVACION_PREVALID_LN
    {
        public Dictionary<string, object> Prd_Recepcionar_Derivacion(T_GENM_PV_DERIVACION_PREVALID o_GENM_PV_DERIVACION_PREVALID)
        {
            return new T_GENM_PV_DERIVACION_PREVALID_DA().Prd_Recepcionar_Derivacion(o_GENM_PV_DERIVACION_PREVALID);
        }
        public T_GENM_DERIVACION_PERMISO_AUT Prd_Lista_Colaborador_Deriva()
        {
            return new T_GENM_DERIVACION_PERMISO_AUT_DA().Prd_Lista_Colaborador_Deriva();
        }
        public T_GENM_DERIVACION_PERMISO_AUT Prd_Lista_Colaborador_H_Deriva(string XID_PERMISO_VUELO, string DateDeriva)
        {
            return new T_GENM_DERIVACION_PERMISO_AUT_DA().Prd_Lista_Colaborador_H_Deriva(XID_PERMISO_VUELO, DateDeriva);
        }
        public List<T_GENM_PV_DERIVACION_PREVALID> Prd_Sel_Pag_Derivacion_Prevalidacion_Pv(T_GENM_PV_DERIVACION_PREVALID o_GENM_PV_DERIVACION_PREVALID, /*string xid_situacion,*/ int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_PV_DERIVACION_PREVALID_DA().Prd_Sel_Pag_Derivacion_Prevalidacion_Pv(o_GENM_PV_DERIVACION_PREVALID, /*xid_situacion, */NumPag, CantRegxPag);
        }
        public Dictionary<string, object> Prd_Inserta_Derivacion_Origen(BEPrevalidacionPV o_GENM_PV_SOLICITUD_PERMISO, XElement xEleDerivacion)
        {
            return new T_GENM_PV_DERIVACION_PREVALID_DA().Prd_Inserta_Derivacion_Origen(o_GENM_PV_SOLICITUD_PERMISO, xEleDerivacion);
        }
        public Dictionary<string, object> Prd_Inserta_Derivacion_Respuesta(T_GENM_PV_DERIVACION_PREVALID o_GENM_PV_DERIVACION_PREVALID)
        {
            return new T_GENM_PV_DERIVACION_PREVALID_DA().Prd_Inserta_Derivacion_Respuesta(o_GENM_PV_DERIVACION_PREVALID);
        }
        public T_GENM_DERIVACION_PERMISO_AUT Prd_Mselect_Derivacion_Permiso_Aut(T_GENM_DERIVACION_PERMISO_AUT o_GENM_DERIVACION_PERMISO_AUT_FINAL)
        {
            return new T_GENM_DERIVACION_PERMISO_AUT_DA().Prd_Mselect_Derivacion_Permiso_Aut(o_GENM_DERIVACION_PERMISO_AUT_FINAL);
        }
        public T_GENM_DERIVACION_PERMISO_AUT Prd_Situacion_Solicitud_PVN(string xid_permiso_Vuelo = "", string xid_AreaEvaluadora = "")
        {
            return new T_GENM_DERIVACION_PERMISO_AUT_DA().Prd_Situacion_Solicitud_PVN(xid_permiso_Vuelo, xid_AreaEvaluadora);
        }
        public T_GENM_DERIVACION_PERMISO_AUT Prd_Lista_Colaborador_Deriva_Jefe()
        {
            return new T_GENM_DERIVACION_PERMISO_AUT_DA().Prd_Lista_Colaborador_Deriva_Jefe();
        }
        public Dictionary<string, object> Prd_Inserta_Derivacion_Jefe(T_GENM_DERIVACION_PERMISO_AUT objDerivacion)
        {
            return new T_GENM_DERIVACION_PERMISO_AUT_DA().Prd_Inserta_Derivacion_Jefe(objDerivacion);
        }
        public T_GENM_PV_DERIVACION_PREVALID Prd_Obtener_Detalle_Documentacion_Derivada(T_GENM_PV_DERIVACION_PREVALID o_GENM_PV_DERIVACION_PREVALID)
        {
            return new T_GENM_PV_DERIVACION_PREVALID_DA().Prd_Obtener_Detalle_Documentacion_Derivada(o_GENM_PV_DERIVACION_PREVALID);
        }
    }
}
