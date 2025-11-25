using AutoMapper;
using Entidades;
using LogicaNegocios;
using PDGAC_IntegradoWCF.Interfaces;
using PDGAC_IntegradoWCF.Filters;
using PDGAC_IntegradoWCF.Models;
using PDGAC_IntegradoWCF.Utils;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.ServiceModel.Web;
using System.Xml.Linq;
using Entidades.Helpers;
using System.IO;
using UtilFactoria;
using System.Data;
using UtilesWeb;
using PDGAC_IntegradoWCF.DTO;
using System.Net;

namespace PDGAC_IntegradoWCF
{
    [AutomapServiceBehavior] 
    public class PermisoVuelo : IPermisoVuelo
    {
        public PermisoVuelo()
        {
            HttpContext.Current.Session["AuthAccount"] = new T_GENM_USUARIO()
            {
                AuthKey = ConfigurationManager.AppSettings["EncryptedText"].ToString()
            };
        }

        [Authorization]
        public List<T_GENM_PAIS_WCF> Prd_Obtener_Lista_Pais()
        {            
            var Resultado = new T_GENM_PAIS_LN().Prd_Obtener_Lista_Pais_WCF();
            return Mapper.Map<List<T_GENM_PAIS_WCF>>(Resultado);           
        }

        [Authorization]
        public List<T_MAE_NACIONALIDAD_WCF> Prd_Obtener_Lista_Nacionalidad()
        {
            var Resultado = new T_MAE_NACIONALIDAD_LN().Prd_Obtener_Lista_Nacionalidad_WCF();
            return Mapper.Map<List<T_MAE_NACIONALIDAD_WCF>>(Resultado);
        }

        [Authorization]
        public List<T_MAE_TIPO_LICENCIA_WCF> Prd_Obtener_Lista_Tipo_Licencia()
        {
            var Resultado = new T_MAE_TIPO_LICENCIA_LN().Prd_Obtener_Lista_Tipo_Licencia_WCF();

            return Mapper.Map<List<T_MAE_TIPO_LICENCIA_WCF>>(Resultado);
        }

        [Authorization]
        public List<T_MAE_TIPO_FUNCION_WCF> Prd_Obtener_Lista_Tipo_Tripulante()
        {
            var Resultado = new T_MAE_TIPO_FUNCION_LN().Prd_Obtener_Lista_Tipo_Tripulante_WCF();
            return Mapper.Map<List<T_MAE_TIPO_FUNCION_WCF>>(Resultado);
        }

        [Authorization]
        public List<T_MAE_AERODROMO_WCF> Prd_Obtener_Lista_Designador_OACI(string tipoBusqueda)
        {
            #region BADREQUEST
            var response = new StatusResponse();

            var v_Pv_Get_Aerodromo_Wcf = new V_PV_GET_AERODROMO_WCF()
            {
                TIPO_BUSQUEDA = tipoBusqueda
            };

            var validationResults = ValidatorHelper.Validate(v_Pv_Get_Aerodromo_Wcf);

            if (validationResults.Count > 0)
            {
                response.Success = false;
                response.Code = "400";
                response.Message = "Solicitud incorrecta";
                response.Validations = validationResults.Select(o => o.ErrorMessage).ToList();

                throw new WebFaultException<StatusResponse>(response, HttpStatusCode.BadRequest);
            }
            #endregion

            var Resultado = new T_MAE_AERODROMO_LN().Prd_Obtener_Lista_Designador_OACI_WCF(tipoBusqueda);
            return Mapper.Map<List<T_MAE_AERODROMO_WCF>>(Resultado);
        }

        [Authorization]
        public List<T_MAE_PV_TIPO_AMBITO_WCF> Prd_Obtener_Lista_Ambito()
        {
            var Resultado = new T_MAE_PV_TIPO_AMBITO_LN().Prd_Lista_Tipo_Ambito("");
            return Mapper.Map<List<T_MAE_PV_TIPO_AMBITO_WCF>>(Resultado);
        }

        [Authorization]
        public List<T_GEND_PV_MOT_VUE_X_PER_AMB_WCF> Prd_Obtener_Motivo_Permiso(string idPvPermisoAmbito)
        {
            #region BADREQUEST
            var response = new StatusResponse();

            var v_Pv_Get_Mot_Vue_X_Per_Amb_Wcf = new V_PV_GET_MOT_VUE_X_PER_AMB_WCF()
            {
                XID_PV_PERMISO_AMBITO = idPvPermisoAmbito
            };

            var validationResults = ValidatorHelper.Validate(v_Pv_Get_Mot_Vue_X_Per_Amb_Wcf);

            if (validationResults.Count > 0)
            {
                response.Success = false;
                response.Code = "400";
                response.Message = "Solicitud incorrecta";
                response.Validations = validationResults.Select(o => o.ErrorMessage).ToList();

                throw new WebFaultException<StatusResponse>(response, HttpStatusCode.BadRequest);
            }
            #endregion

            var Resultado = new T_GEND_PV_MOT_VUE_X_PER_AMB_LN().Prd_Obtener_Motivo_Permiso_WCF(idPvPermisoAmbito);
            return Mapper.Map<List<T_GEND_PV_MOT_VUE_X_PER_AMB_WCF>>(Resultado);
        }

        [Authorization]
        public List<T_MAE_MODELO_TIPO_AERONAVE_PA_WCF> Prd_Obtener_Info_Tipo_Aeronave(string usuarioSIIDGAC, string idioma)
        {
            #region BADREQUEST
            var response = new StatusResponse();

            var v_Pv_Get_Usuario_Prevalidacion_Wcf = new V_PV_GET_USUARIO_PREVALIDACION_WCF()
            {
                USUARIO_SIIDGAC = usuarioSIIDGAC,
                IDIOMA = idioma.ToUpper()
            };

            var validationResults = ValidatorHelper.Validate(v_Pv_Get_Usuario_Prevalidacion_Wcf);

            if (validationResults.Count > 0)
            {
                response.Success = false;
                response.Code = "400";
                response.Message = "Solicitud incorrecta";
                response.Validations = validationResults.Select(o => o.ErrorMessage).ToList();

                throw new WebFaultException<StatusResponse>(response, HttpStatusCode.BadRequest);
            }
            #endregion

            var Resultado = new T_MAE_MODELO_TIPO_AERONAVE_PA_LN().Prd_Obtener_Info_Tipo_Aeronave(usuarioSIIDGAC, idioma.ToUpper());
            return Mapper.Map<List<T_MAE_MODELO_TIPO_AERONAVE_PA_WCF>>(Resultado);
        }

