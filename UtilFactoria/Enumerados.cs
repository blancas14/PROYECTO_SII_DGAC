using System.ComponentModel;
using System.Runtime.Serialization;

namespace UtilFactoria
{
    class Enumerados
    {
    }

    [DataContract]
    public enum EnumOrigenUsuario
    {
        [EnumMember]
        Interno = 0,
        [EnumMember]
        Externo = 1
    }

    [DataContract]
    public enum EnumMaestras
    {
        [EnumMember]
        Id_Tipo_Modelo_Aeronave = 2,
        [EnumMember]
        Id_Tipo_Modelo_Motor = 21,
        [EnumMember]
        Id_Tipo_Modelo_Helice = 1,
        [EnumMember]
        Id_Tipo_Modelo_Trenes = 22,
        [EnumMember]
        Id_Tipo_Modelo_Helicoptero = 41,
        [EnumMember]
        Id_ValidaHelicoptero = 21,
        [EnumMember]
        Id_TipoUnidadLongitud = 1,
        [EnumMember]
        Id_TipoUnidadPeso = 2,
        [EnumMember]
        Id_TipoUnidadVolumen = 21,
        [EnumMember]
        Id_TipoUnidadFrecuencia = 22,
        [EnumMember]
        Id_TipoUnidadTiempo = 41,
        [EnumMember]
        Id_TipoUnidadVelocidad = 42,
        [EnumMember]
        Id_TipoUnidadConsumoCombustible = 61,
        [EnumMember]
        Id_SolicitudAeronaveExclusion = 23,
        [EnumMember]
        Id_TipoCalendario = 81,
        [EnumMember]
        Id_Registrador_Vuelo = 61
    }

    [DataContract]
    public enum EnumInspeccionTipoLugar
    {
        [EnumMember]
        Id_Aerodromo = 883,
        [EnumMember]
        Id_Ubigeo = 902,
        [EnumMember]
        Id_Helipuerto = 901,
        [EnumMember]
        Id_Ciudad_Actual = 921,
        [EnumMember]
        Id_Lugar_Extranjero = 941
    }

    [DataContract]
    public enum EnumEstadoDiscrepancia
    {
        [EnumMember]
        Id_Pendiente = 1
    }

    [DataContract]
    public enum EnumEstadoActividadVigilancia
    {
        [EnumMember]
        Id_PorAprobar = 1,
        [EnumMember]
        Id_ReProgramado = 3,
        [EnumMember]
        Id_Aprobado = 2,
        [EnumMember]
        Id_Desaprobado = 4
    }

    [DataContract]
    public enum EnumTipoActividad
    {
        [EnumMember]
        Id_Programada = 881,
        [EnumMember]
        Id_NoProgramada = 901,
        [EnumMember]
        Id_Complementaria = 902,
        [EnumMember]
        Id_Vacaciones = 903,
        [EnumMember]
        Id_Osoa = 904
    }

    [DataContract]
    public enum EnumEstadoPlanVigiAnual
    {
        [EnumMember]
        Id_PorAprobar = 901,
        [EnumMember]
        Id_Desaprobado = 902,
        [EnumMember]
        Id_ReProgramado = 903,
        [EnumMember]
        Id_Aprobado = 881,
        [EnumMember]
        Id_Suspendido = 881
    }

    [DataContract]
    public enum EnumEstadoPlanAnualMedico
    {
        [EnumMember]
        Id_Aprobado = 1,
        [EnumMember]
        Id_PorAprobar = 2,
        [EnumMember]
        Id_Desaprobado = 3,
        [EnumMember]
        Id_ReProgramado = 4        
    }

    [DataContract]
    public enum EnumEstadoEvalPractica
    {
        [EnumMember]
        En_Proceso = 1,
        [EnumMember]
        Aprobado = 21,
        [EnumMember]
        Desprobado = 22
    }

    [DataContract]
    public enum EnumOtroCampo
    {
        [EnumMember]
        Otro = 99999
    }

    #region Detalles de Maestros

    public enum enumTipoZonaRegistroSUNARP
    {
        [EnumMember]
        ZonaRegistro_I = 189
    }

    [DataContract]
    public enum enumTipoRegistroSUNARP
    {
        [EnumMember]
        PERSONA_NATURAL = 182,
        [EnumMember]
        PERSONA_JURIDICA = 183,
        [EnumMember]
        PROPIEDAD_INMUEBLE = 184
    }

    [DataContract]
    public enum EnumGenero
    {
        [EnumMember]
        FEMENINO = 22,
        [EnumMember]
        MASCULINO = 21
    }

    [DataContract]
    public enum EnumTipoPersona
    {
        [EnumMember]
        Natural = 174,
        [EnumMember]
        Juridico = 175
    }

    [DataContract]
    public enum EnumMedioContacto
    {
        [EnumMember]
        Correo = 128,
        [EnumMember]
        Telefono = 129,
        [EnumMember]
        Celular = 130,
        [EnumMember]
        Fax = 131,
        [EnumMember]
        PaginaWeb = 132
    }

