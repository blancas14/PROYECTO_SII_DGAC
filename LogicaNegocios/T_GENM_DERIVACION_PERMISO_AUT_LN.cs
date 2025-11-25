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
    public class T_GENM_DERIVACION_PERMISO_AUT_LN
    {
        public T_GENM_DERIVACION_PERMISO_AUT PRD_LISTA_COLABORADOR_DERIVA()
        {
            return new T_GENM_DERIVACION_PERMISO_AUT_DA().Prd_Lista_Colaborador_Deriva();
        }

        public T_GENM_DERIVACION_PERMISO_AUT PRD_LISTA_COLABORADOR_H_DERIVA(string XID_PERMISO_VUELO, string DateDeriva)
        {
            return new T_GENM_DERIVACION_PERMISO_AUT_DA().Prd_Lista_Colaborador_H_Deriva(XID_PERMISO_VUELO, DateDeriva);
        }

        public Dictionary<string, object> PRD_INSERTA_DERIVACION_ORIGEN(T_GENM_DERIVACION_PERMISO_AUT objDerivacion, string L_AreaColaboradora)
        {
            return new T_GENM_DERIVACION_PERMISO_AUT_DA().PRD_INSERTA_DERIVACION_ORIGEN(objDerivacion, L_AreaColaboradora);
        }

        public T_GENM_DERIVACION_PERMISO_AUT PRD_MSELECT_DERIVACION_PERMISO_AUT(T_GENM_DERIVACION_PERMISO_AUT o_GENM_DERIVACION_PERMISO_AUT_FINAL)
        {
            return new T_GENM_DERIVACION_PERMISO_AUT_DA().Prd_Mselect_Derivacion_Permiso_Aut(o_GENM_DERIVACION_PERMISO_AUT_FINAL);
        }
        public T_GENM_DERIVACION_PERMISO_AUT PRD_SITUACION_SOLICITUD_PVN(string xid_permiso_Vuelo = "", string xid_AreaEvaluadora = "")
        {
            return new T_GENM_DERIVACION_PERMISO_AUT_DA().Prd_Situacion_Solicitud_PVN(xid_permiso_Vuelo, xid_AreaEvaluadora);
        }

        public T_GENM_DERIVACION_PERMISO_AUT PRD_LISTA_COLABORADOR_DERIVA_JEFE()
        {
            return new T_GENM_DERIVACION_PERMISO_AUT_DA().Prd_Lista_Colaborador_Deriva_Jefe();
        }

        public Dictionary<string, object> PRD_INSERTA_DERIVACION_JEFE(T_GENM_DERIVACION_PERMISO_AUT objDerivacion)
        {
            return new T_GENM_DERIVACION_PERMISO_AUT_DA().Prd_Inserta_Derivacion_Jefe(objDerivacion);
        }
    }
}
