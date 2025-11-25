using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using Entidades;
using LogicaNegocios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilFactoria;
using UtilesWeb;
using UtilesMVC;
using Entidades.Helpers;

namespace PDGAC_Integrado.Controllers
{

    public class TrabajadorController : Controller
    {
        //
        // GET: /Trabajador/
        [UserSystem]
        public ActionResult Index()
        {
            var o_Trabajador = new T_GENM_TRABAJADOR();
            ViewBag.ListTipoContrato = new T_MAE_TIPO_CONTRATO_LN().prd_pagina_tipo_contrato("", 1, 99);
            return View();
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult GetTrabajadores(string NOMBRE_COMPLETO = "")
        {
            var Trabajadores = new T_GENM_TRABAJADOR_LN().prd_get_trabajadores(NOMBRE_COMPLETO);

            return Json(new { data = Trabajadores }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult NewTrabajador()
        {
            var o_Trabajador = new T_GENM_TRABAJADOR();
            o_Trabajador.T_GENM_CARGOS = new T_GENM_TRABAJADOR_LN().prd_get_cargos();
            o_Trabajador.T_GENM_DIRECCIONES_MTC = new T_GENM_TRABAJADOR_LN().prd_get_direcciones_mtc();

            ViewBag.T_GENM_COORDINACION_TECNICAS_RRHH = new List<T_GENM_COORDINACION_TECNICA>();

            return PartialView(o_Trabajador);
        }

        [UserSystem]
        public ActionResult TrabajadorNew()
        {
            var o_Trabajador = new T_GENM_TRABAJADOR();
            o_Trabajador.T_GENM_CARGOS = new T_GENM_TRABAJADOR_LN().prd_get_cargos();
            o_Trabajador.T_GENM_DIRECCIONES_MTC = new T_GENM_TRABAJADOR_LN().prd_get_direcciones_mtc();
            o_Trabajador.T_MAE_ESPECIALIDAD = new T_MAE_ESPECIALIDAD_LN().prd_lista_especialidad();
            o_Trabajador.T_MAE_TIPO_CONTRATO = new T_MAE_TIPO_CONTRATO_LN().prd_lista_tipo_contrato();

            return PartialView(o_Trabajador);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult ComboCoordinacionTecnicas(int ID_DIRECCION_MTC = 0)
        {
            List<T_GENM_COORDINACION_TECNICA> COORDINACION_TECNICAS = new T_GENM_TRABAJADOR_LN().prd_get_coordinacion_tecnicas(ID_DIRECCION_MTC);

            return Json(new { T_GENM_COORDINACION_TECNICAS = COORDINACION_TECNICAS }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult SearchPersonaNatural(string FULLNAME_PERSONA_NATURAL = "")
        {
            List<T_GENM_PERSONA_NATURAL> T_GENM_PERSONA_NATURALES = new T_GENM_TRABAJADOR_LN().prd_get_personas(FULLNAME_PERSONA_NATURAL);
            List<Object> referenceObject = new List<Object>();

            foreach (var item in T_GENM_PERSONA_NATURALES)
            {
                var obj = new
                {
                    ID_PERSONA_NATURAL = item.ID_PERSONA_NATURAL,
                    NOMBRE_COMPLETO = item.NOMBRE_COMPLETO + " - " + item.NUMERO_DOCUMENTO
                };
                referenceObject.Add(obj);
            }

            return Json(new { T_GENM_PERSONA_NATURALES = referenceObject }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult EditTrabajador(int ID_TRABAJADOR)
        {
            var o_Trabajador = new T_GENM_TRABAJADOR_LN().prd_get_trabajador(ID_TRABAJADOR);
            o_Trabajador.T_GENM_CARGOS = new T_GENM_TRABAJADOR_LN().prd_get_cargos();
            o_Trabajador.T_GENM_DIRECCIONES_MTC = new T_GENM_TRABAJADOR_LN().prd_get_direcciones_mtc();
            o_Trabajador.T_GENM_COORDINACION_TECNICAS = new T_GENM_TRABAJADOR_LN().prd_get_coordinacion_tecnicas(o_Trabajador.ID_DIRECCION_MTC);

            if(o_Trabajador.ID_DIRECCION_MTC_RRHH==0)
                ViewBag.T_GENM_COORDINACION_TECNICAS_RRHH = new List<T_GENM_COORDINACION_TECNICA>();
            else
                ViewBag.T_GENM_COORDINACION_TECNICAS_RRHH = new T_GENM_TRABAJADOR_LN().prd_get_coordinacion_tecnicas(o_Trabajador.ID_DIRECCION_MTC_RRHH);

            return PartialView(o_Trabajador);
        }

        [UserSystem]
        public ActionResult TrabajadorEdit(string Index)
        {
            var o_Trabajador = new T_GENM_TRABAJADOR_LN().prd_detalle_personal(Index);
            o_Trabajador.T_GENM_CARGOS = new T_GENM_TRABAJADOR_LN().prd_get_cargos();
            o_Trabajador.T_GENM_DIRECCIONES_MTC = new T_GENM_TRABAJADOR_LN().prd_get_direcciones_mtc();
            o_Trabajador.T_GENM_COORDINACION_TECNICAS = new T_GENM_TRABAJADOR_LN().prd_get_coordinacion_tecnicas(o_Trabajador.ID_DIRECCION_MTC_RRHH);
            
            //o_Trabajador.T_MAE_ESPECIALIDAD = new T_MAE_ESPECIALIDAD_LN().prd_lista_especialidad().Where(p => p.FLG_ESTADO == true).ToList();

            List<T_MAE_ESPECIALIDAD> L_ESPECIALIDAD = new T_MAE_ESPECIALIDAD_LN().PRD_MSELECT_FUNC_DIR_COORD(o_Trabajador.ID_DIRECCION_MTC_RRHH, o_Trabajador.ID_COORDINACION_TECNICA_RRHH);
            if (L_ESPECIALIDAD.Count == 0)
            {
                L_ESPECIALIDAD.Add(new T_MAE_ESPECIALIDAD()
                {
                    ID_ESPECIALIDAD = 0,
                    DESCRIPCION = "SIN ESPECIALIDAD"
                });
            }
            o_Trabajador.T_MAE_ESPECIALIDAD = L_ESPECIALIDAD;

            o_Trabajador.T_MAE_TIPO_CONTRATO = new T_MAE_TIPO_CONTRATO_LN().prd_lista_tipo_contrato().Where(p => p.FLG_ESTADO == true).ToList();

            ViewBag.l_Cargo = new T_MAE_CARGO_DGAC_LN().PRD_SEL_CARGO_DGAC();

            return PartialView(o_Trabajador);
        }

        private bool ValidaSaveTrabajador_Adm(T_GENM_TRABAJADOR o_Trabajador)
        {
            ModelState.Clear();

            //evaluamos mensajes de dsalida segun Condicion
            if (DataUtil.ObjectToInt32(o_Trabajador.ID_PERSONA_NATURAL) == 0) ModelState.AddModelError("ID_PERSONA_NATURAL", "Debe seleccionar una persona");
            if (DataUtil.ObjectToInt32(o_Trabajador.ID_DIRECCION_MTC) == 0) ModelState.AddModelError("ID_DIRECCION_MTC", "Debe seleccionar la Dirección");
            if (DataUtil.ObjectToInt32(o_Trabajador.ID_COORDINACION_TECNICA) == 0) ModelState.AddModelError("ID_COORDINACION_TECNICA", "Debe seleccionar la Coordinación Técnica");
            if (DataUtil.ObjectToInt32(o_Trabajador.ID_CARGO) == 0) ModelState.AddModelError("ID_CARGO", "Debe seleccionar el Cargo");
            if (o_Trabajador.FEC_CONTRATO == null) ModelState.AddModelError("FEC_CONTRATO", "Debe ingresar la Fecha de Contrato");
            
            //Validamos los datos Asociados a RRHH
            if (DataUtil.ObjectToInt32(o_Trabajador.ID_DIRECCION_MTC_RRHH) == 0) ModelState.AddModelError("ID_DIRECCION_MTC_RRHH", "Debe seleccionar la Dirección (Ubicación Física)");
            if (DataUtil.ObjectToInt32(o_Trabajador.ID_COORDINACION_TECNICA_RRHH) == 0) ModelState.AddModelError("ID_COORDINACION_TECNICA_RRHH", "Debe seleccionar la Coordinación Técnica (Ubicación Física)");

            return ModelState.IsValid;
        }


        [UserSystem]
        public ActionResult SaveTrabajador(T_GENM_TRABAJADOR Trabajador)
        {
            var valido = ValidaSaveTrabajador_Adm(Trabajador);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    if (Trabajador.ID_TRABAJADOR.ToString() == Variables.ValorFalso)
                    {
                        Trabajador.FEC_REG = Variables.FechaHoy;
                        Trabajador.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_TRABAJADOR_LN().prd_create_trabajador(Trabajador);
                    }
                    else
                    {
                        Trabajador.FEC_ACT = Variables.FechaHoy;
                        Trabajador.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_TRABAJADOR_LN().prd_update_trabajador(Trabajador);
                    }

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                }
                catch (Exception ex)
                {
                    lista.Add("*", ex.Message);
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
            }

            return Json(new
            {
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult IndexTrabajador()
        {
            var o_Trabajador = new T_GENM_TRABAJADOR();
            ViewBag.ListTipoContrato = new T_MAE_TIPO_CONTRATO_LN().prd_pagina_tipo_contrato("", 1, 99);
            return View();
        }

        [UserSystem]
        public ActionResult IndexTrabajadorContrato()
        {
            var o_Trabajador = new T_GENM_TRABAJADOR();
            ViewBag.ListTipoContrato = new T_MAE_TIPO_CONTRATO_LN().prd_pagina_tipo_contrato("", 1, 99);
            return View();
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListarTrabajador(string nombre_completo = "", string tipo_contrato ="", int page = 0, int pageSize = 10)
        {
            string Var_NewTipoContrato = "";
            if(tipo_contrato.Trim().Length>0)
            {
                var split_contrato = tipo_contrato.Split(',');
                foreach (var item in split_contrato)
                {
                    Var_NewTipoContrato = Var_NewTipoContrato+CShrapEncryption.DecryptString(item, VariablesWeb.AuthKey)+",";
                }
                Var_NewTipoContrato = Var_NewTipoContrato.Substring(0, Var_NewTipoContrato.Trim().Length-1);
            }
            else
            {
                Var_NewTipoContrato = "0";
            }

            List<T_GENM_TRABAJADOR> l_T_GENM_TRABAJADOR = new List<T_GENM_TRABAJADOR>();

            l_T_GENM_TRABAJADOR = new T_GENM_TRABAJADOR_LN().prd_pagina_trabajador(nombre_completo, Var_NewTipoContrato, page, pageSize);

            pageSize = l_T_GENM_TRABAJADOR.Count == 0 ? 0 : l_T_GENM_TRABAJADOR[0].TotalVirtual;

            return Json(new { l_T_GENM_TRABAJADOR = l_T_GENM_TRABAJADOR, pageSize = pageSize });
        }

        [UserSystem]
        public ActionResult SaveTrabajadores(T_GENM_TRABAJADOR Trabajador)
        {
            //Trabajador.ID_ESPECIALIDAD = DataUtil.ObjectToInt32(Trabajador.ID_ESPECIALIDAD);
            var valido = ValidarDatosrabajador(Trabajador);
            
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            

            if (valido)
            {
                
                try
                {
                    if (Trabajador.ID_TRABAJADOR.ToString() == Variables.ValorFalso)
                    {
                        Trabajador.FEC_REG = Variables.FechaHoy;
                        Trabajador.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_TRABAJADOR_LN().prd_inserta_personal(Trabajador);
                    }
                    else
                    {
                        Trabajador.FEC_ACT = Variables.FechaHoy;
                        Trabajador.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_TRABAJADOR_LN().prd_update_personal(Trabajador);
                    }

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                }
                catch (Exception ex)
                {
                    lista.Add("*", ex.Message);
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
               
                
            }

            return Json(new
            {
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("IndexTrabajadorContrato")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult DatosTrabajador(string XID_TRABAJADOR ="")
        {

            T_GENM_CONTACTO_PNATURAL o_GenmContactoPNatural = new T_GENM_CONTACTO_PNATURAL();
            o_GenmContactoPNatural.XID_CPNATURAL = null;
            o_GenmContactoPNatural.FLG_ESTADO_C = true;

            var o_Trabajador = new T_GENM_TRABAJADOR();
            o_Trabajador.T_GENM_CARGOS = new T_GENM_TRABAJADOR_LN().prd_get_cargos();
            o_Trabajador.T_GENM_DIRECCIONES_MTC = new T_GENM_TRABAJADOR_LN().prd_get_direcciones_mtc();
            o_Trabajador.T_MAE_ESPECIALIDAD = new T_MAE_ESPECIALIDAD_LN().prd_lista_especialidad();
            o_Trabajador.T_MAE_TIPO_CONTRATO = new T_MAE_TIPO_CONTRATO_LN().prd_lista_tipo_contrato().Where(p=>p.FLG_ESTADO == true).ToList();
            o_Trabajador.o_Contactro_PN = o_GenmContactoPNatural;

            o_Trabajador.XID_TRABAJADOR = XID_TRABAJADOR;

            Llenar_Maestros_Trabajador();

            o_GenmContactoPNatural.XID_CTDOCUMENTO = CShrapEncryption.EncryptString(((int)EnumTipoDocumentoIdentidad.DNI).ToString(), VariablesWeb.AuthKey);

            return PartialView("_DatosTrabajador",o_Trabajador);
        }
        
        private void Llenar_Maestros_Trabajador()
        {
            ViewBag.ListaTipoDocumento = new T_MAE_TIPO_DOCUMENTO_LN().prd_pagina_tipo_documento("", 1, 100);

            ViewBag.ListaPaisOrigen = new T_GENM_PAIS_LN().prd_select_pais();
            ViewBag.ListaNacionalidad = new T_MAE_NACIONALIDAD_LN().prd_select_Nacionalidad();
            ViewBag.ListaDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_pagina_departamento("", 1, 100);

            ViewBag.ListaTipoGenero = new T_MAE_TIPO_GENERO_LN().prd_pagina_tipo_genero("", 1, 100);
            ViewBag.ListaTipoEstado = new T_MAE_TIPO_ESTADO_CIVIL_LN().prd_pagina_tipo_estado_civil("", 1, 100);

            ViewBag.ListaProvincia = new List<T_GENM_PROVINCIA>();
            ViewBag.ListaDistrito = new List<T_GENM_DISTRITO>();
        }


        [UserSystem]
        public ActionResult EvaluaTDoc(string xid_TipoDocumento)
        {
            bool valido = false;
            bool flg_consulta = false;
            string min_caracter = "";
            string max_caracter = "";
            string data_valid = "";

            string error = "";

            try
            {
                T_MAE_TIPO_DOCUMENTO o_tipoDocument = new T_MAE_TIPO_DOCUMENTO();
                o_tipoDocument.XTIPODOCUMENTO = xid_TipoDocumento;
                T_MAE_TIPO_DOCUMENTO o_tipoDocumento = new T_MAE_TIPO_DOCUMENTO_LN().prd_detalle_tipo_documento(o_tipoDocument);

                if(o_tipoDocumento != null)
                {
                    int t_document = Convert.ToInt32(CShrapEncryption.DecryptString(xid_TipoDocumento, VariablesWeb.AuthKey));

                    switch (t_document)
                    {
                        case (int)EnumTipoDocumentoIdentidad.DNI:
                            flg_consulta = !flg_consulta;
                            min_caracter = "8";
                            max_caracter = "8";
                            data_valid = "num";
                            break;
                        case (int)EnumTipoDocumentoIdentidad.CE:
                            min_caracter = "3";
                            max_caracter = o_tipoDocumento.CARACTERES.ToString();
                            data_valid = "";
                            break;
                        case (int)EnumTipoDocumentoIdentidad.PASAPORTE:
                            min_caracter = "3";
                            max_caracter = o_tipoDocumento.CARACTERES.ToString();
                            data_valid = "";
                            break;
                        case (int)EnumTipoDocumentoIdentidad.RUC:
                            min_caracter = "11";
                            max_caracter = "11";
                            data_valid = "num";
                            break;
                        case (int)EnumTipoDocumentoIdentidad.LM:
                            min_caracter = "3";
                            max_caracter = "11";
                            data_valid = "";
                            break;
                        case (int)EnumTipoDocumentoIdentidad.LE:
                            min_caracter = "8";
                            max_caracter = "8";
                            data_valid = "num";
                            break;
                        case (int)EnumTipoDocumentoIdentidad.CI:
                            min_caracter = "3";
                            max_caracter = "14";
                            data_valid = "";
                            break;
                        case (int)EnumTipoDocumentoIdentidad.BM:
                            min_caracter = "3";
                            max_caracter = "11";
                            data_valid = "";
                            break;
                        case (int)EnumTipoDocumentoIdentidad.OTROS:
                            min_caracter = "3";
                            max_caracter = "15";
                            data_valid = "";
                            break;
                    }

                    valido = !valido;

                }
                else
                {
                    error = "No se encontraron datos";
                }

            }
            catch (Exception ex)
            {
                error = ex.Message.ToString();
            }

            return Json(new
            {
                rpta = valido,
                flg_consulta = flg_consulta,
                errores = error,
                min_caracter = min_caracter,
                max_caracter = max_caracter,
                data_valid = data_valid
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult DatosTrabajadorPN(string Index = "")
        {
            //Instaciamos la clase
            T_GENM_CONTACTO_PNATURAL o_GenmContactoPNatural = new T_GENM_CONTACTO_PNATURAL();
            o_GenmContactoPNatural.XID_TRABAJADOR = Index;
            o_GenmContactoPNatural.XID_PERSONA_NATURAL = "";
            //Obtenemos los datos personales del trabajador
            o_GenmContactoPNatural = new T_GENM_TRABAJADOR_LN().PRD_MSELECT_TRABAJADOR_PN(o_GenmContactoPNatural);

            //Llenamos los datos Maestros - "ComboBox"
            ViewBag.ListaTipoDocumento = new T_MAE_TIPO_DOCUMENTO_LN().prd_pagina_tipo_documento("", 1, 100);
            ViewBag.ListaPaisOrigen = new T_GENM_PAIS_LN().prd_select_pais();
            ViewBag.ListaNacionalidad = new T_MAE_NACIONALIDAD_LN().prd_select_Nacionalidad();
            ViewBag.ListaDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_pagina_departamento("", 1, 100);
            ViewBag.ListaTipoGenero = new T_MAE_TIPO_GENERO_LN().prd_pagina_tipo_genero("", 1, 100);
            ViewBag.ListaTipoEstado = new T_MAE_TIPO_ESTADO_CIVIL_LN().prd_pagina_tipo_estado_civil("", 1, 100);
            ViewBag.ListaProvincia = new T_GENM_PROVINCIA_LN().prd_select_provicnia(o_GenmContactoPNatural.XID_CDEPARTAMENTO);
            ViewBag.ListaDistrito = new T_GENM_DISTRITO_LN().prd_select_distrito(o_GenmContactoPNatural.XID_CPROVINCIA);


            return PartialView("_DatosPN", o_GenmContactoPNatural);
        }

        
        #region AREA INSTRUCCION

        //VALIDA LOS DATOS DE LA PERSONA NATURAL
        public bool ValidarDatosPNTrabajador(T_GENM_PERSONA_NATURAL oPersonaNatural, T_GENM_TRABAJADOR Trabajador)
        {
            ModelState.Clear();

            string XPAIS = oPersonaNatural.XPAIS == null ? " " : CShrapEncryption.DecryptString(oPersonaNatural.XPAIS, VariablesWeb.AuthKey);
            string XID_NACIONALIDAD = oPersonaNatural.XID_NACIONALIDAD;

            //evaluamos mensajes de salida PERSONA NATURAL
            if (oPersonaNatural.NOMBRE == null)   ModelState.AddModelError("NOMBRE", "Debe Ingresar el Nombre");
            if (oPersonaNatural.APELLIDO_PATERNO == null)  ModelState.AddModelError("APELLIDO_PATERNO", "Debe Ingresar el Apellido Paterno");
            if (oPersonaNatural.XTIPOGENERO == null)   ModelState.AddModelError("XTIPOGENERO", "Debe Ingresar el Tipo de Género");
            if (oPersonaNatural.XTIPOESTADOCIVIL == null)  ModelState.AddModelError("XTIPOESTADOCIVIL", "Debe seleccionar el Estado Civil");
            if (oPersonaNatural.XID_TIPO_DOCUMENTO == null)   ModelState.AddModelError("XID_TIPO_DOCUMENTO", "Debe seleccionar el Tipo de Documento");
            if (oPersonaNatural.NUMERO_DOCUMENTO == null)  ModelState.AddModelError("NUMERO_DOCUMENTO", "Debe Ingresar el Nro de Documento");
            if (oPersonaNatural.TELEFONO == null)  ModelState.AddModelError("TELEFONO", "Debe Ingresar un Nro de Teléfono");
            if (oPersonaNatural.CORREO == null)    ModelState.AddModelError("CORREO", "Debe ingresar el Correo");
            if (oPersonaNatural.DIRECCION == null)  ModelState.AddModelError("DIRECCION", "Debe ingresar la Dirección");
            if (oPersonaNatural.FECHA_NACIMIENTO == null) ModelState.AddModelError("FECHA_NACIMIENTO", "Debe ingresar la F. de Nacimiento");
            if (XPAIS.Equals(" "))  ModelState.AddModelError("XPAIS", "Debe seleccionar el Pais");
            if (oPersonaNatural.XID_NACIONALIDAD == null)  ModelState.AddModelError("XID_NACIONALIDAD", "Debe seleccionar la Nacionalidad");

            //EVALUAMOS LOS MENSAJES DE SALIDA TRABAJADOR
            if (DataUtil.ObjectToInt32(Trabajador.ID_COORDINACION_TECNICA) == 0) ModelState.AddModelError("ID_COORDINACION_TECNICA", "Debe asociar a una Coordinación Técnica");
            if (DataUtil.ObjectToInt32(Trabajador.ID_DIRECCION_MTC) == 0)  ModelState.AddModelError("ID_DIRECCION_MTC", "Debe asociar a una Dirección");
            if (DataUtil.ObjectToInt32(Trabajador.ID_CARGO_DGAC ) == 0)  ModelState.AddModelError("ID_CARGO", "Debe indicar el Cargo");
            if (DataUtil.NullString(Trabajador.ID_ESPECIALIDAD).Length==0) ModelState.AddModelError("ID_ESPECIALIDAD", "Debe seleccionar una Especialidad");
            if (DataUtil.ObjectToInt32(Trabajador.ID_TIPO_CONTRATO) == 0) 
                ModelState.AddModelError("ID_TIPO_CONTRATO", "Debe ingresar un Tipo de Contrato");
            else
                if (DataUtil.ObjectToInt32(Trabajador.ID_TIPO_CONTRATO)==24 && DataUtil.NullString(Trabajador.NUM_CAS).Length==0)
                    ModelState.AddModelError("NUM_CAS", "Debe ingresar el Nro. CAS del Trabajador");

            if (Trabajador.FEC_CONTRATO == null)  ModelState.AddModelError("FEC_CONTRATO", "Debe ingresar una Fecha de Contrato");
            if (Trabajador.FEC_FIN == null) ModelState.AddModelError("FEC_FIN", "Debe ingresar la Fecha Fin del Contrato");

            

            if (oPersonaNatural.CORREO != null)
            {
                bool flg_email = DataUtil.IsValidEmail(oPersonaNatural.CORREO);
                if (!flg_email)
                {
                    ModelState.AddModelError("CORREO", "Debe ingresar un correo correcto");
                }
                
            }

            return ModelState.IsValid;
        }
        
        
        [UserSystem]
        public ActionResult SaveTrabajadorDGAC(T_GENM_PERSONA_NATURAL oPersonaNatural, T_GENM_TRABAJADOR Trabajador)
        {

            oPersonaNatural.FEC_ACT = DateTime.Now;
            oPersonaNatural.FEC_REG = DateTime.Now;

            var valido = ValidarDatosPNTrabajador(oPersonaNatural, Trabajador);
           

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            Dictionary<string, object> result_trabajador = new Dictionary<string, object>();
            Dictionary<string, object> lista_trabajador = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    oPersonaNatural.FEC_REG = Variables.FechaHoy;
                    oPersonaNatural.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GENM_PERSONA_NATURAL_LN().prd_inserta_PN_DGAC(oPersonaNatural);
                    
                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                            Trabajador.FEC_REG = Variables.FechaHoy;
                            Trabajador.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            Trabajador.ID_PERSONA_NATURAL = Convert.ToInt32(result["In_Id_Persona_Natural"].ToString());
                            Trabajador.FLG_COORDINADOR = false;
                            Trabajador.OBSERVACION = "";
                            result_trabajador = new T_GENM_TRABAJADOR_LN().prd_inserta_personal(Trabajador);

                            if (!Convert.ToBoolean(result_trabajador["flag"]))
                            {
                                lista_trabajador.Add("*", result["message"].ToString());
                                return Json(new
                                {
                                    rpta = false,
                                    errores = lista_trabajador
                                }, JsonRequestBehavior.AllowGet);
                            }
                    }

                }
                catch (Exception ex)
                {
                    lista.Add("*", ex.Message);
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
            }

            return Json(new
            {
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult ComboFunciones(int ID_DIRECCION_MTC = 0, int ID_COORDINACION_TECNICA = 0)
        {
            List<T_MAE_ESPECIALIDAD> l_MAE_ESPECIALIDAD = new T_MAE_ESPECIALIDAD_LN().PRD_MSELECT_FUNC_DIR_COORD(ID_DIRECCION_MTC, ID_COORDINACION_TECNICA);

            return Json(new { l_MAE_ESPECIALIDAD = l_MAE_ESPECIALIDAD }, JsonRequestBehavior.AllowGet);
        }

        public bool ValidarDatosrabajador(T_GENM_TRABAJADOR Trabajador)
        {
            ModelState.Clear();
                        
            //EVALUAMOS LOS MENSAJES DE SALIDA TRABAJADOR
            if (DataUtil.ObjectToInt32(Trabajador.ID_DIRECCION_MTC_RRHH) == 0) ModelState.AddModelError("ID_DIRECCION_MTC_RRHH", "Debe asociar a una Dirección");
            if (DataUtil.ObjectToInt32(Trabajador.ID_COORDINACION_TECNICA_RRHH) == 0) ModelState.AddModelError("ID_COORDINACION_TECNICA_RRHH", "Debe asociar a una Coordinación Técnica");
            if (DataUtil.NullString(Trabajador.ID_ESPECIALIDAD).Length == 0) ModelState.AddModelError("ID_ESPECIALIDAD", "Debe seleccionar una Especialidad");
            if (DataUtil.ObjectToInt32(Trabajador.ID_CARGO_DGAC) == 0) ModelState.AddModelError("ID_CARGO", "Debe indicar el Cargo");
            if (DataUtil.ObjectToInt32(Trabajador.ID_TIPO_CONTRATO) == 0)
                ModelState.AddModelError("ID_TIPO_CONTRATO", "Debe ingresar un Tipo de Contrato");
            else
                if (DataUtil.ObjectToInt32(Trabajador.ID_TIPO_CONTRATO) == 24 && DataUtil.NullString(Trabajador.NUM_CAS).Length == 0)
                ModelState.AddModelError("NUM_CAS", "Debe ingresar el Nro. CAS del Trabajador");

            if (Trabajador.FEC_CONTRATO == null) ModelState.AddModelError("FEC_CONTRATO", "Debe ingresar una Fecha de Contrato");

            if (Trabajador.FEC_FIN != null)
            {
                if (DataUtil.ObjectToDateTime(Trabajador.FEC_CONTRATO).Date > DataUtil.ObjectToDateTime(Trabajador.FEC_FIN).Date)
                {
                    ModelState.AddModelError("FEC_FIN", "La Fecha Fin no debe ser menor a la Fecha Contratación");
                }
            }

            return ModelState.IsValid;
        }
        

        #endregion 

    }
}