    [DataContract]
    public enum EnumTipoVia
    {
        [EnumMember]
        SinAsignar = 179
    }


    [DataContract]
    public enum EnumTipoZona
    {
        [EnumMember]
        SinAsignar = 180
    }

    [DataContract]
    public enum EnumPaises
    {
        [EnumMember]
        Peru = 1
    }
    [DataContract]
    public enum EnumEstadoInspeccion
    {
        [EnumMember]
        Id_Concluida = 1
    }
    [DataContract]
    public enum EnumTipoAutorizacion
    {
        [EnumMember]
        Permiso_operacion = 1,
        [EnumMember]
        Autorizaciones = 2,
        [EnumMember]
        Permiso_Vuelo = 3,
        [EnumMember]
        Id_FuncionamientoAerodromoHelipuerto = 81,
        [EnumMember]
        Id_Aeroclubes = 33,
        [EnumMember]
        Id_Permiso_Trans_Reg_Int = 28,
        [EnumMember]
        Id_Permiso_Oper_Reg_Int = 281

    }

    [DataContract]
    public enum EnumTipDocDiscrepancia
    {
        [EnumMember]
        Levantamiento = 1,
        [EnumMember]
        Extension = 2
    }

    [DataContract]
    public enum EnumEvalMedica
    {
        [EnumMember]
        SinAsociar = 1,
        [EnumMember]
        Asociado = 2,
        [EnumMember]
        Rechazado = 3
    }

    [DataContract]
    public enum EnumTipoInspComp
    {
        [EnumMember]
        IdExTecMant = 181
    }

    [DataContract]
    public enum EnumTipoInspeccion
    {
        [EnumMember]
        IdInspeccionBase = 61,
        [EnumMember]
        IdInspeccionCiac = 96,
        [EnumMember]
        IdInspeccionOMA = 95,
        [EnumMember]
        IdInspeccionOMAE = 94,
        [EnumMember]
        IdInspeccionCITM = 441,
        [EnumMember]
        IdInspeccionCiac1 = 521,
        [EnumMember]
        IdInspeccionCiac2 = 522
    }

    [DataContract]
    public enum EnumTipoInspeccionPV
    {
        [EnumMember]
        IdAyudaVisual = 117
    }

    [DataContract]
    public enum EnumAerodromo
    {
        [EnumMember]
        Id_SPJC = 5
    }

    [DataContract]
    public enum Enum_Tipo_Inspeccion_One_CT
    {
        [EnumMember]
        IdInspeccionOMA = 95,
        [EnumMember]
        IdInspeccionOMAE = 94,
        [EnumMember]
        IdInspeccionCITM = 441
    }

    [DataContract]
    public enum Enum_Lista_Tipo_Configuracion
    {
        [EnumMember]
        IdTipoSMS = 1,
        [EnumMember]
        IdTipoAga_01 = 2,
        [EnumMember]
        IdTipoNav = 3,
        [EnumMember]
        IdTipoUmbral = 4,
        [EnumMember]
        IdTipoEval_08 = 5,
        [EnumMember]
        IdTipoEval_10 = 6,
        [EnumMember]
        IdTipoEval_13 = 7,
        [EnumMember]
        IdTipoEval_18 = 8
    }

    [DataContract]
    public enum Enum_Lista_Tipo_SMS
    {
        [EnumMember]
        Id_Oma_Sms = 703,
        [EnumMember]
        Id_Aga_Sms = 724,
        [EnumMember]
        Id_Ops_Sms = 723,
        [EnumMember]
        Id_Nav_Sms = 743
    }

    [DataContract]
    public enum EnumOtroTipoInspeccion
    {
        [EnumMember]
        IdInspeccionInternacional = 143,
        [EnumMember]
        IdCursoInstruccion = 161,
        [EnumMember]
        IdRegistroOperacion = 362
    }

    [DataContract]
    public enum EnumSinEmpresa
    {
        [EnumMember]
        IdSinEmpresa = 441
    }


    [DataContract]
    public enum EnumCoordinacionTecnica
    {
        [EnumMember]
        AVSEC = 52,
        [EnumMember]
        Aeronavegavilidad = 49,
        [EnumMember]
        NavegacionAerea = 50,
        [EnumMember]
        Aerodromos = 48,
        [EnumMember]
        Operaciones = 51,
        [EnumMember]
        Sin_Coordinacion = 61,
        [EnumMember]
        Financiera = 41
    }

    [DataContract]
    public enum EnumDireccionCoordinacion
    {
        [EnumMember]
        Sin_Direccion_Coordinacion = 81
    }

    [DataContract]
    public enum EnumGiro
    {
        [EnumMember]
        Id_ProveedorServiciosNavegacionAeronautica = 181,
        [EnumMember]
        Id_AerodromoAutorizacion = 161,
        [EnumMember]
        Id_AsosiacionAerodeportiva = 141,
        [EnumMember]
        Id_Autorizacion = 0,
        [EnumMember]
        Id_PermisoOperacion = 201,
        [EnumMember]
        Id_ExplotadorAereo = 1,
        [EnumMember]
        Id_CIAC = 22,
        [EnumMember]
        Id_OMA = 2,
        [EnumMember]
        Id_OMAE = 3,
        [EnumMember]
        Id_AG = 81,
        [EnumMember]
        Id_CEAC = 221,
        [EnumMember]
        Id_CITM = 61,
        [EnumMember]
        Id_SEA = 41,
        [EnumMember]
        Id_ExplotadorAereo_Ext = 281

    }