        [Authorization]
        public List<T_GENM_PV_PREVALIDAR_AERONAVE_WCF> Prd_Obtener_Info_Lista_Aeronave(string idModeloTipoAeronavePa, string usuarioSIIDGAC, string fechaPermisoInicio, string fechaPermisoFin)
        {

            #region BADREQUEST
            var response = new StatusResponse();

            var v_Pv_Get_Lista_Matricula_Wcf = new V_PV_GET_LISTA_MATRICULA_WCF()
            {
                XID_MODELO_TIPO_AERONAVE_PA = idModeloTipoAeronavePa,
                USUARIO_SIIDGAC = usuarioSIIDGAC,
                FECHA_PERMISO_INICIO = fechaPermisoInicio,
                FECHA_PERMISO_FIN = fechaPermisoFin
            };

            var validationResults = ValidatorHelper.Validate(v_Pv_Get_Lista_Matricula_Wcf);

            if (validationResults.Count > 0)
            {
                response.Success = false;
                response.Code = "400";
                response.Message = "Solicitud incorrecta";
                response.Validations = validationResults.Select(o => o.ErrorMessage).ToList();

                throw new WebFaultException<StatusResponse>(response, HttpStatusCode.BadRequest);
            }
            #endregion

            var o_GENM_PV_PREVALIDAR_AERONAVE = new T_GENM_PV_PREVALIDAR_AERONAVE_LN().Prd_Obtener_Info_Lista_Aeronave(idModeloTipoAeronavePa, usuarioSIIDGAC, fechaPermisoInicio, fechaPermisoFin);

            return Mapper.Map<List<T_GENM_PV_PREVALIDAR_AERONAVE_WCF>>(o_GENM_PV_PREVALIDAR_AERONAVE);
        }

        [Authorization]
        public T_GENM_PV_PREVALIDAR_AERONAVE_WCF Prd_Obtener_Info_Aeronave(string matricula, string usuarioSIIDGAC, string fechaPermisoInicio, string fechaPermisoFin)
        {

            #region BADREQUEST
            var response = new StatusResponse();

            var v_Pv_Get_Matricula_Wcf = new V_PV_GET_MATRICULA_WCF()
            {
                MATRICULA = matricula,
                USUARIO_SIIDGAC = usuarioSIIDGAC,
                FECHA_PERMISO_INICIO = fechaPermisoInicio,
                FECHA_PERMISO_FIN = fechaPermisoFin
            };

            var validationResults = ValidatorHelper.Validate(v_Pv_Get_Matricula_Wcf);

            if (validationResults.Count > 0)
            {
                response.Success = false;
                response.Code = "400";
                response.Message = "Solicitud incorrecta";
                response.Validations = validationResults.Select(o => o.ErrorMessage).ToList();

                throw new WebFaultException<StatusResponse>(response, HttpStatusCode.BadRequest);
            }
            #endregion

            var o_GENM_PV_PREVALIDAR_AERONAVE = new T_GENM_PV_PREVALIDAR_AERONAVE_LN().Prd_Obtener_Info_Aeronave(matricula, usuarioSIIDGAC, fechaPermisoInicio, fechaPermisoFin);

            return Mapper.Map<T_GENM_PV_PREVALIDAR_AERONAVE_WCF>(o_GENM_PV_PREVALIDAR_AERONAVE);
        }

        [Authorization]
        public List<T_MAE_TIPO_LICENCIA_WCF> Prd_Obtener_Info_Tipo_Licencia(string usuarioSIIDGAC, string idioma)
        {
            #region BADREQUEST
            var response = new StatusResponse();

            var v_Pv_Get_Usuario_Prevalidacion_Wcf = new V_PV_GET_USUARIO_PREVALIDACION_WCF()
            {
                USUARIO_SIIDGAC = usuarioSIIDGAC,
                IDIOMA = idioma.ToUpper()
            };

            var validationResults = ValidatorHelper.Validate(v_Pv_Get_Usuario_Prevalidacion_Wcf);

            if (validationResults.Count > 0)
            {
                response.Success = false;
                response.Code = "400";
                response.Message = "Solicitud incorrecta";
                response.Validations = validationResults.Select(o => o.ErrorMessage).ToList();

                throw new WebFaultException<StatusResponse>(response, HttpStatusCode.BadRequest);
            }
            #endregion

            var Resultado = new T_MAE_TIPO_LICENCIA_LN().Prd_Obtener_Info_Tipo_Licencia(usuarioSIIDGAC, idioma.ToUpper());
            return Mapper.Map<List<T_MAE_TIPO_LICENCIA_WCF>>(Resultado);
        }

        [Authorization]
        public List<T_GENM_PV_PREVALIDAR_TRIPU_WCF> Prd_Obtener_Info_Lista_Tripulante(string idTipoLicencia, string usuarioSIIDGAC, string fechaPermisoInicio, string fechaPermisoFin)
        {

            #region BADREQUEST
            var response = new StatusResponse();

            var v_Pv_Get_Lista_Tripulante_Wcf = new V_PV_GET_LISTA_TRIPULANTE_WCF()
            {
                XID_TIPO_LICENCIA = idTipoLicencia,
                USUARIO_SIIDGAC = usuarioSIIDGAC,
                FECHA_PERMISO_INICIO = fechaPermisoInicio,
                FECHA_PERMISO_FIN = fechaPermisoFin
            };

            var validationResults = ValidatorHelper.Validate(v_Pv_Get_Lista_Tripulante_Wcf);

            if (validationResults.Count > 0)
            {
                response.Success = false;
                response.Code = "400";
                response.Message = "Solicitud incorrecta";
                response.Validations = validationResults.Select(o => o.ErrorMessage).ToList();

                throw new WebFaultException<StatusResponse>(response, HttpStatusCode.BadRequest);
            }
            #endregion

            var o_GENM_PV_PREVALIDAR_TRIPU = new T_GENM_PV_PREVALIDAR_TRIPU_LN().Prd_Obtener_Info_Lista_Tripulante(idTipoLicencia, usuarioSIIDGAC, fechaPermisoInicio, fechaPermisoFin);

            return Mapper.Map<List<T_GENM_PV_PREVALIDAR_TRIPU_WCF>>(o_GENM_PV_PREVALIDAR_TRIPU);
        }

        [Authorization]
        public T_GENM_PV_PREVALIDAR_TRIPU_WCF Prd_Obtener_Info_Tripulante_Por_Numero_Licencia(string idPaisEmision, string idTipoLicencia, string numeroLicencia, string usuarioSIIDGAC, string fechaPermisoInicio, string fechaPermisoFin)
        {

            #region BADREQUEST
            var response = new StatusResponse();

            var v_Pv_Get_Tripulante_Por_Numero_Licencia_Wcf = new V_PV_GET_TRIPULANTE_NUMERO_LICENCIA_WCF()
            {
                XID_PAIS_EMISION = idPaisEmision,
                XID_TIPO_LICENCIA = idTipoLicencia,
                NUMERO_LICENCIA = numeroLicencia,
                USUARIO_SIIDGAC = usuarioSIIDGAC,
                FECHA_PERMISO_INICIO = fechaPermisoInicio,
                FECHA_PERMISO_FIN = fechaPermisoFin
            };

            var validationResults = ValidatorHelper.Validate(v_Pv_Get_Tripulante_Por_Numero_Licencia_Wcf);

            if (validationResults.Count > 0)
            {
                response.Success = false;
                response.Code = "400";
                response.Message = "Solicitud incorrecta";
                response.Validations = validationResults.Select(o => o.ErrorMessage).ToList();

                throw new WebFaultException<StatusResponse>(response, HttpStatusCode.BadRequest);
            }
            #endregion

            var o_GENM_PV_PREVALIDAR_TRIPU = new T_GENM_PV_PREVALIDAR_TRIPU_LN().Prd_Obtener_Info_Tripulante_Por_Numero_Licencia(idPaisEmision, idTipoLicencia, numeroLicencia, usuarioSIIDGAC, fechaPermisoInicio, fechaPermisoFin);

            return Mapper.Map<T_GENM_PV_PREVALIDAR_TRIPU_WCF>(o_GENM_PV_PREVALIDAR_TRIPU);
        }

