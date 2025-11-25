using AutoMapper;
using Entidades;
using LogicaNegocios;
using PDGAC_IntegradoWCF.DTO;
using PDGAC_IntegradoWCF.Filters;
using PDGAC_IntegradoWCF.Interfaces;
using PDGAC_IntegradoWCF.Models;
using PDGAC_IntegradoWCF.Utils;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.ServiceModel.Web;
using System.Text;
using UtilFactoria;
using UtilFactoria.Log;

namespace PDGAC_IntegradoWCF
{
    [AutomapServiceBehavior]
    public class TramiteRPASService : ITramiteRPASService
    {
        private static readonly ILogger _logger = LogHelper.GetLogger(typeof(TramiteRPASService));

        public StatusResponse<T_GENM_TRANSACCION_RPAS_WCF> Start_Transaction_Rpas(V_START_TRANSACCION_RPAS_WCF v_Start_Transaccion_Rpas_Wcf)
        {
            var response = new StatusResponse<T_GENM_TRANSACCION_RPAS_WCF>();

            try
            {
                var validationResults = ValidatorHelper.Validate(v_Start_Transaccion_Rpas_Wcf);

                if (validationResults.Count > 0)
                {
                    response.Success = false;
                    response.Code = "400";
                    response.Message = "No se puede grabar";
                    response.Validations = validationResults.Select(o => o.ErrorMessage).ToList();
                    return response;
                }

                var o_Genm_Transaccion_Rpas = Mapper.Map<T_GENM_TRANSACCION_RPAS>(v_Start_Transaccion_Rpas_Wcf);
                o_Genm_Transaccion_Rpas.ID_TRANSACCION_STD = Guid.NewGuid().ToString();
                o_Genm_Transaccion_Rpas.FEC_REG = Variables.FechaHoy;

                var result = new T_GENM_TRANSACCION_RPAS_LN().prd_Start_Transaccion_Rpas(o_Genm_Transaccion_Rpas);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    response.Success = false;
                    response.Code = "400";
                    response.Message = "No se puede grabar";
                    response.Validations = new List<string>() { result["message"].ToString() };
                    return response;
                }

                var o_Genm_Transaccion_Rpas_Wcf = new T_GENM_TRANSACCION_RPAS_WCF();
                o_Genm_Transaccion_Rpas_Wcf.ID_TRANSACCION_STD = o_Genm_Transaccion_Rpas.ID_TRANSACCION_STD;
                o_Genm_Transaccion_Rpas_Wcf.TOKEN = result["XID_TRANSACCION_RPAS"].ToString();

                response.Success = true;
                response.Code = "200";
                response.Message = result["message"].ToString();
                response.Data = o_Genm_Transaccion_Rpas_Wcf;
                return response;
            }
            catch (Exception ex)
            {
                _logger.Error("No se puede grabar", ex);

                WebOperationContext.Current.OutgoingResponse.StatusCode = HttpStatusCode.InternalServerError;

                response.Success = false;
                response.Code = "500";
                response.Message = ErrorHelper.GetErrorMessage(ex);
                return response;
            }
        }

        public StatusResponse End_Transaction_Rpas(V_END_TRANSACCION_RPAS_WCF v_End_Transaccion_Rpas_Wcf)
        {
            var response = new StatusResponse();

            try
            {
                var validationResults = ValidatorHelper.Validate(v_End_Transaccion_Rpas_Wcf);

                if (validationResults.Count > 0)
                {
                    response.Success = false;
                    response.Code = "400";
                    response.Message = "No se puede grabar";
                    response.Validations = validationResults.Select(o => o.ErrorMessage).ToList();
                    return response;
                }

                var o_Genm_Transaccion_Rpas = Mapper.Map<T_GENM_TRANSACCION_RPAS>(v_End_Transaccion_Rpas_Wcf);
                o_Genm_Transaccion_Rpas.FEC_ACT = Variables.FechaHoy;

                var result = new T_GENM_TRANSACCION_RPAS_LN().prd_End_Transaccion_Rpas(o_Genm_Transaccion_Rpas);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    response.Success = false;
                    response.Code = "400";
                    response.Message = "No se puede grabar";
                    response.Validations = new List<string>() { result["message"].ToString() };
                    return response;
                }

                var o_Genm_Registro_Rpas = new T_GENM_REGISTRO_RPAS();
                o_Genm_Registro_Rpas.XID_REGISTRO_RPAS = result["XID_REGISTRO_RPAS"].ToString();
                o_Genm_Registro_Rpas.NUMERO_REGISTRO = result["NUMERO_REGISTRO"].ToString();
                o_Genm_Registro_Rpas.CORREO = result["CORREO"].ToString();

                #region REPORTE
                BEReporte beReporte = new BEReporte();

                beReporte.NOMBRE_REPORTE = "Licencias/RptTarjetaRegistroRpas.rdl";

                List<BEParameter> lBeParameter = new List<BEParameter>();
                lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_REGISTRO_RPAS", Str_Value = CShrapEncryption.DecryptString(o_Genm_Registro_Rpas.XID_REGISTRO_RPAS, ConfigurationManager.AppSettings["EncryptedText"]) });
                lBeParameter.Add(new BEParameter() { str_Nombre = "IN_NUMERO_REGISTRO", Str_Value = CShrapEncryption.EncryptString(o_Genm_Registro_Rpas.NUMERO_REGISTRO, ConfigurationManager.AppSettings["EncryptedText"]) });

                beReporte.REPORTE = ReportingServiceHelper.DownloadReport(beReporte.NOMBRE_REPORTE, lBeParameter);
                #endregion

                #region CORREO
                StringBuilder MailBody = new StringBuilder();

                MailBody.Append("<p>Estimado, buen día,</p>");
                MailBody.Append("<p>Dirijo el presente correo a fin de hacer llegar el documento de \"Registro de RPAS: Nº " + o_Genm_Registro_Rpas.NUMERO_REGISTRO + "\", la cual contiene la siguiente información técnica del equipo registrado en nuestra base de datos, que se adjunta.</p>");
                MailBody.Append("El presente registro ha sido otorgado en base a la Norma Técnica Complementaria NTC: 001-2015 “Requisitos para las Operaciones de Sistemas de Aeronaves Pilotadas a Distancia”, debiendo su representada cumplir con lo establecido en el “punto 8 literal c” de la referida NTC, para realizar operaciones (usos) diferentes a la práctica Aero deportiva o recreativa.");

                CCorreo mail = new CCorreo();
                mail.EnviarArchivoAdjunto(o_Genm_Registro_Rpas.CORREO, "", "CERTIFICADO DE REGISTRO DE RPAS", MailBody, "CERTIFICADO DE REGISTRO DE RPAS.pdf", "", "", beReporte.REPORTE);
                #endregion

                response.Success = true;
                response.Code = "200";
                response.Message = result["message"].ToString();
                return response;
            }
            catch (Exception ex)
            {
                _logger.Error("No se puede grabar", ex);

                WebOperationContext.Current.OutgoingResponse.StatusCode = HttpStatusCode.InternalServerError;

                response.Success = false;
                response.Code = "500";
                response.Message = ErrorHelper.GetErrorMessage(ex);
                return response;
            }
        }

        public StatusResponse Ping()
        {
            var response = new StatusResponse();
            response.Success = true;
            response.Code = "200";
            response.Message = "Ping";
            return response;
        }
    }
}