    [DataContract]
    public enum EnumAutorizacionEstado
    {
        [EnumMember]
        Id_EstadoVigente = 41
    }

    [DataContract]
    public enum EnumCargoTrabajador
    {
        [EnumMember]
        Id_Coordinador_Tecnico = 4,
        [EnumMember]
        Id_Inspector = 1,
        [EnumMember]
        Id_Cargo_DirectorDSA = 166,// encargado
        [EnumMember]
        Id_Cargo_DirectorAvsec = 167,
        [EnumMember]
        Id_Cargo_IPM = 226,
        [EnumMember]
        Id_Cargo_IPO = 225,
        [EnumMember]
        Id_Cargo_CT_AVSEC = 483,
        [EnumMember]
        Id_Cargo_DSA = 202, //general
        [EnumMember]
        Id_Cargo_Explotador = 1263
    }
        

    [DataContract]
    public enum EnumTipoLicencia
    {
        [EnumMember]
        Id_Piloto_Comercial_Avión = 3,
        [EnumMember]
        Id_Piloto_Comercial_Helipcotero = 141,
        [EnumMember]
        Id_Piloto_Tla_Avion = 4,
        [EnumMember]
        Id_Piloto_Tla_Helicoptero = 27
    }

    [DataContract]
    public enum EnumTipoClase
    {
        [EnumMember]
        Id_Clase_I = 1,
        [EnumMember]
        Id_Clase_II = 2,
        [EnumMember]
        Id_Clase_III = 3,
        [EnumMember]
        Id_Insp = 4
    }

    [DataContract]
    public enum EnumEstadoRegistroAeronave
    {
        [EnumMember]
        PENDIENTE = 1,
        [EnumMember]
        COMPLETO_SIN_ENVIAR = 2,
        [EnumMember]
        COMPLETO_ENVIADO = 3,
        [EnumMember]
        COMPLETO_OBSERVACION = 4
    }

    [DataContract]
    public enum EnumNacionalidadEmp
    {
        [EnumMember]
        Emp_Nacional = 1,
        [EnumMember]
        Emp_Internacional = 0
    }

    [DataContract]
    public enum EnumRptParqueAereo
    {
        [EnumMember]
        Tipo_Mat_Nac = 1,
        [EnumMember]
        Tipo_Mat_Int = 2,
        [EnumMember]
        Tipo_Compa_Nacional = 3,
        [EnumMember]
        Tipo_Compa_Inter = 4,
        [EnumMember]
        Tipo_Clas_Aero = 5,
        [EnumMember]
        Tipo_Clas_Gen = 6,
        [EnumMember]
        Tipo_Orden_Nac = 7,
        [EnumMember]
        Tipo_Orden_Int = 8
    }

    [DataContract]
    public enum EnumEstadoMatriculaPA
    {
        [EnumMember]
        Pendiente = 1,
        [EnumMember]
        CompletoSinEnviar = 2,
        [EnumMember]
        CompletoEnviado = 3,
        [EnumMember]
        CompletoConObservaciones = 4,

    }


    [DataContract]
    public enum EnumPais
    {
        [EnumMember]
        Peru = 1
    }

    [DataContract]
    public enum EnumTipoSustentoDS
    {
        [EnumMember]
        Norma_Afectada = 2
    }

    [DataContract]
    public enum EnumTipoCriticidad
    {
        [EnumMember]
        Uno = 21
    }

    [DataContract]
    public enum EnumTipoReporteInspeccionPV
    {
        [EnumMember]
        INSPECCION_NORMAL = 1,
        [EnumMember]
        INSPECCION_BASE = 2
    }

    [DataContract]
    public enum EnumEstadoCivil
    {
        [EnumMember]
        Soltero = 21
    }

    [DataContract]
    public enum EnumNacionalidad
    {
        [EnumMember]
        Peruano = 1
    }

    [DataContract]
    public enum EnumTipoDocumentoIdentidad
    {
        [EnumMember]
        DNI = 1,
        CE = 21,
        RUC = 3,
        PASAPORTE = 2,
        LM = 42,
        LE = 43,
        CI = 44,
        BM = 46,

        OTROS = 0
    }

    [DataContract]
    public enum EnumTipoDocumentoDS
    {
        [EnumMember]
        Parte_Diario = 41
    }

    [DataContract]
    public enum EnumTipoDocuBajaDS
    {
        [EnumMember]
        Susp_Tem = 1,
        Susp_total = 3,
        Reactiva_PV = 2
    }

    [DataContract]
    public enum EnumTipoArchivoExtranet
    {
        [EnumMember]
        ArchivosDGAC = 1,
        ArchivosRecibidos = 2
    }