        [Authorization]
        public T_GENM_PV_PREVALIDAR_TRIPU_WCF Prd_Obtener_Info_Tripulante_Por_Nombre(string nombre, string apellidoPaterno, string apellidoMaterno, string usuarioSIIDGAC, string fechaPermisoInicio, string fechaPermisoFin)
        {

            #region BADREQUEST
            var response = new StatusResponse();

            var v_Pv_Get_Tripulante_Por_Nombre_Wcf = new V_PV_GET_TRIPULANTE_NOMBRE_WCF()
            {
                NOMBRE = nombre,
                APELLIDO_PATERNO = apellidoPaterno,
                APELLIDO_MATERNO = apellidoMaterno,
                USUARIO_SIIDGAC = usuarioSIIDGAC,
                FECHA_PERMISO_INICIO = fechaPermisoInicio,
                FECHA_PERMISO_FIN = fechaPermisoFin
            };

            var validationResults = ValidatorHelper.Validate(v_Pv_Get_Tripulante_Por_Nombre_Wcf);

            if (validationResults.Count > 0)
            {
                response.Success = false;
                response.Code = "400";
                response.Message = "Solicitud incorrecta";
                response.Validations = validationResults.Select(o => o.ErrorMessage).ToList();

                throw new WebFaultException<StatusResponse>(response, HttpStatusCode.BadRequest);
            }
            #endregion

            var o_GENM_PV_PREVALIDAR_TRIPU = new T_GENM_PV_PREVALIDAR_TRIPU_LN().Prd_Obtener_Info_Tripulante_Por_Nombre(nombre, apellidoPaterno, apellidoMaterno, usuarioSIIDGAC, fechaPermisoInicio, fechaPermisoFin);

            return Mapper.Map<T_GENM_PV_PREVALIDAR_TRIPU_WCF>(o_GENM_PV_PREVALIDAR_TRIPU);
        }

        [Authorization]
        public T_GENM_PERSONAL_AERONAUTICO_WCF Prd_Obtener_Info_Licencia_Personal_Aeronautico(string tipoDocumento, string nroLicencia)
        {
            if (tipoDocumento == null)
                throw new ArgumentNullException("tipoDocumento");
            if (nroLicencia == null)
                throw new ArgumentNullException("nroLicencia");

            var Resultado = new T_GENM_PERSONAL_AERONAUTICO_LN().Prd_MSelect_PersonalAeronautico(2, tipoDocumento, nroLicencia);

            if (Resultado == null)
                return null;
            else
                return Mapper.Map<T_GENM_PERSONAL_AERONAUTICO_WCF>(Resultado);
        }

