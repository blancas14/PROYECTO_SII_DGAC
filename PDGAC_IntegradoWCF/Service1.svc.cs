using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_IntegradoWCF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

namespace PDGAC_IntegradoWCF
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service1" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select Service1.svc or Service1.svc.cs at the Solution Explorer and start debugging.
    public class Service1 : IService1
    {
        public List<T_GENM_INSPECCION_LISTA_WCF> prd_select_prueba()
        {
            var Resultado = new T_GENM_INSPECCION_LISTA_DSA_LN().prd_select_prueba();
            var lResultado = Resultado.Select(x => new T_GENM_INSPECCION_LISTA_WCF
            {
                ANIO_GEN = x.ANIO_GEN,
                RAZON_SOCIAL = x.RAZON_SOCIAL
            }).ToList();

            return lResultado;
        }

        public T_VIEW_PERSONAL_AERONAUTICO_WCF prd_view_personal_aeronautico(string numeroDocumento)
        {
            if (numeroDocumento == null)
            {
                throw new ArgumentNullException("numeroDocumento");
            }
            var Resultado = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_view_personal_aeronautico(numeroDocumento);
            if (Resultado == null)
            {
                return null;
            }

            return new T_VIEW_PERSONAL_AERONAUTICO_WCF
            {
                ID_PERSONAL_AERONAUTICO = Resultado.ID_PERSONAL_AERONAUTICO,
                APELLIDO_PATERNO = Resultado.APELLIDO_PATERNO,
                APELLIDO_MATERNO = Resultado.APELLIDO_MATERNO,
                NOMBRES = Resultado.NOMBRES,
                CORREO = Resultado.CORREO,
                NUMERO_DOCUMENTO = Resultado.NUMERO_DOCUMENTO,
                NRO_LEGAJO = Resultado.NRO_LEGAJO,
                TELEFONO = Resultado.TELEFONO,
                DIRECCION = Resultado.DIRECCION,
                UBIGEO = Resultado.UBIGEO,
                OCUPACION = Resultado.OCUPACION,
                OBSERVACION = Resultado.OBSERVACION,
                ARCHIVO_FOTO = Resultado.ARCHIVO_FOTO,
                ARCHIVO_FIRMA = Resultado.ARCHIVO_FIRMA,
                ID_TIPO_FUNCION = Resultado.ID_TIPO_FUNCION,
                ID_PERSONA_JURIDICA = Resultado.ID_PERSONA_JURIDICA
            };
        }

        public T_GENM_RESPUESTA_WCF prd_inserta_evaluacion(T_GENM_EVALUACION_LIC_WCF evaluacion)
        {
            try
            {
                T_GENM_EVALUACION_LIC o_Evaluacion = new T_GENM_EVALUACION_LIC();
                o_Evaluacion.ID_TIPO_EVALUACION_LIC = evaluacion.XID_TIPO_EVALUACION_LIC;
                o_Evaluacion.ID_TIPO_LICENCIA = evaluacion.XID_TIPO_LICENCIA;
                o_Evaluacion.ID_PERSONAL_AERONAUTICO = evaluacion.XID_PERSONAL_AERONAUTICO;
                o_Evaluacion.FECHA_EVALUACION = DataUtil.DateToStrDMY(evaluacion.FECHA_EVALUACION);

                //Dictionary<string, object> result = new Dictionary<string, object>();
                var result = new T_GENM_EVALUACION_LIC_LN().prd_inserta_evaluacion_wcf(o_Evaluacion);

                return new T_GENM_RESPUESTA_WCF
                {
                    FLAG = Convert.ToInt16(result["flag"]).ToString(),
                    MENSAJE = result["message"].ToString()
                };
            }
            catch (Exception ex)
            {
                return new T_GENM_RESPUESTA_WCF
                {
                    FLAG = "0",
                    MENSAJE = ex.Message
                };
            }
            
        }
    }
}