    [DataContract]
    public enum EnumTipoArchivoDGAC
    {
        [EnumMember]
        Pruebas = 28,
        [EnumMember]
        PruebasExtranet = 221
    }

    [DataContract]
    public enum EnumPerfil
    {
        [EnumMember]
        Archivos_AVSEC = 2083,
        [EnumMember]
        Instructor = 2305,
        [EnumMember]
        Archivos_Emp_AVSEC = 3462,
        [EnumMember]
        Informe_Oaci = 3602,
        [EnumMember]
        Repositorio_Ops_User = 3603,
        [EnumMember]
        Repositorio_Gestion_User = 3604,
        [EnumMember]
        Repositorio_Air_User = 3606,
        [EnumMember]
        Repositorio_Usoap_User = 3643,
        [EnumMember]
        Pasajero_Pertubador_User = 3663,
        [EnumMember]
        Repositorio_Calidad_User = 3606,
        [EnumMember]
        Repositorio_Proyecto_User = 3606,
        [EnumMember]
        Repositorio_Jiac_User = 3607,
        [EnumMember]
        Operador_Avsec = 2022,
        [EnumMember]
        Operador_Mp = 2024,
        [EnumMember]
        Operador_Avsec_Mp = 2023,
        [EnumMember]
        Bandeja_Ciaa = 3003,
        [EnumMember]
        Repositorio_Aga_User = 3608,
        [EnumMember]
        Notificacion_Ibis_User = 3225,
        [EnumMember]
        Bandeja_Lider_SSP_IDS = 3683,
        [EnumMember]
        Bandeja_Lider_SSP_OPS = 4622,
        [EnumMember]
        Bandeja_Rai_Trasladados = 3722,
        [EnumMember]
        Bandeja_Plan_Accion_Rai = 3723,
        [EnumMember]
        Bandeja_Plan_Accion_Rai_User = 3762
    }

    [DataContract]
    public enum EnumCargoIDS
    {
        [EnumMember]
        Id_OMA = 3,
        [EnumMember]
        Id_Otro = 3,
        [EnumMember]
        Id_Fabricante = 4
    }

    [DataContract]
    public enum EnumSituacionIDS
    {
        [EnumMember]
        Id_Si = 1,
        [EnumMember]
        Id_No = 2
    }

    [DataContract]
    public enum EnumCausaFalloIDS
    {
        [EnumMember]
        Id_Otra = 27
    }

    [DataContract]
    public enum EnumCompoParteIDS
    {
        [EnumMember]
        Id_Otro = 22
    }


    [DataContract]
    public enum EnumTipoDocJIAC
    {
        [EnumMember]
        Carta = 4,
        CuadernoCargo = 41
    }

    [DataContract]
    public enum EnumHabilitacion
    {
        [EnumMember]
        Id_Rap_129 = 83,
        Id_Rap_121 = 21
    }

    [DataContract]
    public enum EnumCiudad
    {
        [EnumMember]
        Id_Lima = 91
    }

    [DataContract]
    public enum EnumTipoAvsec
    {
        [EnumMember]
        Id_Inspeccion_Avsec = 93,
        Id_Inspeccion_MP = 104,
        Id_Auditoria_Avsec = 90,
        Id_Auditoria_MP = 91
    }

    [DataContract]
    public enum EnumNotificacionObligatoria
    {
        [EnumMember]
        NO_TIPO_I = 1,//OPS
        [EnumMember]
        NO_TIPO_II = 2,//IDS
        [EnumMember]
        NO_TIPO_III = 3,//NAV
        [EnumMember]
        NO_TIPO_IV = 4,//AGA
        [EnumMember]
        NO_TIPO_V = 5//IBIS
    }

    [DataContract]
    public enum EnumCTSOP
    {
        [EnumMember]
        CT_SOP = 201,//SOP
    }

    [DataContract]
    public enum EnumInicioListaInspeccion
    {
        [EnumMember]
        Anio_Inicio = 2020,
        [EnumMember]
        Mes_Inicio = 1
    }

    [DataContract]
    public enum EnumDescTipoCriticidad
    {
        [EnumMember]
        Minimo = 3,
        [EnumMember]
        Maximo = 5
    }

    [DataContract]
    public enum EnumMotivoInspeccion
    {
        [EnumMember]
        Programada = 1,
        [EnumMember]
        Complementaria = 2
    }

    [DataContract]
    public enum EnumResultadoLista
    {
        [EnumMember]
        Satisfactorio = 1,
        [EnumMember]
        Insatisfactorio = 2,
        [EnumMember]
        SatisObservacion = 3,
        [EnumMember]
        NoAplicable = 4,
        [EnumMember]
        NoObservado = 5
    }

    [DataContract]
    public enum EnumTipoCumplimiento
    {
        [EnumMember]
        SI = 1
    }

    [DataContract]
    public enum EnumDimensionIDE
    {
        [EnumMember]
        M_Situaciones = 895/* prod 895 == desa 637*/
    }

    [DataContract]
    public enum EnumPeriodo
    {
        [EnumMember]
        days = 1,
        [EnumMember]
        months = 2,
        [EnumMember]
        years = 3

    }

