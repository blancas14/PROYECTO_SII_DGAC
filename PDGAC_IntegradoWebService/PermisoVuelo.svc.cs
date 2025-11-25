using Entidades;
using LogicaNegocios;
using PDGAC_IntegradoWebService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Xml.Linq;
using Entidades.Helpers;
using System.IO;
using UtilFactoria;

namespace PDGAC_IntegradoWebService
{
    public class PermisoVuelo : IPermisoVuelo
    {
        public List<T_GENM_PAIS_WCF> prd_select_pais()
        {
            var Resultado = new T_GENM_PAIS_LN().prd_listar_pais_wcf();
            var lResultado = Resultado.Select(x => new T_GENM_PAIS_WCF
            {
                ID_PAIS = x.XPAIS,
                DESCRIPCION = x.DESCRIPCION
            }).ToList();

            return lResultado;
        }

        public List<T_MAE_NACIONALIDAD_WCF> prd_select_nacionalidad()
        {
            var Resultado = new T_MAE_NACIONALIDAD_LN().prd_listar_nacionalidad_wcf();
            var lResultado = Resultado.Select(x => new T_MAE_NACIONALIDAD_WCF
            {
                ID_NACIONALIDAD = x.XID_NACIONALIDAD,
                DESCRIPCION = x.DESCRIPCION
            }).ToList();

            return lResultado;
        }

        public List<T_MAE_TIPO_FUNCION_WCF> prd_select_tipo_funcion()
        {
            var Resultado = new T_MAE_TIPO_FUNCION_LN().prd_listar_tipo_tripulante_wcf();
            var lResultado = Resultado.Select(x => new T_MAE_TIPO_FUNCION_WCF
            {
                ID_TIPO_FUNCION = x.XID_TIPO_FUNCION,
                DESCRIPCION = x.DESCRIPCION
            }).ToList();

            return lResultado;
        }

        public List<T_MAE_AERODROMO_WCF> prd_select_designadores_OACI()
        {
            var Resultado = new T_MAE_AERODROMO_LN().prd_listar_designadores_OACI_wcf();
            var lResultado = Resultado.Select(x => new T_MAE_AERODROMO_WCF
            {
                ID_AERODROMO = x.XAERODROMO,
                OACI = x.OACI,
                DESCRIPCION = x.DESCRIPCION
            }).ToList();

            return lResultado;
        }

        public List<T_GEND_MOT_VUE_X_PER_AMB_PV_WCF> prd_select_motivo_permiso(string idPermisoAmbito)
        {
            if (idPermisoAmbito == null)
            {
                throw new ArgumentNullException("numeroDocumento");
            }
            var Resultado = new T_GEND_MOT_VUE_X_PER_AMB_PV_LN().prd_select_motivo_permiso(idPermisoAmbito);
            var lResultado = Resultado.Select(x => new T_GEND_MOT_VUE_X_PER_AMB_PV_WCF
            {
                ID_MOT_VUE_X_PER_AMB_PV = x.XID_MOT_VUE_X_PER_AMB_PV,
                DESC_ESP = x.DESC_ESP,
                DESC_ENG = x.DESC_ENG
            }).ToList();

            if (lResultado == null)
            {
                return null;
            }
            else
            {
                return lResultado;
            }
        }