        [Authorization]
        public T_GENM_RESPUESTA_WCF Prd_Insertar_PV(T_GENM_PV_SOLICITUD_PERMISO_VUELO_WCF PVI)
        {
            #region BADREQUEST
            var response = new StatusResponse();

            List<DTO.InformacionVuelo> v_listaInfoVuelo = new List<DTO.InformacionVuelo>();
            List<DTO.Aeronave> v_listaAeronave = new List<DTO.Aeronave>();
            List<DTO.Tripulacion> v_listaTripulacion = new List<DTO.Tripulacion>();


            if (PVI.metaData.seccion2.listaInfoVuelo != null && PVI.metaData.seccion2.listaInfoVuelo.Count > 0)
            {
                foreach (var infoVuelo in PVI.metaData.seccion2.listaInfoVuelo)
                {
                    var nuevoInfoVuelo = new DTO.InformacionVuelo
                    {
                        origen = infoVuelo.origen,
                        destino = infoVuelo.destino,
                        rutaPlanificada = infoVuelo.rutaPlanificada,
                        fechaEntrada = infoVuelo.fechaEntrada,
                        fechaSalida = infoVuelo.fechaSalida
                    };

                    v_listaInfoVuelo.Add(nuevoInfoVuelo);
                }
            }
           
            if (PVI.metaData.seccion3.listaAeronave != null && PVI.metaData.seccion3.listaAeronave.Count > 0)
            {
                foreach (var aeronave in PVI.metaData.seccion3.listaAeronave)
                {
                    var nuevaAeronave = new DTO.Aeronave
                    {
                        idPvPrevalidarAeronave = aeronave.idPvPrevalidarAeronave,
                        idModeloTipoAeronavePa = aeronave.idModeloTipoAeronavePa,
                        tipoAeronave = aeronave.tipoAeronave,
                        matricula = aeronave.matricula,
                        pesoBasicoVacio = aeronave.pesoBasicoVacio,
                        callSign = aeronave.callSign,
                        numeroVuelo = aeronave.numeroVuelo,
                        fechaVencimiento = aeronave.fechaVencimiento
                    };

                    v_listaAeronave.Add(nuevaAeronave);
                }
            }        

            if (PVI.metaData.seccion4.listaTripulacion != null && PVI.metaData.seccion4.listaTripulacion.Count > 0)
            {
                foreach (var tripulacion in PVI.metaData.seccion4.listaTripulacion)
                {
                    var nuevaTripulacion = new DTO.Tripulacion
                    {
                        idPvPrevalidarTripu = tripulacion.idPvPrevalidarTripu,
                        paisEmision = tripulacion.paisEmision,
                        idPaisEmision = tripulacion.idPaisEmision,
                        idTipoLicencia = tripulacion.idTipoLicencia,
                        tipoLicenciaEsp = tripulacion.tipoLicenciaEsp,
                        tipoLicenciaEng = tripulacion.tipoLicenciaEng,
                        numeroLicencia = tripulacion.numeroLicencia,
                        nombre = tripulacion.nombre,
                        apellidoPaterno = tripulacion.apellidoPaterno,
                        apellidoMaterno = tripulacion.apellidoMaterno,
                        fechaVencimiento = tripulacion.fechaVencimiento
                    };

                    v_listaTripulacion.Add(nuevaTripulacion);
                }
            }

            var v_Pv_Save_Solicitud_Permiso_Vuelo_Int_WCF = new V_PV_SAVE_SOLICITUD_PERMISO_VUELO_WCF()
            {
                numeroExpediente = PVI.numeroExpediente,
                fechaEnviado = PVI.fechaEnviado,
                metaData = new DTO.MetaData()
                {
                    seccion1 = new DTO.Seccion1()
                    {
                        codigoProcedimientoTupa = PVI.metaData.seccion1.codigoProcedimientoTupa,
                        descProcedimientoTupa = PVI.metaData.seccion1.descProcedimientoTupa,
                        codigoFormulario = PVI.metaData.seccion1.codigoFormulario,
                        tipoSolicitud = new DTO.TipoSolicitud()
                        {
                            esActualizacion = PVI.metaData.seccion1.tipoSolicitud.esActualizacion,
                            permisoVuelo = PVI.metaData.seccion1.tipoSolicitud.permisoVuelo
                        },
                        datosOperador = new DTO.DatosOperador() 
                        { 
                            nombreORazonSocial = PVI.metaData.seccion1.datosOperador.nombreORazonSocial,
                            idPais = PVI.metaData.seccion1.datosOperador.idPais,
                            pais = PVI.metaData.seccion1.datosOperador.pais,                           
                            domicilioLegal = PVI.metaData.seccion1.datosOperador.domicilioLegal,
                            telefono = PVI.metaData.seccion1.datosOperador.telefono,
                            email = PVI.metaData.seccion1.datosOperador.email,
                            usuarioSiidgac = PVI.metaData.seccion1.datosOperador.usuarioSiidgac
                        },
                        datosSolicitante = new DTO.DatosSolicitante() 
                        {
                            nombreORazonSocial = PVI.metaData.seccion1.datosSolicitante.nombreORazonSocial,
                            fbo = PVI.metaData.seccion1.datosSolicitante.fbo,
                            cargo = PVI.metaData.seccion1.datosSolicitante.cargo,
                            telefono = PVI.metaData.seccion1.datosSolicitante.telefono,
                            email = PVI.metaData.seccion1.datosSolicitante.email,
                            notificar = PVI.metaData.seccion1.datosSolicitante.notificar
                        },
                        facturarA = new DTO.FacturarA() 
                        {
                            nombreORazonSocial = PVI.metaData.seccion1.facturarA.nombreORazonSocial,
                            domicilioLegal = PVI.metaData.seccion1.facturarA.domicilioLegal,
                            telefono = PVI.metaData.seccion1.facturarA.telefono,
                            email = PVI.metaData.seccion1.facturarA.email
                        },
                        datosSolicitud = new DTO.DatosSolicitud() 
                        {
                            idTipoAmbito = PVI.metaData.seccion1.datosSolicitud.idTipoAmbito,
                            idTipoAutorizacion = PVI.metaData.seccion1.datosSolicitud.idTipoAutorizacion,
                            idPvPermisoAmbito = PVI.metaData.seccion1.datosSolicitud.idPvPermisoAmbito,
                            idPvMotivoVueloPorPermisoAmbito = PVI.metaData.seccion1.datosSolicitud.idPvMotivoVueloPorPermisoAmbito,
                            motivoVuelo = PVI.metaData.seccion1.datosSolicitud.motivoVuelo,
                            fechaPermisoInicio = PVI.metaData.seccion1.datosSolicitud.fechaPermisoInicio,
                            fechaPermisoFin = PVI.metaData.seccion1.datosSolicitud.fechaPermisoFin,
                            cantidadDiasOperacion = PVI.metaData.seccion1.datosSolicitud.cantidadDiasOperacion,
                            numeroPasajero = PVI.metaData.seccion1.datosSolicitud.numeroPasajero,
                            adelantoDemora = PVI.metaData.seccion1.datosSolicitud.adelantoDemora
                        }
                    },
                    seccion2 = new DTO.Seccion2()
                    {
                        listaInfoVuelo = v_listaInfoVuelo
                    },
                    seccion3 = new DTO.Seccion3()
                    {
                        flotaAutorizada = PVI.metaData.seccion3.flotaAutorizada,
                        listaAeronave = v_listaAeronave

                    },
                    seccion4 = new DTO.Seccion4()
                    {
                        tripulacionAutorizada = PVI.metaData.seccion4.tripulacionAutorizada,
                        listaTripulacion = v_listaTripulacion

                    },
                    seccion5 = new DTO.Seccion5()
                    {
                        comentarios = PVI.metaData.seccion5.comentarios
                    },
                    seccion6 = new DTO.Seccion6()
                    {
                        declaracion1 = PVI.metaData.seccion6.declaracion1,
                        declaracion2 = PVI.metaData.seccion6.declaracion2
                    }
                },
                nombrePDF = PVI.nombrePDF,
                datosPDF = PVI.datosPDF
            };

            var allValidationResults = new List<string>();
            var validationSolicitudPermisoVueloInt = ValidatorHelper.Validate(v_Pv_Save_Solicitud_Permiso_Vuelo_Int_WCF);
            allValidationResults.AddRange(validationSolicitudPermisoVueloInt.Select(o => o.ErrorMessage));
            
            var validationMetaData = ValidatorHelper.Validate(v_Pv_Save_Solicitud_Permiso_Vuelo_Int_WCF.metaData);
            allValidationResults.AddRange(validationMetaData.Select(o => o.ErrorMessage));
            
            var validationSeccion1 = ValidatorHelper.Validate(v_Pv_Save_Solicitud_Permiso_Vuelo_Int_WCF.metaData.seccion1);
            allValidationResults.AddRange(validationSeccion1.Select(o => o.ErrorMessage));

            var validationDatosOperador = ValidatorHelper.Validate(v_Pv_Save_Solicitud_Permiso_Vuelo_Int_WCF.metaData.seccion1.datosOperador);
            allValidationResults.AddRange(validationDatosOperador.Select(o => o.ErrorMessage));

            var validationDatosSolicitante = ValidatorHelper.Validate(v_Pv_Save_Solicitud_Permiso_Vuelo_Int_WCF.metaData.seccion1.datosSolicitante);
            allValidationResults.AddRange(validationDatosSolicitante.Select(o => o.ErrorMessage));

            var validationFacturarA = ValidatorHelper.Validate(v_Pv_Save_Solicitud_Permiso_Vuelo_Int_WCF.metaData.seccion1.facturarA);
            allValidationResults.AddRange(validationFacturarA.Select(o => o.ErrorMessage));

            var validationDatosSolicitud = ValidatorHelper.Validate(v_Pv_Save_Solicitud_Permiso_Vuelo_Int_WCF.metaData.seccion1.datosSolicitud);
            allValidationResults.AddRange(validationDatosSolicitud.Select(o => o.ErrorMessage));

            var validationTipoSolicitud = ValidatorHelper.Validate(v_Pv_Save_Solicitud_Permiso_Vuelo_Int_WCF.metaData.seccion1.tipoSolicitud);
            allValidationResults.AddRange(validationTipoSolicitud.Select(o => o.ErrorMessage));

            var validationSeccion2 = ValidatorHelper.Validate(v_Pv_Save_Solicitud_Permiso_Vuelo_Int_WCF.metaData.seccion2);
            allValidationResults.AddRange(validationSeccion2.Select(o => o.ErrorMessage));

            var validationListaInfoVuelo = ValidatorHelper.Validate(v_Pv_Save_Solicitud_Permiso_Vuelo_Int_WCF.metaData.seccion2.listaInfoVuelo);
            allValidationResults.AddRange(validationListaInfoVuelo.Select(o => o.ErrorMessage));

            foreach (var item in v_Pv_Save_Solicitud_Permiso_Vuelo_Int_WCF.metaData.seccion2.listaInfoVuelo)
            {
                var validationInfoVuelo = ValidatorHelper.Validate(item);
                allValidationResults.AddRange(validationInfoVuelo.Select(o => o.ErrorMessage));
            }

            var validationSeccion3 = ValidatorHelper.Validate(v_Pv_Save_Solicitud_Permiso_Vuelo_Int_WCF.metaData.seccion3);
            allValidationResults.AddRange(validationSeccion3.Select(o => o.ErrorMessage));

            var validationListaAeronave = ValidatorHelper.Validate(v_Pv_Save_Solicitud_Permiso_Vuelo_Int_WCF.metaData.seccion3.listaAeronave);
            allValidationResults.AddRange(validationListaAeronave.Select(o => o.ErrorMessage));

            foreach (var item in v_Pv_Save_Solicitud_Permiso_Vuelo_Int_WCF.metaData.seccion3.listaAeronave)
            {
                var validationAeronave = ValidatorHelper.Validate(item);
                allValidationResults.AddRange(validationAeronave.Select(o => o.ErrorMessage));
            }

            var validationSeccion4 = ValidatorHelper.Validate(v_Pv_Save_Solicitud_Permiso_Vuelo_Int_WCF.metaData.seccion4);
            allValidationResults.AddRange(validationSeccion4.Select(o => o.ErrorMessage));

            var validationListaTripulacion = ValidatorHelper.Validate(v_Pv_Save_Solicitud_Permiso_Vuelo_Int_WCF.metaData.seccion4.listaTripulacion);
            allValidationResults.AddRange(validationListaTripulacion.Select(o => o.ErrorMessage));

            if (v_Pv_Save_Solicitud_Permiso_Vuelo_Int_WCF.metaData.seccion1.codigoFormulario != "F001-PVI")
            {
                foreach (var item in v_Pv_Save_Solicitud_Permiso_Vuelo_Int_WCF.metaData.seccion4.listaTripulacion)
                {
                    var validationTripulacion = ValidatorHelper.Validate(item);
                    allValidationResults.AddRange(validationTripulacion.Select(o => o.ErrorMessage));
                }
            }

            var validationSeccion5 = ValidatorHelper.Validate(v_Pv_Save_Solicitud_Permiso_Vuelo_Int_WCF.metaData.seccion5);
            allValidationResults.AddRange(validationSeccion5.Select(o => o.ErrorMessage));

            var validationSeccion6 = ValidatorHelper.Validate(v_Pv_Save_Solicitud_Permiso_Vuelo_Int_WCF.metaData.seccion6);            
            allValidationResults.AddRange(validationSeccion6.Select(o => o.ErrorMessage));          
            

            if (allValidationResults.Count > 0)
            {
                response.Success = false;
                response.Code = "400";
                response.Message = "Solicitud incorrecta";
                response.Validations = allValidationResults;
                throw new WebFaultException<StatusResponse>(response, HttpStatusCode.BadRequest);
            }
            #endregion

            T_GENM_PV_SOLICITUD_PERMISO_VUELO o_GENM_SOLICITUD_PERMISO_VUELO = new T_GENM_PV_SOLICITUD_PERMISO_VUELO();
            o_GENM_SOLICITUD_PERMISO_VUELO.numeroExpediente = PVI.numeroExpediente;
            o_GENM_SOLICITUD_PERMISO_VUELO.fechaEnviado = PVI.fechaEnviado;

            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.codigoProcedimientoTupa = PVI.metaData.seccion1.codigoProcedimientoTupa;
            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.descProcedimientoTupa = PVI.metaData.seccion1.descProcedimientoTupa;
            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.codigoFormulario = PVI.metaData.seccion1.codigoFormulario;

            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.tipoSolicitud.esActualizacion = PVI.metaData.seccion1.tipoSolicitud.esActualizacion;
            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.tipoSolicitud.permisoVuelo = PVI.metaData.seccion1.tipoSolicitud.permisoVuelo;

            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosOperador.nombreORazonSocial = PVI.metaData.seccion1.datosOperador.nombreORazonSocial;
            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosOperador.idPais = CShrapEncryption.DecryptString(PVI.metaData.seccion1.datosOperador.idPais, VariablesWeb.AuthKey);
            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosOperador.pais = PVI.metaData.seccion1.datosOperador.pais;
            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosOperador.domicilioLegal = PVI.metaData.seccion1.datosOperador.domicilioLegal;
            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosOperador.telefono = PVI.metaData.seccion1.datosOperador.telefono;
            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosOperador.email = PVI.metaData.seccion1.datosOperador.email;
            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosOperador.usuarioSiidgac = PVI.metaData.seccion1.datosOperador.usuarioSiidgac;

            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitante.nombreORazonSocial = PVI.metaData.seccion1.datosSolicitante.nombreORazonSocial;
            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitante.fbo = PVI.metaData.seccion1.datosSolicitante.fbo;
            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitante.cargo = PVI.metaData.seccion1.datosSolicitante.cargo;
            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitante.telefono = PVI.metaData.seccion1.datosSolicitante.telefono;
            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitante.email = PVI.metaData.seccion1.datosSolicitante.email;
            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitante.notificar = PVI.metaData.seccion1.datosSolicitante.notificar;

            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.facturarA.nombreORazonSocial = PVI.metaData.seccion1.facturarA.nombreORazonSocial;
            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.facturarA.domicilioLegal = PVI.metaData.seccion1.facturarA.domicilioLegal;
            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.facturarA.telefono = PVI.metaData.seccion1.facturarA.telefono;
            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.facturarA.email = PVI.metaData.seccion1.facturarA.email;

            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.idTipoAmbito = CShrapEncryption.DecryptString(PVI.metaData.seccion1.datosSolicitud.idTipoAmbito, VariablesWeb.AuthKey);
            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.idTipoAutorizacion = CShrapEncryption.DecryptString(PVI.metaData.seccion1.datosSolicitud.idTipoAutorizacion, VariablesWeb.AuthKey);
            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.idPvPermisoAmbito = CShrapEncryption.DecryptString(PVI.metaData.seccion1.datosSolicitud.idPvPermisoAmbito, VariablesWeb.AuthKey);
            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.motivoVuelo = PVI.metaData.seccion1.datosSolicitud.motivoVuelo;
            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.idPvMotivoVueloPorPermisoAmbito = CShrapEncryption.DecryptString(PVI.metaData.seccion1.datosSolicitud.idPvMotivoVueloPorPermisoAmbito, VariablesWeb.AuthKey);
            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.fechaPermisoInicio = PVI.metaData.seccion1.datosSolicitud.fechaPermisoInicio;
            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.fechaPermisoFin = PVI.metaData.seccion1.datosSolicitud.fechaPermisoFin;
            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.cantidadDiasOperacion = PVI.metaData.seccion1.datosSolicitud.cantidadDiasOperacion;
            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.numeroPasajero = PVI.metaData.seccion1.datosSolicitud.numeroPasajero;
            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.adelantoDemora = PVI.metaData.seccion1.datosSolicitud.adelantoDemora;


            List<Entidades.InformacionVuelo> listaInfoVuelo = new List<Entidades.InformacionVuelo>();

            if (PVI.metaData.seccion2.listaInfoVuelo != null && PVI.metaData.seccion2.listaInfoVuelo.Count > 0)
            {
                foreach (var infoVuelo in PVI.metaData.seccion2.listaInfoVuelo)
                {
                    var nuevoInfoVuelo = new Entidades.InformacionVuelo
                    {
                        origen = infoVuelo.origen,
                        destino = infoVuelo.destino,
                        rutaPlanificada = infoVuelo.rutaPlanificada,
                        fechaEntrada = infoVuelo.fechaEntrada,
                        fechaSalida = infoVuelo.fechaSalida
                    };

                    listaInfoVuelo.Add(nuevoInfoVuelo);
                }
            }
            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion2.listaInfoVuelo = listaInfoVuelo;

            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion3.flotaAutorizada = PVI.metaData.seccion3.flotaAutorizada;

            List<Entidades.Aeronave> listaAeronave = new List<Entidades.Aeronave>();

            if (PVI.metaData.seccion3.listaAeronave != null && PVI.metaData.seccion3.listaAeronave.Count > 0)
            {
                foreach (var aeronave in PVI.metaData.seccion3.listaAeronave)
                {
                    var nuevaAeronave = new Entidades.Aeronave
                    {
                        idPvPrevalidarAeronave = CShrapEncryption.DecryptString(aeronave.idPvPrevalidarAeronave, VariablesWeb.AuthKey),
                        idModeloTipoAeronavePa = CShrapEncryption.DecryptString(aeronave.idModeloTipoAeronavePa, VariablesWeb.AuthKey),
                        tipoAeronave = aeronave.tipoAeronave,
                        matricula = aeronave.matricula,
                        pesoBasicoVacio = aeronave.pesoBasicoVacio,
                        callSign = aeronave.callSign,
                        numeroVuelo = aeronave.numeroVuelo,
                        fechaVencimiento = aeronave.fechaVencimiento
                    };

                    listaAeronave.Add(nuevaAeronave);
                }
            }

            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion3.listaAeronave = listaAeronave;

            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion4.tripulacionAutorizada = PVI.metaData.seccion4.tripulacionAutorizada;

            List<Entidades.Tripulacion> listaTripulacion = new List<Entidades.Tripulacion>();

            if (PVI.metaData.seccion4.listaTripulacion != null && PVI.metaData.seccion4.listaTripulacion.Count > 0)
            {
                foreach (var tripulacion in PVI.metaData.seccion4.listaTripulacion)
                {
                    var nuevaTripulacion = new Entidades.Tripulacion
                    {
                        idPvPrevalidarTripu = CShrapEncryption.DecryptString(tripulacion.idPvPrevalidarTripu, VariablesWeb.AuthKey),
                        idPaisEmision = CShrapEncryption.DecryptString(tripulacion.idPaisEmision, VariablesWeb.AuthKey),
                        paisEmision = tripulacion.paisEmision,
                        idTipoLicencia = CShrapEncryption.DecryptString(tripulacion.idTipoLicencia, VariablesWeb.AuthKey),
                        tipoLicenciaEsp = tripulacion.tipoLicenciaEsp,
                        tipoLicenciaEng = tripulacion.tipoLicenciaEng,
                        numeroLicencia = tripulacion.numeroLicencia,
                        nombre = tripulacion.nombre,
                        apellidoPaterno = tripulacion.apellidoPaterno,
                        apellidoMaterno = tripulacion.apellidoMaterno,
                        fechaVencimiento = tripulacion.fechaVencimiento
                    };

                    listaTripulacion.Add(nuevaTripulacion);
                }
            }
            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion4.listaTripulacion = listaTripulacion;

            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion5.comentarios = PVI.metaData.seccion5.comentarios;
            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion6.declaracion1 = PVI.metaData.seccion6.declaracion1;
            o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion6.declaracion2 = PVI.metaData.seccion6.declaracion2;
            o_GENM_SOLICITUD_PERMISO_VUELO.nombrePDF = PVI.nombrePDF;
            o_GENM_SOLICITUD_PERMISO_VUELO.datosPDF = Convert.FromBase64String(PVI.datosPDF);

            var xEleInformacionVuelo = new XElement("ROW",
                from emp in o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion2.listaInfoVuelo
                select  new XElement("T_GEND_PV_INFORMACION_VUELO",
                        new XElement("ID_PV_INFORMACION_VUELO", 0),
                        new XElement("ID_PV_SOLICITUD_PERMISO", 0),
                        new XElement("ORIGEN", ((emp.origen == null || DataUtil.NullString(emp.origen).Trim().Equals(string.Empty)) ? "" : emp.origen)),
                        new XElement("DESTINO", ((emp.destino == null || DataUtil.NullString(emp.destino).Trim().Equals(string.Empty)) ? "" : emp.destino)),
                        new XElement("RUTA_PLANIFICADA", ((emp.rutaPlanificada == null || DataUtil.NullString(emp.rutaPlanificada).Trim().Equals(string.Empty)) ? "" : emp.rutaPlanificada)),
                        new XElement("FECHA_ENTRADA", emp.fechaEntrada),
                        new XElement("FECHA_SALIDA", emp.fechaSalida)
                        ));

            var xEleAeronave = new XElement("ROW",
                from emp in o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion3.listaAeronave
                select  new XElement("T_GEND_PV_AERONAVE",
                        new XElement("ID_PV_AERONAVE", 0),
                        new XElement("ID_PV_SOLICITUD_PERMISO", 0),
                        new XElement("ID_PV_PREVALIDAR_AERONAVE", emp.idPvPrevalidarAeronave),
                        new XElement("ID_MODELO_TIPO_AERONAVE_PA", emp.idModeloTipoAeronavePa),
                        new XElement("TIPO_AERONAVE", emp.tipoAeronave),
                        new XElement("MATRICULA", emp.matricula),
                        new XElement("PESO_BASICO_VACIO", emp.pesoBasicoVacio),
                        new XElement("CALLSIGN", emp.callSign),
                        new XElement("NUMERO_VUELO", emp.numeroVuelo),
                        new XElement("FECHA_VENCIMIENTO", emp.fechaVencimiento)
                        ));

            var xEleTripulacion = new XElement("ROW",
                from emp in o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion4.listaTripulacion
                select  new XElement("T_GEND_PV_TRIPULANTE",
                        new XElement("ID_PV_TRIPULANTE", 0),
                        new XElement("ID_PV_SOLICITUD_PERMISO", 0),
                        new XElement("ID_PV_PREVALIDAR_TRIPU", emp.idPvPrevalidarTripu),
                        new XElement("ID_PAIS_EMISION", emp.idPaisEmision),
                        new XElement("PAIS_EMISION", emp.paisEmision),
                        new XElement("ID_TIPO_LICENCIA", emp.idTipoLicencia),
                        new XElement("TIPO_LICENCIA_ESP", emp.tipoLicenciaEsp),
                        new XElement("TIPO_LICENCIA_ENG", emp.tipoLicenciaEng),
                        new XElement("NUMERO_LICENCIA", emp.numeroLicencia),
                        new XElement("NOMBRE_COMPLETO", (emp.nombre + ' ' + emp.apellidoPaterno + ' ' + emp.apellidoMaterno).Trim()),
                        new XElement("FECHA_VENCIMIENTO", emp.fechaVencimiento)
                        ));

            T_GEND_PV_FILE_SOLICITUD_PERM o_GEND_PV_FILE_SOLICITUD_PERM = new T_GEND_PV_FILE_SOLICITUD_PERM();

            try
            {
                string message = "";
                string ruta_adjunto = "";
                var resultadoGuardadoPdfFileServer = SaveArchivoFisico(o_GENM_SOLICITUD_PERMISO_VUELO.nombrePDF, o_GENM_SOLICITUD_PERMISO_VUELO.datosPDF, out message, out ruta_adjunto);         

                switch (o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.codigoFormulario)
                {
                    case "F001-PVI":
                        o_GEND_PV_FILE_SOLICITUD_PERM.NOMBRE_REFERENCIAL = "SOLICITUD DE PERMISO DE SOBREVUELO INTERNACIONAL";
                        break;
                    case "F002-PVI":
                        o_GEND_PV_FILE_SOLICITUD_PERM.NOMBRE_REFERENCIAL = "SOLICITUD DE PERMISO INTERNACIONAL DE ATERRIZAJE/DESPEGUE AVIACION GENERAL";
                        break;
                    case "F003-PVI":
                        o_GEND_PV_FILE_SOLICITUD_PERM.NOMBRE_REFERENCIAL = "SOLICITUD DE PERMISO INTERNACIONAL DE ATERRIZAJE/DESPEGUE AVIACION COMERCIAL";
                        break;
                    default:
                        o_GEND_PV_FILE_SOLICITUD_PERM.NOMBRE_REFERENCIAL = "SOLICITUD DE PERMISO DE VUELO";
                        break;
                }

                if (resultadoGuardadoPdfFileServer)
                {
                    o_GEND_PV_FILE_SOLICITUD_PERM.NOMBRE_FILE = message;
                    o_GEND_PV_FILE_SOLICITUD_PERM.RUTA_FILE = ruta_adjunto;
                }
                else
                {
                    o_GEND_PV_FILE_SOLICITUD_PERM.NOMBRE_FILE = o_GENM_SOLICITUD_PERMISO_VUELO.nombrePDF + ".pdf";
                    o_GEND_PV_FILE_SOLICITUD_PERM.PDF_CONTINGENCIA = o_GENM_SOLICITUD_PERMISO_VUELO.datosPDF;
                }

                var resultadoSolicitud = new T_GENM_PV_SOLICITUD_PERMISO_LN().Prd_Insertar_PV_WCF(o_GENM_SOLICITUD_PERMISO_VUELO, o_GEND_PV_FILE_SOLICITUD_PERM, xEleInformacionVuelo, xEleAeronave, xEleTripulacion);

                if (!Convert.ToBoolean(resultadoSolicitud["flag"]))
                    DeleteArchivoFisico(o_GEND_PV_FILE_SOLICITUD_PERM.RUTA_FILE);

                return new T_GENM_RESPUESTA_WCF
                {
                    FLAG = Convert.ToInt16(resultadoSolicitud["flag"]).ToString(),
                    MENSAJE = resultadoSolicitud["message"].ToString()
                };
            }
            catch (Exception ex)
            {
                DeleteArchivoFisico(o_GEND_PV_FILE_SOLICITUD_PERM.RUTA_FILE);

                return new T_GENM_RESPUESTA_WCF
                {
                    FLAG = "0",
                    MENSAJE = ex.Message
                };
            }

        }
        