    [DataContract]
    public enum EnumResultadoEval
    {
        [EnumMember]
        Cumplido = 3,
        [EnumMember]
        Cancelado = 4
    }

    [DataContract]
    public enum EnumTipoNotificacionDSA
    {
        [EnumMember]
        Alta = 1,
        [EnumMember]
        Baja = 2
    }

    [DataContract]
    public enum EnumEstadoPruebaSeguridad
    {
        [EnumMember]
        Id_Desaprobado = 2,
        [EnumMember]
        Id_ReProgramado = 3,
        [EnumMember]
        Id_Aprobado = 1
    }

    [DataContract]
    public enum EnumTipoOpcionPS
    {
        [EnumMember]
        Titulo = 2,
        [EnumMember]
        SubTitulo = 3,
        [EnumMember]
        Verificar = 1
    }

    [DataContract]
    public enum EnumTipoChequeo
    {
        [EnumMember]
        Inicial = 1,
        [EnumMember]
        Competencia = 2,
        [EnumMember]
        Transicion = 3,
        [EnumMember]
        Recalificacion = 4
    }

    [DataContract]
    public enum EnumTipoEvaluacion
    {
        [EnumMember]
        Id_Ruta = 3
    }

    [DataContract]
    public enum EnumTipoInspector
    {
        [EnumMember]
        Id_IPO_TC = 3
    }

    [DataContract]
    public enum EnumEstadoEvalIDE
    {
        [EnumMember]
        Id_Programada = 1,
        [EnumMember]
        Id_No_Cumplida = 2,
        [EnumMember]
        Id_Cumplida = 3,
        [EnumMember]
        Id_Cancelada = 4
    }

    #endregion

    #region JEFES DE UNIDAD ORGANICA - DGAC
    [DataContract]
    public enum EnumJefeArea
    {
        [EnumMember]
        //Director de Certificaciones y Autorizaciones
        DCA = 9,
        [EnumMember]
        //CT. de Certificaciones
        CT_CERT = 11
    }

    [DataContract]
    public enum EnumEvaluador
    {
        [EnumMember]
        //Director de Certificaciones y Autorizaciones
        DCA = 1
    }
    #endregion


    #region CONSULTA_SERVICIOS_PIDE
    [DataContract]
    public enum EnumServiciosPIDE
    {
        RENIEC = 1,
        MIGRACIONES = 2,
        SUNAT = 3,
        SUNARP = 4,
        INPE = 5
    }
    #endregion



    #region PLAZO NOTIFICACION PARA VIGENCIA DE CURSO (ENTRENAMIENTO / ESPECIALIZACION)
    [DataContract]
    public enum EnumNotificacionCurso
    {
        //Tiempo en meses
        PLAZO_NOTIFICACION = 3
    }
    #endregion

    #region PERMISOS DE VUELO - DGAC
    public enum EnumPerfilPermisoPv
    {
        [EnumMember]
        AdminUsuarioPrevalidacionPv = 5242,
        [EnumMember]
        OperadorPrevalidacionPv = 5282,
        [EnumMember]
        AdminPrevalidacionPv = 5362,
        [EnumMember]
        EvaluadorPrevalidacionPv = 5402,
    }

    public enum CategoriaPrevalidacion
    {
        [EnumMember]
        TituloHabilitante = 1,
        [EnumMember]
        EspecificacionDeOperacion = 2,
        [EnumMember]
        Aeronave = 3,
        [EnumMember]
        PersonalAeronautico = 4,
    }
    #endregion

    public enum UsuarioSistemaSIIDGAC
    {
        [EnumMember]
        SIIDGAC = 7987,
    }

    //AUTORIZACIONES INTERNACIONALES
    public enum EnumAutInter
    {
        [EnumMember]
        Sobrevuelo = 361,
        [EnumMember]
        Aviacion_NoComercial = 363,
        [EnumMember]
        Vuelos_Charter = 362,
    }

    public enum EnumAutNac
    {
        [EnumMember]
        Traslado_Ferry = 343
    }

    public enum EnumSituacionPermiso
    {
        [EnumMember]
        APROBADO = 7,
        [EnumMember]
        DESAPROBADO = 8,
        [EnumMember]
        EN_MODIFICACION = 9,
        [EnumMember]
        EMITIDO = 10
    }

    //CARACTER DNI
    [DataContract]
    public enum EnumDNI
    {
        [EnumMember]
        min_length = 8,
        [EnumMember]
        max_length = 8,
    }
    //CARACTER DNI
    [DataContract]
    public enum EnumRUC
    {
        [EnumMember]
        min_length = 11,
        [EnumMember]
        max_length = 11,
    }

    //CARACTER PASAPORTE
    [DataContract]
    public enum EnumPASAPORTE
    {
        [EnumMember]
        min_length = 3,
        [EnumMember]
        max_length = 12,
    }

    //CARACTER C.E.
    [DataContract]
    public enum EnumCE
    {
        [EnumMember]
        min_length = 3,
        [EnumMember]
        max_length = 12,
    }

