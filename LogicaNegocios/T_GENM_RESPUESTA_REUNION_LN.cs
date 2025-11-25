using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_RESPUESTA_REUNION_LN
    {
        public Dictionary<string,object> prd_inserta_Atencion(T_GENM_RESPUESTA_REUNION objRespuesta)
        {
            return new T_GENM_RESPUESTA_REUNION_DA().prd_inserta_Atencion(objRespuesta);
        }
        public Dictionary<string, object> prd_actualiza_Atencion(T_GENM_RESPUESTA_REUNION objRespuesta)
        {
            return new T_GENM_RESPUESTA_REUNION_DA().prd_actualiza_Atencion(objRespuesta);
        }
        public T_GENM_RESPUESTA_REUNION prd_det_atencion(string xid_designacion_reunion, string xid_proceso_certificacion)
        {
            return new T_GENM_RESPUESTA_REUNION_DA().prd_det_atencion(xid_designacion_reunion, xid_proceso_certificacion);
        }

        public Dictionary<string, object> prd_Id_Cert_Reu_Insp(T_GENM_RESPUESTA_REUNION objRespuesta)
        {
            return new T_GENM_RESPUESTA_REUNION_DA().prd_Id_Cert_Reu_Insp(objRespuesta);
        }

        public T_GENM_RESPUESTA_REUNION prd_select_fase_actual_cert(string xid_respuesta_reunion, string xid_hdesignacion_respuesta)
        {
            return new T_GENM_RESPUESTA_REUNION_DA().prd_select_fase_actual_cert(xid_respuesta_reunion, xid_hdesignacion_respuesta);
        }
    }
}