        public T_GENM_RESPUESTA_WCF prd_insertar_pvi(T_GENM_SOLICITUD_PERMISO_VUELO_INT_WCF PVI)
        {
            try
            {
                T_GENM_SOLICITUD_PERMISO_VUELO_INT o_GENM_SOLICITUD_PERMISO_VUELO = new T_GENM_SOLICITUD_PERMISO_VUELO_INT();
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData = new Entidades.MetaData();
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1 = new Entidades.Seccion1();
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitante = new Entidades.DatosSolicitante();
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosOperador = new Entidades.DatosOperador();
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.facturarA = new Entidades.FacturarA();
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud = new Entidades.DatosSolicitud();
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion2 = new Entidades.Seccion2();
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion3 = new Entidades.Seccion3();
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion4 = new Entidades.Seccion4();
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion5 = new Entidades.Seccion5();
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion6 = new Entidades.Seccion6();

                o_GENM_SOLICITUD_PERMISO_VUELO.numeroExpediente = PVI.numeroExpediente;
                o_GENM_SOLICITUD_PERMISO_VUELO.fechaEnviado = PVI.fechaEnviado;

                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.codigoProcedimientoTupa = PVI.metaData.seccion1.codigoProcedimientoTupa;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.descProcedimientoTupa = PVI.metaData.seccion1.descProcedimientoTupa;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.codigoFormulario = PVI.metaData.seccion1.codigoFormulario;

                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosOperador.nombre = PVI.metaData.seccion1.datosOperador.nombre;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosOperador.pais = PVI.metaData.seccion1.datosOperador.pais;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosOperador.idPais = CShrapEncryption.DecryptString(PVI.metaData.seccion1.datosOperador.idPais, "MMB4X|73BC6LEW*R1LB.XJZE6");
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosOperador.domicilioLegal = PVI.metaData.seccion1.datosOperador.domicilioLegal;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosOperador.telefono = PVI.metaData.seccion1.datosOperador.telefono;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosOperador.email = PVI.metaData.seccion1.datosOperador.email;

                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitante.nombre = PVI.metaData.seccion1.datosSolicitante.nombre;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitante.fbo = PVI.metaData.seccion1.datosSolicitante.fbo;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitante.cargo = PVI.metaData.seccion1.datosSolicitante.cargo;           
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitante.telefono = PVI.metaData.seccion1.datosSolicitante.telefono;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitante.email = PVI.metaData.seccion1.datosSolicitante.email;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitante.notificar = PVI.metaData.seccion1.datosSolicitante.notificar;

                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.facturarA.nombreORazonSocial = PVI.metaData.seccion1.facturarA.nombreORazonSocial;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.facturarA.domicilioLegal = PVI.metaData.seccion1.facturarA.domicilioLegal;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.facturarA.telefono = PVI.metaData.seccion1.facturarA.telefono;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.facturarA.email = PVI.metaData.seccion1.facturarA.email;
                
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.idAmbito = PVI.metaData.seccion1.datosSolicitud.idAmbito;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.idTipoPermiso = PVI.metaData.seccion1.datosSolicitud.idTipoPermiso;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.idPermisoAmbito = PVI.metaData.seccion1.datosSolicitud.idPermisoAmbito;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.tipoVuelo = PVI.metaData.seccion1.datosSolicitud.tipoVuelo;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.idTipoVuelo = CShrapEncryption.DecryptString(PVI.metaData.seccion1.datosSolicitud.idTipoVuelo, "KWBE1|PDZN!EEQLDE38.E2NN0");
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.fechaPermisoInicio = PVI.metaData.seccion1.datosSolicitud.fechaPermisoInicio;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.fechaPermisoFin = PVI.metaData.seccion1.datosSolicitud.fechaPermisoFin;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.cantidadDiasOperacion = PVI.metaData.seccion1.datosSolicitud.cantidadDiasOperacion;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.numeroPasajero = PVI.metaData.seccion1.datosSolicitud.numeroPasajero;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.adelantoDemora = PVI.metaData.seccion1.datosSolicitud.adelantoDemora;

                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion2.flotaAutorizada = PVI.metaData.seccion2.flotaAutorizada;

                List<Entidades.Aeronave> listaAeronave = new List<Entidades.Aeronave>();

                if (PVI.metaData.seccion2.listaAeronave != null && PVI.metaData.seccion2.listaAeronave.Length > 0)
                {
                    foreach (var aeronave in PVI.metaData.seccion2.listaAeronave)
                    {
                        var nuevaAeronave = new Entidades.Aeronave
                        {
                            tipoAeronave = aeronave.tipoAeronave,
                            matricula = aeronave.matricula,
                            callSign = aeronave.callSign,
                            numeroVuelo = aeronave.numeroVuelo
                        };

                        listaAeronave.Add(nuevaAeronave);
                    }
                }
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion2.listaAeronave = listaAeronave;

                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion3.tripulacionAutorizada = PVI.metaData.seccion3.tripulacionAutorizada;

                List<Entidades.Tripulacion> listaTripulacion = new List<Entidades.Tripulacion>();

                if (PVI.metaData.seccion3.listaTripulacion != null && PVI.metaData.seccion3.listaTripulacion.Length > 0)
                {
                    foreach (var tripulacion in PVI.metaData.seccion3.listaTripulacion)
                    {
                        var nuevaTripulacion = new Entidades.Tripulacion
                        {
                            nombre = tripulacion.nombre,
                            idCargo = CShrapEncryption.DecryptString(tripulacion.idCargo, "Z4|5!5KB6BCV08A!LQRYKXID"),
                            idNacionalidad = CShrapEncryption.DecryptString(tripulacion.idNacionalidad, "VW11J7QOF4A5QRXMJIMI8CL82")
                        };

                        listaTripulacion.Add(nuevaTripulacion);
                    }
                }
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion3.listaTripulacion = listaTripulacion;

                List<Entidades.InformacionVuelo> listaInfoVuelo = new List<Entidades.InformacionVuelo>();

                if (PVI.metaData.seccion4.listaInfoVuelo != null && PVI.metaData.seccion4.listaInfoVuelo.Length > 0)
                {
                    foreach (var infoVuelo in PVI.metaData.seccion4.listaInfoVuelo)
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
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion4.listaInfoVuelo = listaInfoVuelo;

                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion5.comentarios = PVI.metaData.seccion5.comentarios;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion6.declaracion1 = PVI.metaData.seccion6.declaracion1;
                o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion6.declaracion2 = PVI.metaData.seccion6.declaracion2;
                o_GENM_SOLICITUD_PERMISO_VUELO.nombrePDF = PVI.nombrePDF;
                o_GENM_SOLICITUD_PERMISO_VUELO.datosPDF = Convert.FromBase64String(PVI.datosPDF);

                var xEleAeronave = new XElement("ROW",
                from emp in o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion2.listaAeronave
                select new XElement("T_GEND_AERONAVE_INTERNACI_PV",
                                new XElement("ID_AERONAVE_INTERNACI_PV", 0),
                                new XElement("ID_SOL_PERMISO_SOBRE_INT_PV", 0),
                                new XElement("TIPO_AERONAVE", emp.tipoAeronave),
                                new XElement("MATRICULA", emp.matricula),
                                new XElement("CALLSIGN", emp.callSign),
                                new XElement("NUMERO_VUELO", emp.numeroVuelo)
                            ));

                var xEleTripulacion = new XElement("ROW",
                from emp in o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion3.listaTripulacion
                select new XElement("T_GEND_TRIPU_INTERNACI_PV",
                                new XElement("ID_TRIPU_INTERNACI_PV", 0),
                                new XElement("ID_SOL_PERMISO_SOBRE_INT_PV", 0),
                                new XElement("NOMBRE", emp.nombre),
                                new XElement("ID_TIPO_FUNCION", emp.idCargo),
                                new XElement("ID_NACIONALIDAD", emp.idNacionalidad)
                            ));

                var xEleInformacionVuelo = new XElement("ROW",
                from emp in o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion4.listaInfoVuelo
                select new XElement("T_GEND_INFO_VUELO_INTERNACI_PV",
                                new XElement("ID_INFO_VUELO_INTERNACI_PV", 0),
                                new XElement("ID_SOL_PERMISO_SOBRE_INT_PV", 0),
                                new XElement("ORIGEN", ((emp.origen == null || DataUtil.NullString(emp.origen).Trim().Equals(string.Empty)) ? "" : emp.origen)),
                                new XElement("DESTINO", ((emp.destino == null || DataUtil.NullString(emp.destino).Trim().Equals(string.Empty)) ? "" : emp.destino)),
                                new XElement("RUTA_PLANIFICADA", ((emp.rutaPlanificada == null || DataUtil.NullString(emp.rutaPlanificada).Trim().Equals(string.Empty)) ? "" : emp.rutaPlanificada)),
                                new XElement("FECHA_ENTRADA", emp.fechaEntrada),
                                new XElement("FECHA_SALIDA", emp.fechaSalida)
                            ));

                var resultadoSolicitud = new T_GENM_SOL_PERMIS_INTERNACI_PV_LN().prd_inserta_pvi_wcf(o_GENM_SOLICITUD_PERMISO_VUELO, xEleAeronave, xEleTripulacion, xEleInformacionVuelo);

                if(Convert.ToBoolean(resultadoSolicitud["flag"]))
                {
                    string message = "";
                    string ruta_adjunto = "";
                    var resultadoGuardadoPdfFileServer = SaveArchivoFisico(o_GENM_SOLICITUD_PERMISO_VUELO.nombrePDF, o_GENM_SOLICITUD_PERMISO_VUELO.datosPDF, out message, out ruta_adjunto);

                    T_GEND_FILE_SOL_PER_INT_PV o_GEND_FILE_SOL_PER_INT_PV = new T_GEND_FILE_SOL_PER_INT_PV();
                    o_GEND_FILE_SOL_PER_INT_PV.ID_SOL_PERMIS_INTERNACI_PV = Convert.ToInt32(resultadoSolicitud["idSolicitud"]);
                    o_GEND_FILE_SOL_PER_INT_PV.NOMBRE = "SOLICITUD DE PERMISO DE VUELO INTERNACIONAL";
                    o_GEND_FILE_SOL_PER_INT_PV.DESC_FILE = message;
                    o_GEND_FILE_SOL_PER_INT_PV.RUTA_FILE = ruta_adjunto;
                    o_GEND_FILE_SOL_PER_INT_PV.FLG_ACTIVO = true;
                    o_GEND_FILE_SOL_PER_INT_PV.FLG_ESTADO = true;
                    o_GEND_FILE_SOL_PER_INT_PV.FEC_REG = Convert.ToDateTime(o_GENM_SOLICITUD_PERMISO_VUELO.fechaEnviado).Date;

                    if (!resultadoGuardadoPdfFileServer)
                    {
                        o_GEND_FILE_SOL_PER_INT_PV.DESC_FILE = o_GENM_SOLICITUD_PERMISO_VUELO.nombrePDF + ".pdf";
                        o_GEND_FILE_SOL_PER_INT_PV.RUTA_FILE = null;
                        o_GEND_FILE_SOL_PER_INT_PV.PDF_CONTINGENCIA = o_GENM_SOLICITUD_PERMISO_VUELO.datosPDF;
                    }                     

                    var resultadoGuardadoPdfBD = new T_GEND_FILE_SOL_PER_INT_PV_LN().PRD_INSERT_FILE_SOLICITUD_PERMISO_INTERNACIONAL_PV(o_GEND_FILE_SOL_PER_INT_PV);

                    return new T_GENM_RESPUESTA_WCF
                    {
                        FLAG = Convert.ToInt16(resultadoGuardadoPdfBD["flag"]).ToString(),
                        MENSAJE = resultadoGuardadoPdfBD["message"].ToString()
                    };
                }

                return new T_GENM_RESPUESTA_WCF
                {

                    FLAG = Convert.ToInt16(resultadoSolicitud["flag"]).ToString(),
                    MENSAJE = resultadoSolicitud["message"].ToString()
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
                    message = "Ya existe un documento con el mismo nombre.";
                    ruta_adjunto = "La ubiccion ya esta ocupada";
                    return false;
                }

                message = NombreArchivopdf;
                ruta_adjunto = Ruta_Documento;
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                ruta_adjunto = ex.Message;
            }
            return false;
        }
    }
}