    public enum EnumTipoDocumento
    {
        [EnumMember]
        DNI = 1,
        [EnumMember]
        RUC = 3,
        [EnumMember]
        CE = 21,
        [EnumMember]
        PASAPORTE = 2,
        [EnumMember]
        OTRO = 0
    }

    public enum EnumTipoConocimiento
    {
        [EnumMember]
        ESTUDIOS_UNIVERSITARIOS = 1,
        [EnumMember]
        ESTUDIOS_SUPERIORES_NO_UNIVERSITARIOS = 2,
        [EnumMember]
        ESTUDIOS_ESCOLARES = 3,
        [EnumMember]
        ESPECIALIZACIONES = 4,
        [EnumMember]
        SEMINARIOS_TALLERES = 5,
        [EnumMember]
        PUBLICACIONES = 6,
        [EnumMember]
        INFORMATICA = 7,
        [EnumMember]
        IDIOMA = 8,
        [EnumMember]
        ASOCIACIONES_PROFESIONALES = 9

    }

    public enum EnumTIpoAerodromo
    {
        [EnumMember]
        AERODROMO = 1,
        [EnumMember]
        HELIPUERTO = 2,
        [EnumMember]
        AEROPUERTO = 3,
        [EnumMember]
        AEROPUERTO_INT = 41

    }

    public enum EnumCargaOperacion
    {
        [EnumMember]
        NACIONAL_REGULAR = 1,
        [EnumMember]
        NACIONAL_NO_REGULAR = 2,
        [EnumMember]
        NACIONAL_NO_REGULAR_CARGA = 3,
        [EnumMember]
        NACIONAL_AVIACION_GENERAL = 4,
        [EnumMember]
        NACIONAL_AVIACION_PRIVADA = 5,
        [EnumMember]
        NACIONAL_TURISTICO = 6,
        [EnumMember]
        NACIONAL_HELICOPTERO = 7,
        [EnumMember]
        NACIONAL_DEPORTIVO = 8,
        [EnumMember]
        ESCUELA_AVIACION = 9,
        [EnumMember]
        INTERNACIONAL_REGULAR = 10,
        [EnumMember]
        INTERNACIONAL_REGULAR_CARGA = 11,
        [EnumMember]
        INTERNACIONAL_NO_REGULAR = 12,
        [EnumMember]
        INTERNACIONAL_NO_REGULAR_CARGA = 13

    }
    public enum EnumColumCargaOperacion
    {
        [EnumMember]
        NACIONAL_REGULAR = 31,
        [EnumMember]
        NACIONAL_NO_REGULAR = 31,
        [EnumMember]
        NACIONAL_NO_REGULAR_CARGA = 31,
        [EnumMember]
        NACIONAL_AVIACION_GENERAL = 29,
        [EnumMember]
        NACIONAL_AVIACION_PRIVADA = 29,
        [EnumMember]
        NACIONAL_TURISTICO = 19,
        [EnumMember]
        NACIONAL_HELICOPTERO = 19,
        [EnumMember]
        NACIONAL_DEPORTIVO = 17,
        [EnumMember]
        ESCUELA_AVIACION = 13,
        [EnumMember]
        INTERNACIONAL_REGULAR = 30,
        [EnumMember]
        INTERNACIONAL_REGULAR_CARGA = 30,
        [EnumMember]
        INTERNACIONAL_NO_REGULAR = 30,
        [EnumMember]
        INTERNACIONAL_NO_REGULAR_CARGA = 30
    }
    public enum EnumTipoAmbito
    {
        [EnumMember]
        NACIONAL = 1,
        [EnumMember]
        INTERNACIONAL = 2
    }

    public enum EnumTipoRptAerodromo
    {
        [EnumMember]
        Pasajero = 1,
        [EnumMember]
        Carga = 2,
        [EnumMember]
        Correo = 3,
        [EnumMember]
        Vuelo = 4
    }

    public enum EnumTipoPracticaRPAS
    {
        [EnumMember]
        AERODEPORTIVA = 1,
        [EnumMember]
        OTRO = 2
    }

    public enum EnumAmbito
    {
        [EnumMember]
        Nacional = 1,
        [EnumMember]
        Internacional = 2
    }

    public enum EnumTipoRptTiempo
    {
        [EnumMember]
        Anual = 1,
        [EnumMember]
        Mensual = 2
    }

    [DataContract]
    public enum EnumTipoFormatoAmbiental
    {
        [EnumMember]
        Id_Tipo_I = 1,
        [EnumMember]
        Id_Tipo_II = 2
    }

    public enum EnumArchivoVuelo
    {
        [EnumMember]
        Declaracion = 1,
        [EnumMember]
        Evento = 2
    }

    public enum EnumRegistroVuelo
    {
        [EnumMember]
        Completo = 1,
        [EnumMember]
        Por_Completar = 2
    }
    public enum EnumTipifiacion
    {
        [EnumMember]
        Orden = 6
    }
    public enum EnumSeguimientoOaci
    {
        [EnumMember]
        [Description("POR ENVIAR")]
        [Color("#F8BDA8")]
        Por_Enviar = 1,