        public bool SaveArchivoFisico(string nombrePDF, byte[] pdfBytes, out string message, out string ruta_adjunto)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta_Adjunto = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaFilePermisoVueloAutInt"];

                string Ruta_Documento = @"\\" + server + @"\" + carpeta_Adjunto;

                string NombreArchivopdf = nombrePDF + ".pdf";

                if (!System.IO.Directory.Exists(Ruta_Documento))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento);
                }

                Ruta_Documento = Ruta_Documento + @"\" + NombreArchivopdf;

                if (!System.IO.File.Exists(Ruta_Documento))
                {
                    File.WriteAllBytes(Ruta_Documento, pdfBytes);
                }
                else
                {
                    message = "";
                    ruta_adjunto = "";
                    return false;
                }

                message = NombreArchivopdf;
                ruta_adjunto = Ruta_Documento;
                return true;
            }
            catch (Exception ex)
            {
                message = "";
                ruta_adjunto = "";
            }
            return false;
        }

        public bool DeleteArchivoFisico(string fileName)
        {
            try
            {
                System.IO.File.Delete(fileName);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }


        [Authorization]
        public T_GENM_PV_SOLICITUD_PERMISO_VUELO_WCF Prd_Obtener_PV(string permisoVuelo, string usuarioSIIDGAC)
        {
            #region BADREQUEST
            var response = new StatusResponse();

            var v_Pv_Get_Permiso_Vuelo_Wcf = new V_PV_GET_PERMISO_VUELO_WCF()
            {
                PERMISO_VUELO = permisoVuelo.ToUpper(),
                USUARIO_SIIDGAC = usuarioSIIDGAC               
            };

            var validationResults = ValidatorHelper.Validate(v_Pv_Get_Permiso_Vuelo_Wcf);

            if (validationResults.Count > 0)
            {
                response.Success = false;
                response.Code = "400";
                response.Message = "Solicitud incorrecta";
                response.Validations = validationResults.Select(o => o.ErrorMessage).ToList();

                throw new WebFaultException<StatusResponse>(response, HttpStatusCode.BadRequest);
            }
            #endregion
            
            var Resultado = new T_GENM_PV_SOLICITUD_PERMISO_LN().Prd_Obtener_PV_WCF(permisoVuelo, usuarioSIIDGAC);

            if (Resultado == null)
            {
                return null;
            }
            else
            {
                T_GENM_PV_SOLICITUD_PERMISO_VUELO_WCF o_GENM_SOLICITUD_PERMISO_VUELO = new T_GENM_PV_SOLICITUD_PERMISO_VUELO_WCF();
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData = new Models.MetaData();
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1 = new Models.Seccion1();
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.tipoSolicitud = new Models.TipoSolicitud();
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitante = new Models.DatosSolicitante();
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosOperador = new Models.DatosOperador();
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.facturarA = new Models.FacturarA();
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud = new Models.DatosSolicitud();
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion2 = new Models.Seccion2();
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion3 = new Models.Seccion3();
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion4 = new Models.Seccion4();
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion5 = new Models.Seccion5();
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion6 = new Models.Seccion6();

                o_GENM_SOLICITUD_PERMISO_VUELO.OUT_FLG_RESULT = Resultado.OUT_FLG_RESULT;
                o_GENM_SOLICITUD_PERMISO_VUELO.OUT_MESSAGE = Resultado.OUT_MESSAGE;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.codigoProcedimientoTupa = Resultado.metaData.seccion1.codigoProcedimientoTupa;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.descProcedimientoTupa = Resultado.metaData.seccion1.descProcedimientoTupa;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.codigoFormulario = Resultado.metaData.seccion1.codigoFormulario;

                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.tipoSolicitud.esActualizacion = Resultado.metaData.seccion1.tipoSolicitud.esActualizacion;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.tipoSolicitud.permisoVuelo = Resultado.metaData.seccion1.tipoSolicitud.permisoVuelo;

                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosOperador.nombreORazonSocial = Resultado.metaData.seccion1.datosOperador.nombreORazonSocial;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosOperador.pais = Resultado.metaData.seccion1.datosOperador.pais;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosOperador.idPais = Resultado.metaData.seccion1.datosOperador.idPais;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosOperador.domicilioLegal = Resultado.metaData.seccion1.datosOperador.domicilioLegal;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosOperador.telefono = Resultado.metaData.seccion1.datosOperador.telefono;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosOperador.email = Resultado.metaData.seccion1.datosOperador.email;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosOperador.usuarioSiidgac = Resultado.metaData.seccion1.datosOperador.usuarioSiidgac;

                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitante.nombreORazonSocial = Resultado.metaData.seccion1.datosSolicitante.nombreORazonSocial;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitante.fbo = Resultado.metaData.seccion1.datosSolicitante.fbo;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitante.cargo = Resultado.metaData.seccion1.datosSolicitante.cargo;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitante.telefono = Resultado.metaData.seccion1.datosSolicitante.telefono;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitante.email = Resultado.metaData.seccion1.datosSolicitante.email;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitante.notificar = Resultado.metaData.seccion1.datosSolicitante.notificar;

                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.facturarA.nombreORazonSocial = Resultado.metaData.seccion1.facturarA.nombreORazonSocial;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.facturarA.domicilioLegal = Resultado.metaData.seccion1.facturarA.domicilioLegal;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.facturarA.telefono = Resultado.metaData.seccion1.facturarA.telefono;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.facturarA.email = Resultado.metaData.seccion1.facturarA.email;

                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.idTipoAmbito = Resultado.metaData.seccion1.datosSolicitud.idTipoAmbito;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.idTipoAutorizacion = Resultado.metaData.seccion1.datosSolicitud.idTipoAutorizacion;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.idPvPermisoAmbito = Resultado.metaData.seccion1.datosSolicitud.idPvPermisoAmbito;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.motivoVuelo = Resultado.metaData.seccion1.datosSolicitud.motivoVuelo;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.idPvMotivoVueloPorPermisoAmbito = Resultado.metaData.seccion1.datosSolicitud.idPvMotivoVueloPorPermisoAmbito;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.fechaPermisoInicio = Resultado.metaData.seccion1.datosSolicitud.fechaPermisoInicio;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.fechaPermisoFin = Resultado.metaData.seccion1.datosSolicitud.fechaPermisoFin;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.cantidadDiasOperacion = Resultado.metaData.seccion1.datosSolicitud.cantidadDiasOperacion;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.numeroPasajero = Resultado.metaData.seccion1.datosSolicitud.numeroPasajero;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.adelantoDemora = Resultado.metaData.seccion1.datosSolicitud.adelantoDemora;

                List<Models.InformacionVuelo> listaInfoVuelo = new List<Models.InformacionVuelo>();

                if (Resultado.metaData.seccion2.listaInfoVuelo != null && Resultado.metaData.seccion2.listaInfoVuelo.Count > 0)
                {
                    foreach (var infoVuelo in Resultado.metaData.seccion2.listaInfoVuelo)
                    {
                        var nuevoInfoVuelo = new Models.InformacionVuelo
                        {
                            origen = infoVuelo.origen,
                            destino = infoVuelo.destino,
                            rutaPlanificada = infoVuelo.rutaPlanificada,
                            fechaEntrada = infoVuelo.fechaEntrada,
                            fechaSalida = infoVuelo.fechaSalida
                        };

                        listaInfoVuelo.Add(nuevoInfoVuelo);
                    }
                }

                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion2.listaInfoVuelo = listaInfoVuelo;

                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion3.flotaAutorizada = Resultado.metaData.seccion3.flotaAutorizada;

                List<Models.Aeronave> listaAeronave = new List<Models.Aeronave>();

                if (Resultado.metaData.seccion3.listaAeronave != null && Resultado.metaData.seccion3.listaAeronave.Count > 0)
                {
                    foreach (var aeronave in Resultado.metaData.seccion3.listaAeronave)
                    {
                        var nuevaAeronave = new Models.Aeronave
                        {
                            idPvPrevalidarAeronave = CShrapEncryption.EncryptString(aeronave.idPvPrevalidarAeronave, VariablesWeb.AuthKey),
                            idModeloTipoAeronavePa = CShrapEncryption.EncryptString(aeronave.idModeloTipoAeronavePa, VariablesWeb.AuthKey),
                            tipoAeronave = aeronave.tipoAeronave,
                            matricula = aeronave.matricula,
                            pesoBasicoVacio = aeronave.pesoBasicoVacio,
                            callSign = aeronave.callSign,
                            numeroVuelo = aeronave.numeroVuelo,
                            fechaVencimiento = aeronave.fechaVencimiento
                        };

                        listaAeronave.Add(nuevaAeronave);
                    }
                }

                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion3.listaAeronave = listaAeronave;

                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion4.tripulacionAutorizada = Resultado.metaData.seccion4.tripulacionAutorizada;

                List<Models.Tripulacion> listaTripulacion = new List<Models.Tripulacion>();

                if (Resultado.metaData.seccion4.listaTripulacion != null && Resultado.metaData.seccion4.listaTripulacion.Count > 0)
                {
                    foreach (var tripulacion in Resultado.metaData.seccion4.listaTripulacion)
                    {
                        var nuevaTripulacion = new Models.Tripulacion
                        {
                            idPvPrevalidarTripu = CShrapEncryption.EncryptString(tripulacion.idPvPrevalidarTripu, VariablesWeb.AuthKey),
                            idPaisEmision = CShrapEncryption.EncryptString(tripulacion.idPaisEmision, VariablesWeb.AuthKey),
                            paisEmision = tripulacion.paisEmision,
                            idTipoLicencia = CShrapEncryption.EncryptString(tripulacion.idTipoLicencia, VariablesWeb.AuthKey),
                            tipoLicenciaEsp = tripulacion.tipoLicenciaEsp,
                            tipoLicenciaEng = tripulacion.tipoLicenciaEng,
                            numeroLicencia = tripulacion.numeroLicencia,
                            nombre = tripulacion.nombre,
                            apellidoPaterno = tripulacion.apellidoPaterno,
                            apellidoMaterno = tripulacion.apellidoMaterno,
                            fechaVencimiento = tripulacion.fechaVencimiento
                        };

                        listaTripulacion.Add(nuevaTripulacion);
                    }
                }
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion4.listaTripulacion = listaTripulacion;

                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion5.comentarios = Resultado.metaData.seccion5.comentarios;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion6.declaracion1 = Resultado.metaData.seccion6.declaracion1;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion6.declaracion2 = Resultado.metaData.seccion6.declaracion2;

                return o_GENM_SOLICITUD_PERMISO_VUELO;
            }
        }
    }
}