        [EnumMember]
        [Description("ENVIADO")]
        [Color("#A7FBD1")]
        Enviado = 2
    }
    public enum EnumEstActiviOaci
    {
        [EnumMember]
        [Color("#F8D7AA")]
        Proceso = 1,

        [EnumMember]
        [Color("#A7FBD1")]
        Cumplido_Dentro = 2,

        [EnumMember]
        Cumplido_Fuera = 3
    }
    [DataContract]
    public enum EnumTituloSucesoNO
    {
        [EnumMember]
        Otro_Suceso_Aga = 197,
        [EnumMember]
        Id_Accidente_Aga = 181
    }

    public enum EnumTipoLicenciaRpt
    {
        [EnumMember]
        Id_Controlador_Aereo = 14,
        [EnumMember]
        Id_Mecanico_Abordo = 5,
        [EnumMember]
        Id_Navegante_Vuelo = 36,
        [EnumMember]
        Id_Operador_Afis = 15,
        [EnumMember]
        Id_Pilot_Comercial_Avion = 3,
        [EnumMember]
        Id_Pilot_Comercial_Helicop = 27,
        [EnumMember]
        Id_Pilot_TLA_Avion = 4,
        [EnumMember]
        Id_Pilot_TLA_Helicop = 26,
        [EnumMember]
        Id_Tripulante_Cabina = 6
    }

    public enum EnumTipoBusqueda
    {
        [EnumMember]
        Por_Nombres = 1,
        [EnumMember]
        Por_Tipo_Licencia = 2
    }

    [DataContract]
    public enum EnumPerfilSSP
    {
        [EnumMember]
        Perfil_Nav = 2403,
        [EnumMember]
        Perfil_Aga = 2404,
        [EnumMember]
        Perfil_Ids = 2391,
        [EnumMember]
        Perfil_Ops = 2322,
        [EnumMember]
        Perfil_Ibis = 2405
    }

    [DataContract]
    public enum EnumEnvioSSP
    {
        [EnumMember]
        Enviado = 1,
        [EnumMember]
        Por_Enviar = 0
    }

    public enum EnumNotificacionRPAS
    {
        [EnumMember]
        APROBADO = 4,
        [EnumMember]
        DESAPROBADO = 5,
        [EnumMember]
        MODIFICADO = 2,
        [EnumMember]
        SOLICITAR_MODIFICACION = 6,
        [EnumMember]
        OFICIO_EMITIDO = 7
    }
    [DataContract]
    public enum EnumDireccionMTC
    {
        [EnumMember]
        DCA = 2,
        DSA = 41,
        DRPA = 22
    }
    [DataContract]
    public enum EnumCoordinacionMTC
    {
        [EnumMember]
        CERT = 3
    }

    [DataContract]
    public enum EnumOtroTituoNO
    {
        [EnumMember]
        Otro_Ops = 221,
        [EnumMember]
        Otro_Ids_Oma = 244,
        [EnumMember]
        Otro_Ids_Aoc = 267
    }

    [DataContract]
    public enum EnumSeccionAerodromo
    {
        [EnumMember]
        CARACTERISTICAS_FISICAS = 1,
        [EnumMember]
        DISTANCIAS_DECLARADAS = 2,
        [EnumMember]
        PLATAFORMA = 3,
        [EnumMember]
        CALLES_RODAJE = 4,
        [EnumMember]
        RADIOAYUDAS = 5,
        [EnumMember]
        ATERRIZAJE_HELICOPTEROS = 6
    }

    [DataContract]
    public enum EnumEnvioCorreo
    {
        [EnumMember]
        Correo_SSP_OPS = 1,
        [EnumMember]
        Correo_SSP_IDS = 2,
        [EnumMember]
        Correo_SSP_NAV = 3,
        [EnumMember]
        Correo_SSP_AGA = 4,
        [EnumMember]
        Correo_SSP_IBIS = 5,
        [EnumMember]
        Correo_Discusion = 6

    }

    [DataContract]
    public enum EnumClasificacionSuceso
    {
        [EnumMember]
        Accidente = 1,
        [EnumMember]
        Incidente_Grave = 2,
        [EnumMember]
        Incidente = 3
    }

    public enum EnumEstadoExamenPve
    {
        Pendiente = 1,
        Habilitado = 2,
        Iniciado = 3,
        Cancelado = 4,
        Terminado = 5,
        Vencido = 6,
        Programado = 7
    }

    public enum EnumEventoExamenPve
    {
        Anular = 1,
        Restaurar = 2,
        Habilitar = 3,
        Reingresar = 4,
        Cancelar = 5,
        Terminar = 6,
        Autorizar = 7,
        Aceptar = 8
    }

    [DataContract]
    public enum EnumSituacionCiaa
    {
        [EnumMember]
        Id_Tramite = 1,
        [EnumMember]
        Id_Finalizado = 4
    }

    public enum EnumEstadoCertiOfi
    {
        Pendiente = 1,
        Atendido = 2,
        Rechazado = 3,
        Subsanado = 4,
        Cancelado = 5
    }

    public enum EnumTipoExamenPve
    {
        ExamenTeorico = 1,
        ExamenCompetenciaLinguistica = 2,
        ExamenTeoricoRPAS = 3
    }

    public enum EnumEstadoTramitePve
    {
        Reservado = 1,
        Pendiente = 2,
        Confirmado = 3,
        Rechazado = 4,
        Cancelado = 5,
        Reprogramado = 6
    }

    public enum EnumFormatoPreguntaPve
    {
        //OpenQuestionWMCQ = 1,
        WritingEditing = 2,
        //AskAudio = 3,
        ReadingComprehension = 3,
        MultipleOpenQuestions = 4,
        CreateStoryFromPictures = 5,
        DescribePictures = 6,
        MultipleChoice = 7,
        RolePlay = 8,
        ProvideSolution = 9,
        OralReportAudioExchange = 10,
        OralReportAudioTable = 11,
        InformativeSlide = 12
    }
    public enum EnumFormatoCalificatePve
    {
        WritingEditing = 2, 
        OpenQuestionWMCQ = 1, 
        MultipleOpenQuestions = 4,
        CreateStoryFromPictures = 5,
        DescribePictures = 6, 
        RolePlay = 8,
        ProvideSolution = 9,
        OralReportAudioExchange = 10
    }

    public enum EnumTipoArchivoPve
    {
        Folder = 1,
        Documento = 2,
        Imagen = 3,
        Video = 4,
        Audio = 5
    }

    public enum EnumControlFormularioPve
    {
        Checkbox = 1,
        Choice = 2,
        Range = 3
    }

    [DataContract]
    public enum EnumEmpresaRai
    {
        [EnumMember]
        Id_Corpac = 667
    }

    [DataContract]
    public enum EnumSituacionRai
    {
        [EnumMember]
        Pendiente = 1,
        [EnumMember]
        EnProceso = 2,
        [EnumMember]
        Procesado = 3,
    }

    [DataContract]
    public enum EnumEstadoRai
    {
        [EnumMember]
        PorDerivar = 1,
        [EnumMember]
        Derivado = 2,
        [EnumMember]
        Desaprobado = 3,
        [EnumMember]
        Finalizado = 4
    }


    public enum EnumTramiteInspectorCard
    {
        Expedicion = 1,
        Renovacion = 2,
        Duplicado = 3
    }

    public enum EnumEstadoInspectorCard
    {
        Vigente = 1,
        Vencido = 2,
        Cancelado = 3
    }

    public enum EnumTipoCargoInspectorDGAC
    {
        Entrega = 1,
        Devolucion = 2
    }

    public enum EnumTipoEvaluadorPve
    {
        Linguistico = 1,
        OperacionalATCO = 2,
        OperacionalPiloto = 3
    }

    public enum EnumTipoPersonaSTD
    {
        PersonaNatural = 1,
        PersonaJuridica = 2
    }

    [DataContract]
    public enum EnumLoginSSP
    {
        [EnumMember]
        Login_MTEJADAC = 582,
        [EnumMember]
        Login_WGRANDEZ = 262,
        [EnumMember]
        Login_MALCAZAR = 441,
        [EnumMember]
        Login_OVILELA = 861
    }

    [DataContract]
    public enum EnumTipoInspectorRBS
    {
        [EnumMember]
        Air = 761,
        [EnumMember]
        Ops = 762,
        [EnumMember]
        Aga = 841,
        [EnumMember]
        Nav = 861,
        [EnumMember]
        Avsec = 801
    }


    [DataContract]
    public enum EnumRaiCT
    {
        [EnumMember]
        AVSEC = 52,
        [EnumMember]
        Aeronavegavilidad = 49,
        [EnumMember]
        NavegacionAerea = 50,
        [EnumMember]
        Aerodromos = 48,
        [EnumMember]
        Operaciones = 51
    }

    [DataContract]
    public enum EnumSinov
    {
        [EnumMember]
        BANDEJA_SINOV = 4000,
        [EnumMember]
        DERIVACION_SINOV = 4001
    }

    [DataContract]
    public enum EnumEstadoRevPac
    {
        [EnumMember]
        ACEPTADO = 1,
        [EnumMember]
        RECHAZADO = 2,
        [EnumMember]
        CORREGIDO = 3
    }

    [DataContract]
    public enum EnumEstadoPac
    {
        [EnumMember]
        ACEPTADO = 1,
        [EnumMember]
        RECHAZADO = 2,
        [EnumMember]
        PENDIENTE_REV_USER = 3,
        [EnumMember]
        PENDIENTE_REV_ADMIN = 4
    }

    [DataContract]
    public enum EnumPerfilFranjaHoraria
    {
        [EnumMember]
        Id_Perfil_Extranet = 4003
    }

    [DataContract]
    public enum EnumTipoPreguntaPve
    {
        OpcionUnica = 1,
        Dicotomica = 2
    }

    [DataContract]
    public enum EnumInformeOaci
    {
        ADMIN = 3602,
        USER = 3622,
        COORDINADOR = 3862,
        DIRECTOR = 3863
    }
}