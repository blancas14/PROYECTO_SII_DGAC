using DocumentFormat.OpenXml.Drawing.Diagrams;
using DocumentFormat.OpenXml.Office.Word;
using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Metadata.Edm;
using System.DirectoryServices;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using System.Xml.Linq;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class PrevalidacionPVController : Controller
    {
        [UserSystem]
        public ActionResult Index()
        {
            int Id_Persona_Juridica = DataUtil.NullString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA.Trim(), VariablesWeb.AuthKey));
            BEPrevalidacionPV o_BEPrevalidacionPV = new BEPrevalidacionPV();
            o_BEPrevalidacionPV.ID_USUARIO = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            o_BEPrevalidacionPV.XID_USUARIO = CShrapEncryption.EncryptString(o_BEPrevalidacionPV.ID_USUARIO.ToString().Trim(), VariablesWeb.AuthKey);
            o_BEPrevalidacionPV.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(Id_Persona_Juridica.ToString(), VariablesWeb.AuthKey);
            o_BEPrevalidacionPV = new T_GENM_PV_PREVALIDAR_TIT_HAB_LN().Prd_Obtener_Perfil_Usuario(o_BEPrevalidacionPV);

            if (o_BEPrevalidacionPV.FLG_INGLES)
            {
                o_BEPrevalidacionPV.LEYENDA_GENERAL = "Documentation Prevalidation Management";
                o_BEPrevalidacionPV.LEYENDA_TITULO_HABILITANTE = "Enabling title";
                o_BEPrevalidacionPV.LEYENDA_ESPECIFICACION_OPERACION = "Operation Specifications (OPSPECS)";
                o_BEPrevalidacionPV.LEYENDA_AERONAVE = "Aircraft fleet information";
                o_BEPrevalidacionPV.LEYENDA_PERSONAL_AERONAUTICO = "Aeronautical Personnel Information";
                o_BEPrevalidacionPV.TXT_CRITERIOS_BUSQUEDA = "Search Filters";
                o_BEPrevalidacionPV.TXT_BUSCAR = "Search";
                o_BEPrevalidacionPV.TXT_LIMPIAR = "Clear";
                o_BEPrevalidacionPV.TXT_CORRELATIVO = "Correlative:";
                o_BEPrevalidacionPV.TXT_TIPO_AERONAVE = "Aircraft type:";
                o_BEPrevalidacionPV.TXT_MATRICULA = "Registration number:";
                o_BEPrevalidacionPV.TXT_NOMBRE = "Name:";
                o_BEPrevalidacionPV.TXT_APELLIDO_PATERNO = "Last name:";
                o_BEPrevalidacionPV.TXT_APELLIDO_MATERNO = "Additional last name:";
                o_BEPrevalidacionPV.TXT_BTN_REGISTRAR_TIT_HAB = "Register New Enabling Title";
                o_BEPrevalidacionPV.TXT_BTN_ACTUALIZAR_TIT_HAB = "Update Enabling Title documentation";
                o_BEPrevalidacionPV.TXT_BTN_REGISTRAR_OPSPECS = "Register New Operation Specification";
                o_BEPrevalidacionPV.TXT_BTN_ACTUALIZAR_OPSPECS = "Update Operation Specification documentation";
                o_BEPrevalidacionPV.TXT_BTN_REGISTRAR_AERONAVE = "Register New Aircraft";
                o_BEPrevalidacionPV.TXT_BTN_ACTUALIZAR_AERONAVE = "Update Aircraft documentation";
                o_BEPrevalidacionPV.TXT_BTN_REGISTRAR_TRIPULANTE = "Register New Aeronautical Personnel";
                o_BEPrevalidacionPV.TXT_BTN_ACTUALIZAR_TRIPULANTE = "Update Aeronautical Personnel documentation";
            }

            return View(o_BEPrevalidacionPV);
        }

        [UserSystem]
        public ActionResult Bandeja()
        {
            T_GENM_PV_DERIVACION_PREVALID o_GENM_PV_DERIVACION_PREVALID = new T_GENM_PV_DERIVACION_PREVALID();
            o_GENM_PV_DERIVACION_PREVALID.l_MAE_PV_ESTADO_PREVALIDACION = new T_MAE_PV_ESTADO_PREVALIDACION_LN().Prd_Select_Estado_Prevalidacion_Derivacion_Pv();
            return View(o_GENM_PV_DERIVACION_PREVALID);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListaPrevalidacionTituloHabilitantePv(string objDescripcion, string xidPersonaJuridica, string xidUsuario, bool flgPerfilPrevalidacionAdmin = false, int page = 0, int pageSize = 10)
        {
            List<T_GENM_PV_PREVALIDAR_TIT_HAB> l_GENM_PV_PREVALIDAR_TIT_HAB = new T_GENM_PV_PREVALIDAR_TIT_HAB_LN().Prd_Sel_Pag_Prevalidacion_Titulo_Habilitante_Pv(objDescripcion, xidPersonaJuridica, xidUsuario, flgPerfilPrevalidacionAdmin, page, pageSize);
            pageSize = l_GENM_PV_PREVALIDAR_TIT_HAB.Count == 0 ? 0 : l_GENM_PV_PREVALIDAR_TIT_HAB[0].TotalVirtual;
            return Json(new { l_GENM_PV_PREVALIDAR_TIT_HAB = l_GENM_PV_PREVALIDAR_TIT_HAB, pageSize = pageSize });
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListaDetalleTituloHabilitantePv(BEPrevalidacionPV o_BEPrevalidacionPV, int page = 0, int pageSize = 10)
        {
            List<T_GENM_PV_PREVALIDAR_TIT_HAB> l_GENM_PV_PREVALIDAR_TIT_HAB = new T_GENM_PV_PREVALIDAR_TIT_HAB_LN().Prd_Trazabilidad_Titulo_Habilitante_Pv(o_BEPrevalidacionPV, page, pageSize);
            pageSize = l_GENM_PV_PREVALIDAR_TIT_HAB.Count == 0 ? 0 : l_GENM_PV_PREVALIDAR_TIT_HAB[0].TotalVirtual;
            return Json(new { l_GENM_PV_PREVALIDAR_TIT_HAB = l_GENM_PV_PREVALIDAR_TIT_HAB, pageSize = pageSize });
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListaPrevalidacionEspecificacionOperacionPv(string objDescripcion, string xidPersonaJuridica, string xidUsuario, bool flgPerfilPrevalidacionAdmin = false, int page = 0, int pageSize = 10)
        {
            List<T_GENM_PV_PREVALIDAR_OPSPECS> l_GENM_PV_PREVALIDAR_OPSPECS = new T_GENM_PV_PREVALIDAR_OPSPECS_LN().Prd_Sel_Pag_Prevalidacion_Especificacion_Operacion_Pv(objDescripcion, xidPersonaJuridica, xidUsuario, flgPerfilPrevalidacionAdmin, page, pageSize);
            pageSize = l_GENM_PV_PREVALIDAR_OPSPECS.Count == 0 ? 0 : l_GENM_PV_PREVALIDAR_OPSPECS[0].TotalVirtual;
            return Json(new { l_GENM_PV_PREVALIDAR_OPSPECS = l_GENM_PV_PREVALIDAR_OPSPECS, pageSize = pageSize });
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListaDetalleEspecificacionOperacionPv(BEPrevalidacionPV o_BEPrevalidacionPV, int page = 0, int pageSize = 10)
        {
            List<T_GENM_PV_PREVALIDAR_OPSPECS> l_GENM_PV_PREVALIDAR_OPSPECS = new T_GENM_PV_PREVALIDAR_OPSPECS_LN().Prd_Trazabilidad_Especificacion_Operacion_Pv(o_BEPrevalidacionPV, page, pageSize);
            pageSize = l_GENM_PV_PREVALIDAR_OPSPECS.Count == 0 ? 0 : l_GENM_PV_PREVALIDAR_OPSPECS[0].TotalVirtual;
            return Json(new { l_GENM_PV_PREVALIDAR_OPSPECS = l_GENM_PV_PREVALIDAR_OPSPECS, pageSize = pageSize });
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListaPrevalidacionAeronavePv(string objDescripcion, string xidPersonaJuridica, string xidUsuario, bool flgPerfilPrevalidacionAdmin = false, int page = 0, int pageSize = 10)
        {
            List<T_GENM_PV_PREVALIDAR_AERONAVE> l_GENM_PREVALIDAR_AERONAVE_PV = new T_GENM_PV_PREVALIDAR_AERONAVE_LN().Prd_Sel_Pag_Prevalidacion_Aeronave_Pv(objDescripcion, xidPersonaJuridica, xidUsuario, flgPerfilPrevalidacionAdmin, page, pageSize);
            pageSize = l_GENM_PREVALIDAR_AERONAVE_PV.Count == 0 ? 0 : l_GENM_PREVALIDAR_AERONAVE_PV[0].TotalVirtual;
            return Json(new { l_GENM_PV_PREVALIDAR_AERONAVE = l_GENM_PREVALIDAR_AERONAVE_PV, pageSize = pageSize });
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListaDetalleAeronavePv(BEPrevalidacionPV o_BEPrevalidacionPV, int page = 0, int pageSize = 10)
        {
            List<T_GENM_PV_PREVALIDAR_AERONAVE> l_GENM_PV_PREVALIDAR_AERONAVE = new T_GENM_PV_PREVALIDAR_AERONAVE_LN().Prd_Trazabilidad_Aeronave_Pv(o_BEPrevalidacionPV, page, pageSize);
            pageSize = l_GENM_PV_PREVALIDAR_AERONAVE.Count == 0 ? 0 : l_GENM_PV_PREVALIDAR_AERONAVE[0].TotalVirtual;
            return Json(new { l_GENM_PV_PREVALIDAR_AERONAVE = l_GENM_PV_PREVALIDAR_AERONAVE, pageSize = pageSize });
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListaDetalleItemPrevalidacionPv(BEPrevalidacionPV o_BEPrevalidacionPV, int page = 0, int pageSize = 10)
        {
            List<T_GEND_PV_PREVALIDAR_FILE> l_GEND_PV_PREVALIDAR_FILE = new T_GEND_PV_PREVALIDAR_FILE_LN().Prd_Trazabilidad_File_Pv(o_BEPrevalidacionPV, page, pageSize);
            pageSize = l_GEND_PV_PREVALIDAR_FILE.Count == 0 ? 0 : l_GEND_PV_PREVALIDAR_FILE[0].TotalVirtual;
            return Json(new { l_GEND_PV_PREVALIDAR_FILE = l_GEND_PV_PREVALIDAR_FILE, pageSize = pageSize });
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListaPrevalidacionTripulantePv(string objDescripcionNombre, string objDescripcionApellidoPaterno, string objDescripcionApellidoMaterno, string xidPersonaJuridica, string xidUsuario, bool flgPerfilPrevalidacionAdmin = false, int page = 0, int pageSize = 10)
        {
            List<T_GENM_PV_PREVALIDAR_TRIPU> l_GENM_PREVALIDAR_TRIPU_PV = new T_GENM_PV_PREVALIDAR_TRIPU_LN().Prd_Sel_Pag_Prevalidacion_Tripulacion_Pv(objDescripcionNombre, objDescripcionApellidoPaterno, objDescripcionApellidoMaterno, xidPersonaJuridica, xidUsuario, flgPerfilPrevalidacionAdmin, page, pageSize);
            pageSize = l_GENM_PREVALIDAR_TRIPU_PV.Count == 0 ? 0 : l_GENM_PREVALIDAR_TRIPU_PV[0].TotalVirtual;
            return Json(new { l_GENM_PV_PREVALIDAR_TRIPU = l_GENM_PREVALIDAR_TRIPU_PV, pageSize = pageSize });
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListaDetalleTripulantePv(BEPrevalidacionPV o_BEPrevalidacionPV, int page = 0, int pageSize = 10)
        {
            List<T_GENM_PV_PREVALIDAR_TRIPU> l_GENM_PV_PREVALIDAR_TRIPU = new T_GENM_PV_PREVALIDAR_TRIPU_LN().Prd_Trazabilidad_Tripulante_Pv(o_BEPrevalidacionPV, page, pageSize);
            pageSize = l_GENM_PV_PREVALIDAR_TRIPU.Count == 0 ? 0 : l_GENM_PV_PREVALIDAR_TRIPU[0].TotalVirtual;
            return Json(new { l_GENM_PV_PREVALIDAR_TRIPU = l_GENM_PV_PREVALIDAR_TRIPU, pageSize = pageSize });
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListarBandejaPrevalidacionPv(T_GENM_PV_DERIVACION_PREVALID o_GENM_PV_DERIVACION_PREVALID/*string flgVisto*/, int page = 0, int pageSize = 10)
        {
            o_GENM_PV_DERIVACION_PREVALID.XID_USUARIO_DESTINO = CShrapEncryption.EncryptString(VariablesWeb.oT_Genm_Usuario.ID_USUARIO.ToString(), VariablesWeb.AuthKey);
            List<T_GENM_PV_DERIVACION_PREVALID> l_GENM_PV_DERIVACION_PREVALID = new T_GENM_PV_DERIVACION_PREVALID_LN().Prd_Sel_Pag_Derivacion_Prevalidacion_Pv(o_GENM_PV_DERIVACION_PREVALID, page, pageSize);
            pageSize = l_GENM_PV_DERIVACION_PREVALID.Count == 0 ? 0 : l_GENM_PV_DERIVACION_PREVALID[0].TotalVirtual;

            return Json(new { l_GENM_PV_DERIVACION_PREVALID = l_GENM_PV_DERIVACION_PREVALID, pageSize = pageSize });
        }

        [UserSystem]
        public ActionResult PrevalidacionTituloHabilitantePv(string Index = "")
        {
            BEPrevalidacionPV o_BEPrevalidacionPV = new BEPrevalidacionPV();
            o_BEPrevalidacionPV.ID_USUARIO = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            o_BEPrevalidacionPV = new T_GENM_PV_PREVALIDAR_TIT_HAB_LN().Prd_Obtener_Perfil_Usuario(o_BEPrevalidacionPV);
            T_GENM_PV_PREVALIDAR_TIT_HAB o_GENM_PV_PREVALIDAR_TIT_HAB = new T_GENM_PV_PREVALIDAR_TIT_HAB();
            o_GENM_PV_PREVALIDAR_TIT_HAB.XID_PV_PREVALIDAR_TIT_HAB = Index;
            o_GENM_PV_PREVALIDAR_TIT_HAB.l_T_GENM_PAIS = new T_GENM_PAIS_LN().prd_select_pais();
            o_GENM_PV_PREVALIDAR_TIT_HAB.l_T_GEND_PV_CAT_PREVALI_TIPO_ADJ = new T_GEND_PV_CAT_PREVALI_TIPO_ADJ_LN().Prd_Select_Categoria_Prevalidacion_Tipo_Adjunto((int)CategoriaPrevalidacion.TituloHabilitante);
            o_GENM_PV_PREVALIDAR_TIT_HAB.FLG_INGLES = o_BEPrevalidacionPV.FLG_INGLES;

            if (o_GENM_PV_PREVALIDAR_TIT_HAB.FLG_INGLES)
            {
                o_GENM_PV_PREVALIDAR_TIT_HAB.LEYENDA_NUEVO_TIT_HAB = "New Enabling Title Documentation";
                o_GENM_PV_PREVALIDAR_TIT_HAB.LEYENDA_ACTUALIZACION_TIT_HAB = "Update Enabling Title documentation";
                o_GENM_PV_PREVALIDAR_TIT_HAB.LEYENDA_DATOS_GENERALES = "General Data:";
                o_GENM_PV_PREVALIDAR_TIT_HAB.TXT_PAIS_EMISION = "Country of Issue:";
                o_GENM_PV_PREVALIDAR_TIT_HAB.TXT_TIPO_ADJUNTO = "Attachment Type:";
                o_GENM_PV_PREVALIDAR_TIT_HAB.TXT_NUMERO_CERTIFICADO = "Certificate Number:";
                o_GENM_PV_PREVALIDAR_TIT_HAB.TXT_EMISION = "Date of Issue:";
                o_GENM_PV_PREVALIDAR_TIT_HAB.TXT_VENCIMIENTO = "Due Date:";
                o_GENM_PV_PREVALIDAR_TIT_HAB.TXT_DOCUMENTACION_ADJUNTA = "Attached Documentation:";
                o_GENM_PV_PREVALIDAR_TIT_HAB.TXT_BTN_REGISTRAR = "Save";
                o_GENM_PV_PREVALIDAR_TIT_HAB.TXT_BTN_CANCELAR = "Cancel";
            }

            if (!DataUtil.NullString(Index).Trim().Equals(string.Empty))
                o_GENM_PV_PREVALIDAR_TIT_HAB = new T_GENM_PV_PREVALIDAR_TIT_HAB_LN().Prd_Det_Prevalidacion_Titulo_Habilitante_Pv(o_GENM_PV_PREVALIDAR_TIT_HAB);

            return PartialView("_EditarPrevalidacionTituloHabilitantePv", o_GENM_PV_PREVALIDAR_TIT_HAB);
        }

        [UserSystem]
        public ActionResult PrevalidacionEspecificacionOperacionPv(string Index = "")
        {
            BEPrevalidacionPV o_BEPrevalidacionPV = new BEPrevalidacionPV();
            o_BEPrevalidacionPV.ID_USUARIO = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            o_BEPrevalidacionPV = new T_GENM_PV_PREVALIDAR_TIT_HAB_LN().Prd_Obtener_Perfil_Usuario(o_BEPrevalidacionPV);
            T_GENM_PV_PREVALIDAR_OPSPECS o_GENM_PV_PREVALIDAR_OPSPECS = new T_GENM_PV_PREVALIDAR_OPSPECS();
            o_GENM_PV_PREVALIDAR_OPSPECS.XID_PV_PREVALIDAR_OPSPECS = Index;
            o_GENM_PV_PREVALIDAR_OPSPECS.l_GENM_PV_PREVALIDAR_TIT_HAB = new T_GENM_PV_PREVALIDAR_TIT_HAB_LN().Prd_Select_Prevalidacion_Titulo_Habilitante_Pv(o_BEPrevalidacionPV);
            o_GENM_PV_PREVALIDAR_OPSPECS.l_T_GENM_PAIS = new T_GENM_PAIS_LN().prd_select_pais();
            o_GENM_PV_PREVALIDAR_OPSPECS.l_T_GEND_PV_CAT_PREVALI_TIPO_ADJ = new T_GEND_PV_CAT_PREVALI_TIPO_ADJ_LN().Prd_Select_Categoria_Prevalidacion_Tipo_Adjunto((int)CategoriaPrevalidacion.EspecificacionDeOperacion);
            o_GENM_PV_PREVALIDAR_OPSPECS.FLG_INGLES = o_BEPrevalidacionPV.FLG_INGLES;

            if (o_GENM_PV_PREVALIDAR_OPSPECS.FLG_INGLES)
            {
                o_GENM_PV_PREVALIDAR_OPSPECS.LEYENDA_NUEVO_OPSPECS = "New Operation Specification Documentation";
                o_GENM_PV_PREVALIDAR_OPSPECS.LEYENDA_ACTUALIZACION_OPSPECS = "Update Operation Specification documentation";
                o_GENM_PV_PREVALIDAR_OPSPECS.LEYENDA_DATOS_GENERALES = "General data:";
                o_GENM_PV_PREVALIDAR_OPSPECS.TXT_CERTIFICADO_ASOCIADO = "Associate Certificate:";
                o_GENM_PV_PREVALIDAR_OPSPECS.TXT_PAIS_EMISION = "Country of Issue:";
                o_GENM_PV_PREVALIDAR_OPSPECS.TXT_TIPO_ADJUNTO = "Attachment Type:";
                o_GENM_PV_PREVALIDAR_OPSPECS.TXT_TIPO_OPERACION = "Operation Type:";
                o_GENM_PV_PREVALIDAR_OPSPECS.TXT_TIPO_AERONAVE = "Aircraft Type:";
                o_GENM_PV_PREVALIDAR_OPSPECS.TXT_MATRICULA = "Registration:";
                o_GENM_PV_PREVALIDAR_OPSPECS.TXT_NOTA = "NOTE: Add only the license plates of the aircraft that will operate in Peru";
                o_GENM_PV_PREVALIDAR_OPSPECS.TXT_AREA_OPERACION = "Operation Area:";
                o_GENM_PV_PREVALIDAR_OPSPECS.TXT_EMISION = "Date of Issue:";
                o_GENM_PV_PREVALIDAR_OPSPECS.TXT_VENCIMIENTO = "Due Date:";
                o_GENM_PV_PREVALIDAR_OPSPECS.TXT_DOCUMENTACION_ADJUNTA = "Attached Documentation:";
                o_GENM_PV_PREVALIDAR_OPSPECS.TXT_BTN_AGREGAR_LISTA = "Add to the list";
                o_GENM_PV_PREVALIDAR_OPSPECS.TXT_BTN_ELIMINAR_LISTA = "Remove from the list";
                o_GENM_PV_PREVALIDAR_OPSPECS.TXT_BTN_REGISTRAR = "Save";
                o_GENM_PV_PREVALIDAR_OPSPECS.TXT_BTN_CANCELAR = "Cancel";
            }

            if (!DataUtil.NullString(Index).Trim().Equals(string.Empty))
                o_GENM_PV_PREVALIDAR_OPSPECS = new T_GENM_PV_PREVALIDAR_OPSPECS_LN().Prd_Det_Prevalidacion_Especificacion_Operacion_Pv(o_GENM_PV_PREVALIDAR_OPSPECS);

            return PartialView("_EditarPrevalidacionEspecificacionOperacionPv", o_GENM_PV_PREVALIDAR_OPSPECS);
        }

        [UserSystem]
        public ActionResult PrevalidacionAeronavePv(string Index = "")
        {
            BEPrevalidacionPV o_BEPrevalidacionPV = new BEPrevalidacionPV();
            o_BEPrevalidacionPV.ID_USUARIO = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            o_BEPrevalidacionPV = new T_GENM_PV_PREVALIDAR_TIT_HAB_LN().Prd_Obtener_Perfil_Usuario(o_BEPrevalidacionPV);
            T_GENM_PV_PREVALIDAR_AERONAVE o_GENM_PV_PREVALIDAR_AERONAVE = new T_GENM_PV_PREVALIDAR_AERONAVE();
            o_GENM_PV_PREVALIDAR_AERONAVE.XID_PV_PREVALIDAR_AERONAVE = Index;
            o_GENM_PV_PREVALIDAR_AERONAVE.l_T_GENM_FABRICANTE_PA = new T_GENM_FABRICANTE_PA_LN().prd_select_fabricante_pa();
            o_GENM_PV_PREVALIDAR_AERONAVE.l_T_MAE_MODELO_TIPO_AERONAVE_PA = new T_MAE_MODELO_TIPO_AERONAVE_PA_LN().prd_sel_modelo_tip_aeroanve();
            o_GENM_PV_PREVALIDAR_AERONAVE.FLG_INGLES = o_BEPrevalidacionPV.FLG_INGLES;

            if (o_GENM_PV_PREVALIDAR_AERONAVE.FLG_INGLES)
            {
                o_GENM_PV_PREVALIDAR_AERONAVE.LEYENDA_NUEVO_AERONAVE = "New Aircraft Documentation";
                o_GENM_PV_PREVALIDAR_AERONAVE.LEYENDA_ACTUALIZACION_AERONAVE = "Update Aircraft documentation";
                o_GENM_PV_PREVALIDAR_AERONAVE.LEYENDA_DATOS_GENERALES = "General Data:";
                o_GENM_PV_PREVALIDAR_AERONAVE.TXT_FABRICANTE = "Manufacturer:";
                o_GENM_PV_PREVALIDAR_AERONAVE.TXT_MODELO = "Model:";
                o_GENM_PV_PREVALIDAR_AERONAVE.TXT_MATRICULA = "Registration:";
                o_GENM_PV_PREVALIDAR_AERONAVE.TXT_PESO_BASICO_VACIO = "Basic Empty Weight:";
                o_GENM_PV_PREVALIDAR_AERONAVE.TXT_CERTIFICADO_MATRICULA = "Certificate of Registration:";
                o_GENM_PV_PREVALIDAR_AERONAVE.TXT_CERTIFICADO_AERONAVEGABILIDAD = "Certificate of Airworthiness:";
                o_GENM_PV_PREVALIDAR_AERONAVE.TXT_SEGURO_AERONAVE = "Aircraft Insurance:";
                o_GENM_PV_PREVALIDAR_AERONAVE.TXT_EMISION = "Date of Issue:";
                o_GENM_PV_PREVALIDAR_AERONAVE.TXT_VENCIMIENTO = "Due Date:";
                o_GENM_PV_PREVALIDAR_AERONAVE.TXT_BTN_REGISTRAR = "Save";
                o_GENM_PV_PREVALIDAR_AERONAVE.TXT_BTN_CANCELAR = "Cancel";
            }

            if (!DataUtil.NullString(Index).Trim().Equals(string.Empty))
                o_GENM_PV_PREVALIDAR_AERONAVE = new T_GENM_PV_PREVALIDAR_AERONAVE_LN().Prd_Det_Prevalidacion_Aeronave_Pv(o_GENM_PV_PREVALIDAR_AERONAVE);

            return PartialView("_EditarPrevalidacionAeronavePv", o_GENM_PV_PREVALIDAR_AERONAVE);
        }

        [UserSystem]
        public ActionResult PrevalidacionTripulantePv(string Index = "")
        {
            BEPrevalidacionPV o_BEPrevalidacionPV = new BEPrevalidacionPV();
            o_BEPrevalidacionPV.ID_USUARIO = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            o_BEPrevalidacionPV = new T_GENM_PV_PREVALIDAR_TIT_HAB_LN().Prd_Obtener_Perfil_Usuario(o_BEPrevalidacionPV);
            T_GENM_PV_PREVALIDAR_TRIPU o_GENM_PV_PREVALIDAR_TRIPU = new T_GENM_PV_PREVALIDAR_TRIPU();
            o_GENM_PV_PREVALIDAR_TRIPU.XID_PV_PREVALIDAR_TRIPU = Index;
            o_GENM_PV_PREVALIDAR_TRIPU.l_T_MAE_TIPO_LICENCIA = new T_MAE_TIPO_LICENCIA_LN().Prd_Select_Tipo_Licencia_Prevalidacion();
            o_GENM_PV_PREVALIDAR_TRIPU.l_T_GENM_PAIS = new T_GENM_PAIS_LN().Prd_Obtener_Lista_Pais_WCF();
            o_GENM_PV_PREVALIDAR_TRIPU.FLG_INGLES = o_BEPrevalidacionPV.FLG_INGLES;

            if (o_GENM_PV_PREVALIDAR_TRIPU.FLG_INGLES)
            {
                o_GENM_PV_PREVALIDAR_TRIPU.LEYENDA_NUEVO_TRIPULANTE = "New Crew Documentation";
                o_GENM_PV_PREVALIDAR_TRIPU.LEYENDA_ACTUALIZACION_TRIPULANTE = "Update Crew Member Documentation";
                o_GENM_PV_PREVALIDAR_TRIPU.LEYENDA_DATOS_GENERALES = "General Data:";
                o_GENM_PV_PREVALIDAR_TRIPU.TXT_PAIS_EMISION = "Country of Issue:";
                o_GENM_PV_PREVALIDAR_TRIPU.TXT_TIPO_LICENCIA = "License Type:";
                o_GENM_PV_PREVALIDAR_TRIPU.TXT_NUMERO_LICENCIA = "License number:";  
                o_GENM_PV_PREVALIDAR_TRIPU.TXT_NOMBRES = "Name:";
                o_GENM_PV_PREVALIDAR_TRIPU.TXT_APELLIDO_PATERNO = "Last name:";
                o_GENM_PV_PREVALIDAR_TRIPU.TXT_APELLIDO_MATERNO = "Additional last name:";
                o_GENM_PV_PREVALIDAR_TRIPU.TXT_LICENCIA = "License:";
                o_GENM_PV_PREVALIDAR_TRIPU.TXT_APTO_MEDICO = "Medical Apt:";
                o_GENM_PV_PREVALIDAR_TRIPU.TXT_COMPETENCIA_LINGUISTICA = "Linguistic Competence:";
                o_GENM_PV_PREVALIDAR_TRIPU.TXT_EMISION = "Date of Issue:";
                o_GENM_PV_PREVALIDAR_TRIPU.TXT_VENCIMIENTO = "Due Date:";
                o_GENM_PV_PREVALIDAR_TRIPU.TXT_BTN_REGISTRAR = "Save";
                o_GENM_PV_PREVALIDAR_TRIPU.TXT_BTN_CANCELAR = "Cancel";
            }

            if (!DataUtil.NullString(Index).Trim().Equals(string.Empty))
                o_GENM_PV_PREVALIDAR_TRIPU = new T_GENM_PV_PREVALIDAR_TRIPU_LN().Prd_Det_Prevalidacion_Tripulacion_Pv(o_GENM_PV_PREVALIDAR_TRIPU);

            return PartialView("_EditarPrevalidacionTripulantePv", o_GENM_PV_PREVALIDAR_TRIPU);
        }

        //PARA EL DETALLE DE LA PREVALIDACION
        [UserSystem]
        public ActionResult DetallePrevalidacionPV(BEPrevalidacionPV o_BEPrevalidacionPV)
        {
            o_BEPrevalidacionPV.ID_USUARIO = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            o_BEPrevalidacionPV = new T_GENM_PV_PREVALIDAR_TIT_HAB_LN().Prd_Obtener_Perfil_Usuario(o_BEPrevalidacionPV);

            if (o_BEPrevalidacionPV.FLG_INGLES)
            {
                o_BEPrevalidacionPV.LEYENDA_DETALLE_DOCUMENTACION = "Documentation Detail";
                o_BEPrevalidacionPV.LEYENDA_HISTORICO_DOCUMENTACION = "Documentation History";
                o_BEPrevalidacionPV.TXT_INFORMACION_SOLICITUD = "Application information";
            }
            return PartialView("_DetallePrevalidacionPV", o_BEPrevalidacionPV);
        }

        //PARA EL DETALLE DE LA PREVALIDACION
        [UserSystem]
        public ActionResult DetalleItemPrevalidacionPV(BEPrevalidacionPV o_BEPrevalidacionPV)
        {
            o_BEPrevalidacionPV.ID_USUARIO = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            o_BEPrevalidacionPV = new T_GENM_PV_PREVALIDAR_TIT_HAB_LN().Prd_Obtener_Perfil_Usuario(o_BEPrevalidacionPV);

            if (o_BEPrevalidacionPV.FLG_INGLES)
            {
                o_BEPrevalidacionPV.LEYENDA_DETALLE_DOCUMENTACION = "Documentation Detail";
                o_BEPrevalidacionPV.LEYENDA_HISTORICO_DOCUMENTACION = "Documentation History";
                o_BEPrevalidacionPV.TXT_INFORMACION_SOLICITUD = "Application information";
                o_BEPrevalidacionPV.LEYENDA_DETALLE_CERTIFICADO_MATRICULA = "Registration Certificate Detail";
                o_BEPrevalidacionPV.LEYENDA_DETALLE_CERTIFICADO_AERONAVEGABILIDAD = "Certificate of Airworthiness Detail";
                o_BEPrevalidacionPV.LEYENDA_DETALLE_SEGURO_AERONAVE = "Aircraft insurance Detail";
                o_BEPrevalidacionPV.LEYENDA_DETALLE_LICENCIA = "License Detail";
                o_BEPrevalidacionPV.LEYENDA_DETALLE_APTO_MEDICO = "Linguistic Competence Detail";
            }
            return PartialView("_DetalleItemPrevalidacionPV", o_BEPrevalidacionPV);
        }
        
        [UserSystem]
        [HttpPost]
        public JsonResult SavePrevalidacionTituloHabilitantePv(T_GENM_PV_PREVALIDAR_TIT_HAB objPrevalidacionTituloHabilitantePv, HttpPostedFileBase Documento_Adjunto)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result_correo;
            string Nombre_Archivo = "", Ruta_Archivo = "", message = "", AsuntoCorreo;
            
            try
            {
                if (!SaveArchivoFisico(Documento_Adjunto, objPrevalidacionTituloHabilitantePv.CORRELATIVO, (int)CategoriaPrevalidacion.TituloHabilitante, out Nombre_Archivo, out Ruta_Archivo, out message))
                {
                    lista.Add("*", "No se guardó el documento adjunto. Error: " + message);
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    objPrevalidacionTituloHabilitantePv.ID_USUARIO_SOLICITANTE = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objPrevalidacionTituloHabilitantePv.FLG_ESTADO = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;
                    objPrevalidacionTituloHabilitantePv.o_GEND_PV_PREVALIDAR_FILE.NOMBRE_REFERENCIAL = Documento_Adjunto.FileName;
                    objPrevalidacionTituloHabilitantePv.o_GEND_PV_PREVALIDAR_FILE.NOMBRE_FILE = Nombre_Archivo;
                    objPrevalidacionTituloHabilitantePv.o_GEND_PV_PREVALIDAR_FILE.RUTA_FILE = Ruta_Archivo;

                    if (DataUtil.NullString(objPrevalidacionTituloHabilitantePv.XID_PV_PREVALIDAR_TIT_HAB).Trim().Equals(string.Empty))
                    {
                        AsuntoCorreo = "Nueva Documentación para revisión";
                        objPrevalidacionTituloHabilitantePv.FEC_REG = Variables.FechaHoy;
                        objPrevalidacionTituloHabilitantePv.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_PV_PREVALIDAR_TIT_HAB_LN().Prd_Insert_Prevalidacion_Titulo_Habilitante_Pv(objPrevalidacionTituloHabilitantePv);
                    }
                    else
                    {
                        AsuntoCorreo = "Actualización de Documentación para revisión";
                        objPrevalidacionTituloHabilitantePv.FEC_ACT = Variables.FechaHoy;
                        objPrevalidacionTituloHabilitantePv.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_PV_PREVALIDAR_TIT_HAB_LN().Prd_Update_Prevalidacion_Titulo_Habilitante_Pv(objPrevalidacionTituloHabilitantePv);
                    }
                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        DeleteArchivoFisico(Ruta_Archivo);
                        lista.Add("*", result["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }

                    bool flg_correo = Convert.ToBoolean(Convert.ToInt16(ConfigurationManager.AppSettings["Flg_Correo"].ToString()));
                    if (flg_correo)
                    {
                        StringBuilder messageCorreo = new StringBuilder();
                        messageCorreo.Append("<p>Buen día Estimados Administradores, <br>");
                        messageCorreo.Append("Se les hace conocimiento que el día " + DataUtil.DateToStrDMY(objPrevalidacionTituloHabilitantePv.FEC_REG) + " se ha ingresado una solicitud de prevalidación por parte del operador " + VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL + ", adjutando el documento " + objPrevalidacionTituloHabilitantePv.CORRELATIVO + " de la categoría Titulo Habilitante, para su revisión por parte de la DGAC.");
                        CCorreo mail = new CCorreo();
                        result_correo = mail.EnviarArchivoAdjuntoMultiplesDestinatarios(result["Correo_Administradores"].ToString(), "", AsuntoCorreo, messageCorreo, "", "", "", null);

                        if (!(bool)result_correo["flag"])
                        {
                            lista.Add("*", "Se detectó un error al enviar el correo:" + result_correo["message"].ToString() + " (Solo ha afectado al envío del correo automático, el registro logró guardarse con éxito)");
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (result.ContainsKey("flag") && !Convert.ToBoolean(result["flag"]))
                    DeleteArchivoFisico(Ruta_Archivo);
                lista.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = lista
                }, JsonRequestBehavior.AllowGet);
            }
            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult SavePrevalidacionEspecificacionOperacionPv(T_GENM_PV_PREVALIDAR_OPSPECS objPrevalidacionEspecificacionOperacionPv, HttpPostedFileBase Documento_Adjunto)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();
            string Nombre_Archivo = "", Ruta_Archivo = "", message = "", AsuntoCorreo;
            string nombre_Formateado = Regex.Replace(objPrevalidacionEspecificacionOperacionPv.TIPO_AERONAVE.Replace("/", "-"), @"[^a-zA-Z0-9-]", "").ToUpper();

            try
            {
                if (!SaveArchivoFisico(Documento_Adjunto, nombre_Formateado, (int)CategoriaPrevalidacion.EspecificacionDeOperacion, out Nombre_Archivo, out Ruta_Archivo, out message))
                {
                    lista.Add("*", "No se guardó el documento adjunto. Error: " + message);
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    objPrevalidacionEspecificacionOperacionPv.ID_USUARIO_SOLICITANTE = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objPrevalidacionEspecificacionOperacionPv.FLG_ESTADO = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;
                    objPrevalidacionEspecificacionOperacionPv.o_GEND_PV_PREVALIDAR_FILE.NOMBRE_REFERENCIAL = Documento_Adjunto.FileName;
                    objPrevalidacionEspecificacionOperacionPv.o_GEND_PV_PREVALIDAR_FILE.NOMBRE_FILE = Nombre_Archivo;
                    objPrevalidacionEspecificacionOperacionPv.o_GEND_PV_PREVALIDAR_FILE.RUTA_FILE = Ruta_Archivo;

                    if (DataUtil.NullString(objPrevalidacionEspecificacionOperacionPv.XID_PV_PREVALIDAR_OPSPECS).Trim().Equals(string.Empty))
                    {
                        AsuntoCorreo = "Nueva Documentación para revisión";
                        objPrevalidacionEspecificacionOperacionPv.FEC_REG = Variables.FechaHoy;
                        objPrevalidacionEspecificacionOperacionPv.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_PV_PREVALIDAR_OPSPECS_LN().Prd_Insert_Prevalidacion_Especificacion_Operacion_Pv(objPrevalidacionEspecificacionOperacionPv);
                    }
                    else
                    {
                        AsuntoCorreo = "Actualización de Documentación para revisión";
                        objPrevalidacionEspecificacionOperacionPv.FEC_ACT = Variables.FechaHoy;
                        objPrevalidacionEspecificacionOperacionPv.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_PV_PREVALIDAR_OPSPECS_LN().Prd_Update_Prevalidacion_Especificacion_Operacion_Pv(objPrevalidacionEspecificacionOperacionPv);
                    }
                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        DeleteArchivoFisico(Ruta_Archivo);
                        lista.Add("*", result["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }

                    bool flg_correo = Convert.ToBoolean(Convert.ToInt16(ConfigurationManager.AppSettings["Flg_Correo"].ToString()));
                    if (flg_correo)
                    {
                        StringBuilder messageCorreo = new StringBuilder();
                        messageCorreo.Append("<p>Buen día Estimados Administradores, <br>");
                        messageCorreo.Append("Se les hace conocimiento que el día " + DataUtil.DateToStrDMY(objPrevalidacionEspecificacionOperacionPv.FEC_REG) + " se ha ingresado una solicitud de prevalidación por parte del operador " + VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL + ", adjutando el documento " + objPrevalidacionEspecificacionOperacionPv.TIPO_AERONAVE + " de la categoría Especificaciones de Operación, para su revisión por parte de la DGAC.");
                        CCorreo mail = new CCorreo();
                        result_correo = mail.EnviarArchivoAdjuntoMultiplesDestinatarios(result["Correo_Administradores"].ToString(), "", AsuntoCorreo, messageCorreo, "", "", "", null);

                        if (!(bool)result_correo["flag"])
                        {
                            lista.Add("*", "Se detectó un error al enviar el correo:" + result_correo["message"].ToString() + " (Solo ha afectado al envío del correo automático, el registro logró guardarse con éxito)");
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (result.ContainsKey("flag") && !Convert.ToBoolean(result["flag"]))
                    DeleteArchivoFisico(Ruta_Archivo);
                lista.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = lista
                }, JsonRequestBehavior.AllowGet);
            }
            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult SavePrevalidacionAeronavePv(T_GENM_PV_PREVALIDAR_AERONAVE objPrevalidacionAeronavePv, HttpPostedFileBase Certificado_Matricula, HttpPostedFileBase Certificado_Aeronavegabilidad, HttpPostedFileBase Seguro)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();
            string Nombre_Archivo = "", Ruta_Archivo = "", message = "", AsuntoCorreo;
            string nombre_Formateado = Regex.Replace(objPrevalidacionAeronavePv.MATRICULA.Replace("/", "-"), @"[^a-zA-Z0-9-]", "").ToUpper() + "-CERT_MATRICULA";

            try
            {
                if (!SaveArchivoFisico(Certificado_Matricula, nombre_Formateado, (int)CategoriaPrevalidacion.Aeronave, out Nombre_Archivo, out Ruta_Archivo, out message))
                {
                    lista.Add("*", "No se guardó el documento adjunto: Certificado de matrícula");
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    objPrevalidacionAeronavePv.o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.NOMBRE_REFERENCIAL = Certificado_Matricula.FileName;
                    objPrevalidacionAeronavePv.o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.NOMBRE_FILE = Nombre_Archivo;
                    objPrevalidacionAeronavePv.o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.RUTA_FILE = Ruta_Archivo;
                    nombre_Formateado = Regex.Replace(objPrevalidacionAeronavePv.MATRICULA.Replace("/", "-"), @"[^a-zA-Z0-9-]", "").ToUpper() + "-CERT_AERONAVEGABILIDAD";

                    if (!SaveArchivoFisico(Certificado_Aeronavegabilidad, nombre_Formateado, (int)CategoriaPrevalidacion.Aeronave, out Nombre_Archivo, out Ruta_Archivo, out message))
                    {
                        DeleteArchivoFisico(objPrevalidacionAeronavePv.o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.RUTA_FILE);
                        lista.Add("*", "No se guardó el documento adjunto: Certificado de aeronavegabilidad");
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        objPrevalidacionAeronavePv.o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.NOMBRE_REFERENCIAL = Certificado_Aeronavegabilidad.FileName;
                        objPrevalidacionAeronavePv.o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.NOMBRE_FILE = Nombre_Archivo;
                        objPrevalidacionAeronavePv.o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.RUTA_FILE = Ruta_Archivo;
                        nombre_Formateado = Regex.Replace(objPrevalidacionAeronavePv.MATRICULA.Replace("/", "-"), @"[^a-zA-Z0-9-]", "").ToUpper() + "-SEGURO";

                        if (!SaveArchivoFisico(Seguro, nombre_Formateado, (int)CategoriaPrevalidacion.Aeronave, out Nombre_Archivo, out Ruta_Archivo, out message))
                        {
                            DeleteArchivoFisico(objPrevalidacionAeronavePv.o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.RUTA_FILE);
                            DeleteArchivoFisico(objPrevalidacionAeronavePv.o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.RUTA_FILE);
                            lista.Add("*", "No se guardó el documento adjunto: Competencia_Linguistica de la aeronave");
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
                        }
                        else
                        {
                            //objPrevalidacionTituloHabilitantePv.NOMBRE_RAZON_SOCIAL = DataUtil.NullString(VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL).Trim().Equals(string.Empty) ? VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO : VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL;
                            objPrevalidacionAeronavePv.o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.NOMBRE_REFERENCIAL = Seguro.FileName;
                            objPrevalidacionAeronavePv.o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.NOMBRE_FILE = Nombre_Archivo;
                            objPrevalidacionAeronavePv.o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.RUTA_FILE = Ruta_Archivo;
                            objPrevalidacionAeronavePv.ID_USUARIO_SOLICITANTE = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            objPrevalidacionAeronavePv.FLG_ESTADO = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;

                            if (Convert.ToInt16(CShrapEncryption.DecryptString(objPrevalidacionAeronavePv.XID_PV_ESTADO_PREVALIDACION, VariablesWeb.AuthKey)) == 1)
                            {
                                AsuntoCorreo = "Nueva Documentación para revisión";
                                objPrevalidacionAeronavePv.FEC_REG = Variables.FechaHoy;
                                objPrevalidacionAeronavePv.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                result = new T_GENM_PV_PREVALIDAR_AERONAVE_LN().Prd_Inserta_Prevalidacion_Aeronave_Pv(objPrevalidacionAeronavePv);
                            }
                            else
                            {
                                AsuntoCorreo = "Actualización de Documentación para revisión";
                                objPrevalidacionAeronavePv.FEC_ACT = Variables.FechaHoy;
                                objPrevalidacionAeronavePv.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                result = new T_GENM_PV_PREVALIDAR_AERONAVE_LN().Prd_Update_Prevalidacion_Aeronave_Pv(objPrevalidacionAeronavePv);
                            }
                            if (!Convert.ToBoolean(result["flag"]))
                            {
                                DeleteArchivoFisico(objPrevalidacionAeronavePv.o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.RUTA_FILE);
                                DeleteArchivoFisico(objPrevalidacionAeronavePv.o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.RUTA_FILE);
                                DeleteArchivoFisico(Ruta_Archivo);
                                lista.Add("*", result["message"].ToString());
                                return Json(new
                                {
                                    rpta = false,
                                    errores = lista
                                }, JsonRequestBehavior.AllowGet);
                            }

                            bool flg_correo = Convert.ToBoolean(Convert.ToInt16(ConfigurationManager.AppSettings["Flg_Correo"].ToString()));
                            if (flg_correo)
                            {
                                StringBuilder messageCorreo = new StringBuilder();
                                messageCorreo.Append("<p>Buen día Estimados Administradores, <br>");
                                messageCorreo.Append("Se les hace conocimiento que el día " + DataUtil.DateToStrDMY(objPrevalidacionAeronavePv.FEC_REG) + " se ha ingresado una solicitud de prevalidación por parte del operador " + VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL + ", adjutando la aeronave con matrícula " + objPrevalidacionAeronavePv.MATRICULA + " de la categoría Flota de Aeronaves, para su revisión por parte de la DGAC. ");
                                CCorreo mail = new CCorreo();
                                result_correo = mail.EnviarArchivoAdjuntoMultiplesDestinatarios(result["Correo_Administradores"].ToString(), "", AsuntoCorreo, messageCorreo, "", "", "", null);

                                if (!(bool)result_correo["flag"])
                                {
                                    lista.Add("*", "Se detectó un error al enviar el correo:" + result_correo["message"].ToString() + " (Solo ha afectado al envío del correo automático, el registro logró guardarse con éxito)");
                                    return Json(new
                                    {
                                        rpta = false,
                                        errores = lista
                                    }, JsonRequestBehavior.AllowGet);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (result.ContainsKey("flag") && !Convert.ToBoolean(result["flag"]))
                {
                    DeleteArchivoFisico(objPrevalidacionAeronavePv.o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.RUTA_FILE);
                    DeleteArchivoFisico(objPrevalidacionAeronavePv.o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.RUTA_FILE);
                    DeleteArchivoFisico(objPrevalidacionAeronavePv.o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.RUTA_FILE);
                }               
                lista.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = lista
                }, JsonRequestBehavior.AllowGet);
            }
            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult SavePrevalidacionTripulantePv(T_GENM_PV_PREVALIDAR_TRIPU objPrevalidacionTripulantePv, HttpPostedFileBase Licencia, HttpPostedFileBase Apto_Medico, HttpPostedFileBase Competencia_Linguistica)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();
            string Nombre_Archivo = "", Ruta_Archivo = "", message = "", AsuntoCorreo;
            string nombre_Formateado = Regex.Replace(objPrevalidacionTripulantePv.NUMERO_LICENCIA.Replace("/", "-"), @"[^a-zA-Z0-9-]", "").ToUpper() + "_" + objPrevalidacionTripulantePv.NOMBRE.ToUpper() + "_" + objPrevalidacionTripulantePv.APELLIDO_PATERNO.ToUpper() + "-LICENCIA";

            try
            {
                if (!SaveArchivoFisico(Licencia, nombre_Formateado, (int)CategoriaPrevalidacion.PersonalAeronautico, out Nombre_Archivo, out Ruta_Archivo, out message))
                {
                    lista.Add("*", "No se guardó el documento adjunto: Certificado de matrícula");
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    objPrevalidacionTripulantePv.o_GEND_PV_PREVALIDAR_FILE_LICENCIA.NOMBRE_REFERENCIAL = Licencia.FileName;
                    objPrevalidacionTripulantePv.o_GEND_PV_PREVALIDAR_FILE_LICENCIA.NOMBRE_FILE = Nombre_Archivo;
                    objPrevalidacionTripulantePv.o_GEND_PV_PREVALIDAR_FILE_LICENCIA.RUTA_FILE = Ruta_Archivo;
                    nombre_Formateado = Regex.Replace(objPrevalidacionTripulantePv.NUMERO_LICENCIA.Replace("/", "-"), @"[^a-zA-Z0-9-]", "").ToUpper() + "_" + objPrevalidacionTripulantePv.NOMBRE.ToUpper() + "_" + objPrevalidacionTripulantePv.APELLIDO_PATERNO.ToUpper() + "-APTO_MEDICO";

                    if (!SaveArchivoFisico(Apto_Medico, nombre_Formateado, (int)CategoriaPrevalidacion.PersonalAeronautico, out Nombre_Archivo, out Ruta_Archivo, out message))
                    {
                        DeleteArchivoFisico(objPrevalidacionTripulantePv.o_GEND_PV_PREVALIDAR_FILE_LICENCIA.RUTA_FILE);
                        lista.Add("*", "No se guardó el documento adjunto: Certificado de aeronavegabilidad");
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        objPrevalidacionTripulantePv.o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.NOMBRE_REFERENCIAL = Apto_Medico.FileName;
                        objPrevalidacionTripulantePv.o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.NOMBRE_FILE = Nombre_Archivo;
                        objPrevalidacionTripulantePv.o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.RUTA_FILE = Ruta_Archivo;
                        nombre_Formateado = Regex.Replace(objPrevalidacionTripulantePv.NUMERO_LICENCIA.Replace("/", "-"), @"[^a-zA-Z0-9-]", "").ToUpper() + "_" + objPrevalidacionTripulantePv.NOMBRE.ToUpper() + "_" + objPrevalidacionTripulantePv.APELLIDO_PATERNO.ToUpper() + "-COMP_LINGUISTICA";

                        if (!SaveArchivoFisico(Competencia_Linguistica, nombre_Formateado, (int)CategoriaPrevalidacion.PersonalAeronautico, out Nombre_Archivo, out Ruta_Archivo, out message))
                        {
                            DeleteArchivoFisico(objPrevalidacionTripulantePv.o_GEND_PV_PREVALIDAR_FILE_LICENCIA.RUTA_FILE);
                            DeleteArchivoFisico(objPrevalidacionTripulantePv.o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.RUTA_FILE);
                            lista.Add("*", "No se guardó el documento adjunto: Competencia_Linguistica de la aeronave");
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
                        }
                        else
                        {
                            //objPrevalidacionTituloHabilitantePv.NOMBRE_RAZON_SOCIAL = DataUtil.NullString(VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL).Trim().Equals(string.Empty) ? VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO : VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL;
                            objPrevalidacionTripulantePv.o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.NOMBRE_REFERENCIAL = Competencia_Linguistica.FileName;
                            objPrevalidacionTripulantePv.o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.NOMBRE_FILE = Nombre_Archivo;
                            objPrevalidacionTripulantePv.o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.RUTA_FILE = Ruta_Archivo;
                            objPrevalidacionTripulantePv.ID_USUARIO_SOLICITANTE = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            objPrevalidacionTripulantePv.FLG_ESTADO = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;

                            if (DataUtil.NullString(objPrevalidacionTripulantePv.XID_PV_PREVALIDAR_TRIPU).Trim().Equals(string.Empty))
                            {
                                AsuntoCorreo = "Nueva Documentación para revisión";
                                objPrevalidacionTripulantePv.FEC_REG = Variables.FechaHoy;
                                objPrevalidacionTripulantePv.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                result = new T_GENM_PV_PREVALIDAR_TRIPU_LN().Prd_Insert_Prevalidacion_Tripulacion_Pv(objPrevalidacionTripulantePv);
                            }
                            else
                            {
                                AsuntoCorreo = "Actualización de Documentación para revisión";
                                objPrevalidacionTripulantePv.FEC_ACT = Variables.FechaHoy;
                                objPrevalidacionTripulantePv.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                result = new T_GENM_PV_PREVALIDAR_TRIPU_LN().Prd_Update_Prevalidacion_Tripulacion_Pv(objPrevalidacionTripulantePv);
                            }
                            if (!Convert.ToBoolean(result["flag"]))
                            {
                                DeleteArchivoFisico(objPrevalidacionTripulantePv.o_GEND_PV_PREVALIDAR_FILE_LICENCIA.RUTA_FILE);
                                DeleteArchivoFisico(objPrevalidacionTripulantePv.o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.RUTA_FILE);
                                DeleteArchivoFisico(Ruta_Archivo);
                                lista.Add("*", result["message"].ToString());
                                return Json(new
                                {
                                    rpta = false,
                                    errores = lista
                                }, JsonRequestBehavior.AllowGet);
                            }

                            bool flg_correo = Convert.ToBoolean(Convert.ToInt16(ConfigurationManager.AppSettings["Flg_Correo"].ToString()));
                            if (flg_correo)
                            {
                                StringBuilder messageCorreo = new StringBuilder();
                                messageCorreo.Append("<p>Buen día Estimados Administradores, <br>");
                                messageCorreo.Append("Se les hace conocimiento que el día " + DataUtil.DateToStrDMY(objPrevalidacionTripulantePv.FEC_REG) + " se ha ingresado una solicitud de prevalidación por parte del operador " + VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL + ", adjutando al personal con licencia No. " + objPrevalidacionTripulantePv.NUMERO_LICENCIA + " de la categoría Personal Aeronáutico, para su revisión por parte de la DGAC. ");
                                CCorreo mail = new CCorreo();
                                result_correo = mail.EnviarArchivoAdjuntoMultiplesDestinatarios(result["Correo_Administradores"].ToString(), "", AsuntoCorreo, messageCorreo, "", "", "", null);

                                if (!(bool)result_correo["flag"])
                                {
                                    lista.Add("*", "Se detectó un error al enviar el correo:" + result_correo["message"].ToString() + " (Solo ha afectado al envío del correo automático, el registro logró guardarse con éxito)");
                                    return Json(new
                                    {
                                        rpta = false,
                                        errores = lista
                                    }, JsonRequestBehavior.AllowGet);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (result.ContainsKey("flag") && !Convert.ToBoolean(result["flag"]))
                {
                    DeleteArchivoFisico(objPrevalidacionTripulantePv.o_GEND_PV_PREVALIDAR_FILE_LICENCIA.RUTA_FILE);
                    DeleteArchivoFisico(objPrevalidacionTripulantePv.o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.RUTA_FILE);
                    DeleteArchivoFisico(objPrevalidacionTripulantePv.o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.RUTA_FILE);
                }               
                lista.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = lista
                }, JsonRequestBehavior.AllowGet);
            }
            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public bool SaveArchivoFisico(HttpPostedFileBase Documento_Adjunto, string Descripcion, int CategoriaAPrevalidar, out string Nombre_Documentacion_Fisico, out string Ruta_Documentacion, out string message)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta_prevalidacion_titulo_habilitante = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaPrevalidacionTituloHabilitante"];
                string carpeta_prevalidacion_especificacion_operacion = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaPrevalidacionEspecificacionOperacion"];
                string carpeta_prevalidacion_aeronave = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaPrevalidacionAeronave"];
                string carpeta_prevalidacion_personal_aeronautico = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaPrevalidacionPersonalAeronautico"];

                string guidString = Guid.NewGuid().ToString();

                if (Documento_Adjunto == null)
                {
                    Nombre_Documentacion_Fisico = "";
                    Ruta_Documentacion = "";
                }
                else
                {
                    string RutaDocumento = "";
                    if (CategoriaAPrevalidar == (int)CategoriaPrevalidacion.TituloHabilitante)
                        RutaDocumento = @"\\" + server + @"\" + carpeta_prevalidacion_titulo_habilitante;

                    if (CategoriaAPrevalidar == (int)CategoriaPrevalidacion.EspecificacionDeOperacion)
                        RutaDocumento = @"\\" + server + @"\" + carpeta_prevalidacion_especificacion_operacion;

                    if (CategoriaAPrevalidar == (int)CategoriaPrevalidacion.Aeronave)
                        RutaDocumento = @"\\" + server + @"\" + carpeta_prevalidacion_aeronave;

                    if (CategoriaAPrevalidar == (int)CategoriaPrevalidacion.PersonalAeronautico)
                        RutaDocumento = @"\\" + server + @"\" + carpeta_prevalidacion_personal_aeronautico;

                    string ExtensionDocumento = Path.GetExtension(Documento_Adjunto.FileName);
                    string NombreArchivo = Descripcion + "_" + DateTime.Now.ToString("yyyyMMddTHHmmss") + ExtensionDocumento;

                    if (!System.IO.Directory.Exists(RutaDocumento))
                        System.IO.Directory.CreateDirectory(RutaDocumento);

                    RutaDocumento = RutaDocumento + @"\" + NombreArchivo;

                    if (!System.IO.File.Exists(RutaDocumento))
                        Documento_Adjunto.SaveAs(RutaDocumento);
                    else
                    {
                        DeleteArchivoFisico(RutaDocumento);
                        Documento_Adjunto.SaveAs(RutaDocumento);
                    }

                    Ruta_Documentacion = RutaDocumento;
                    Nombre_Documentacion_Fisico = NombreArchivo;
                }
                message = "Correcto";
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                Nombre_Documentacion_Fisico = "";
                Ruta_Documentacion = "";
                return false;
            }
        }

        [HttpGet]
        public JsonResult GetInfoTripulante(string XID_TIPO_LICENCIA, string NUMERO_LICENCIA)
        {
            bool valido = true;
            T_GENM_PV_PREVALIDAR_TRIPU o_GENM_PV_PREVALIDAR_TRIPU;
            
            try
            {
                o_GENM_PV_PREVALIDAR_TRIPU = new T_GENM_PV_PREVALIDAR_TRIPU_LN().Prd_Obtener_Info_Tripulante_A_Prevalidar(XID_TIPO_LICENCIA, NUMERO_LICENCIA);

                if (o_GENM_PV_PREVALIDAR_TRIPU.OUT_FLG_RESULT == "0")
                {
                    return Json(new
                    {
                        rpta = !valido,
                        errores = o_GENM_PV_PREVALIDAR_TRIPU.OUT_MESSAGE,
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception E)
            {
                return Json(new
                {
                    rpta = !valido,
                    errores = "Error no controlado, por favor envíe una captura de pantalla de esta ventana al personal responsable de la DGAC:<br>" + E.ToString(),
                }, JsonRequestBehavior.AllowGet);
            }
            return Json(new
            {
                rpta = valido,
                errores = "",
                dato = o_GENM_PV_PREVALIDAR_TRIPU,
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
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

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult AgregarMatriculaAeronave(List<string> l_matricula, string matricula = "", bool flg_ingles = false)
        {
            bool valido = true;
            Dictionary<string, object> lista = new Dictionary<string, object>();
            string mensaje;

            if (matricula == "")
            {
                mensaje = (!flg_ingles) ? "Escriba una matrícula para agregarla a la lista." : "Enter a registration to add it to the list.";
                lista.Add("*", mensaje);
                return Json(new
                {
                    rpta = !valido,
                    errores = lista
                }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                if (!DataUtil.IsValidMatriculaAeronave(matricula))
                {
                    mensaje = (!flg_ingles) ? "La matrícula no es valida." : "The registration is not valid.";
                    lista.Add("*", mensaje);
                    return Json(new
                    {
                        rpta = !valido,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    if (l_matricula == null)
                    {
                        l_matricula = new List<string>();
                        //if (l_matricula.Count == 0)
                            l_matricula.Add(matricula.ToUpper());
                        //else
                        //    l_matricula.Add(" | " + matricula.ToUpper());
                    }
                    else
                    {
                        if (l_matricula.Contains(matricula.ToUpper()))
                        {
                            mensaje = (!flg_ingles) ? "La matrícula ya fue incluida." : "Registration has already been included.";
                            lista.Add("*", mensaje);
                            return Json(new
                            {
                                rpta = !valido,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
                        }
                        else
                        {
                            //if (l_matricula.Count == 0)
                                l_matricula.Add(matricula.ToUpper());
                            //else
                            //    l_matricula.Add(" | " + matricula.ToUpper());
                            ////l_matricula.Add(matricula.ToUpper());
                        }
                    }
                }
            }
            return Json(new
            {
                rpta = valido,
                matricula = l_matricula
            }, JsonRequestBehavior.AllowGet); ; ;
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult EliminarMatriculaAeronave(List<string> l_matricula, string matricula = "", bool flg_ingles = false)
        {
            bool valido = true;
            Dictionary<string, object> lista = new Dictionary<string, object>();
            string mensaje;

            if (matricula == "")
            {
                mensaje = (!flg_ingles) ? "Escriba una matrícula para eliminar." : "Enter a registration to delete.";
                lista.Add("*", mensaje);
                return Json(new
                {
                    rpta = !valido,
                    errores = lista
                }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                if (l_matricula == null)
                {
                    mensaje = (!flg_ingles) ? "La lista se encuentra vacía." : "The list is empty.";
                    lista.Add("*", mensaje);
                    return Json(new
                    {
                        rpta = !valido,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    if (!l_matricula.Contains(matricula.ToUpper()))
                    {
                        mensaje = (!flg_ingles) ? "La matrícula ingresada no esta en la lista." : "The registration number entered is not on the list.";
                        lista.Add("*", mensaje);
                        return Json(new
                        {
                            rpta = !valido,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        l_matricula.Remove(matricula.ToUpper());
                    }
                }
            }
            return Json(new
            {
                rpta = valido,
                matricula = l_matricula
            }, JsonRequestBehavior.AllowGet); ; ;
        }

        [UserSystem]
        public ActionResult File_Titulo_Habilitante(string FILE = "")
        {
            string Server = WebConfigurationManager.AppSettings["ServidorArchivos"];
            string Path = Server + @"\" + WebConfigurationManager.AppSettings["CarpetaPrevalidacionTituloHabilitante"];
            string ContentType = "application/pdf";
            return Download(Path, FILE, ContentType);
        }
        [UserSystem]
        public ActionResult File_Especificacion_Operacion(string FILE = "")
        {
            string Server = WebConfigurationManager.AppSettings["ServidorArchivos"];
            string Path = Server + @"\" + WebConfigurationManager.AppSettings["CarpetaPrevalidacionEspecificacionOperacion"];
            string ContentType = "application/pdf";
            return Download(Path, FILE, ContentType);
        }

        public ActionResult File_Aeronave(string FILE = "")
        {
            string Server = WebConfigurationManager.AppSettings["ServidorArchivos"];
            string Path = Server + @"\" + WebConfigurationManager.AppSettings["CarpetaPrevalidacionAeronave"];
            string ContentType = "application/pdf";
            return Download(Path, FILE, ContentType);
        }

        [UserSystem]
        public ActionResult File_Personal_Aeronautico(string FILE = "")
        {
            string Server = WebConfigurationManager.AppSettings["ServidorArchivos"];
            string Path = Server + @"\" + WebConfigurationManager.AppSettings["CarpetaPrevalidacionPersonalAeronautico"];
            string ContentType = "application/pdf";
            return Download(Path, FILE, ContentType);
        }

        public ActionResult Download(string Server, string Filename, string ContentType, string defaultFilename = "")
        {
            string Path = @"\\" + Server + @"\" + Filename;

            if (System.IO.File.Exists(Path))
            {
                return File(Path, ContentType);
            }
            else
            {
                if (String.IsNullOrEmpty(defaultFilename))
                {
                    return HttpNotFound();
                }
                else
                {
                    return File(@"\\" + Server + @"\" + defaultFilename, ContentType);
                }
            }
        }

        [UserSystem]
        [HttpPost]
        public ActionResult DerivarPrevalidacionPV(BEPrevalidacionPV o_BEPrevalidacionPV)
        {
            o_BEPrevalidacionPV.l_MAE_PV_AREA_EVALUACION  = new T_MAE_PV_AREA_EVALUACION_LN().Prd_Pagina_Area_Evaluacion("", 1, 100);
            o_BEPrevalidacionPV.l_GENM_PV_AUTOR_EVALUACION = new List<T_GENM_PV_AUTOR_EVALUACION>();
            o_BEPrevalidacionPV.FECHA_DERIVACION = Variables.FechaHoy.ToString("dd/MM/yyyy");
            return PartialView("_DerivarPrevalidacionPV", o_BEPrevalidacionPV);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListaColaboradores(String idAreaEvaluacion)
        {
            List<T_GENM_PV_AUTOR_EVALUACION> l_Colaboradores = new T_GENM_PV_AUTOR_EVALUACION_LN().Prd_Pagina_Autor_Evaluacion(idAreaEvaluacion, "", 1, 100);
            return Json(new { l_Colaboradores = l_Colaboradores }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public JsonResult SaveDerivacionPrevalidacion(BEPrevalidacionPV o_BEPrevalidacionPV/*, T_GENM_PV_DERIVACION_PREVALID o_GENM_PV_DERIVACION_PREVALID, List<T_MAE_AREA_EVALUACION_AUT> L_Area*/)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (o_BEPrevalidacionPV.CATEGORIA == "TITULO HABILITANTE")
                    o_BEPrevalidacionPV.ID_CATEGORIA = (int)CategoriaPrevalidacion.TituloHabilitante;
                if (o_BEPrevalidacionPV.CATEGORIA == "ESPECIFICACIONES DE OPERACION")
                    o_BEPrevalidacionPV.ID_CATEGORIA = (int)CategoriaPrevalidacion.EspecificacionDeOperacion;
                if (o_BEPrevalidacionPV.CATEGORIA == "INFORMACION DE LA FLOTA DE AERONAVES")
                    o_BEPrevalidacionPV.ID_CATEGORIA = (int)CategoriaPrevalidacion.Aeronave;
                if (o_BEPrevalidacionPV.CATEGORIA == "PERSONAL AERONAUTICO")
                    o_BEPrevalidacionPV.ID_CATEGORIA = (int)CategoriaPrevalidacion.PersonalAeronautico;
                
                o_BEPrevalidacionPV.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_BEPrevalidacionPV.FEC_REG = Variables.FechaHoy;

                var xEleDerivacion = new XElement("ROW",
                from emp in o_BEPrevalidacionPV.l_GENM_PV_DERIVACION_PREVALID
                select new XElement("T_GENM_PV_DERIVACION_PREVALID",
                                new XElement("ID_PV_DERIVACION_PREVALID", 0),
                                new XElement("ID_PERSONA_JURIDICA", CShrapEncryption.DecryptString(o_BEPrevalidacionPV.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey)),
                                new XElement("ID_USUARIO_SOLICITANTE", CShrapEncryption.DecryptString(o_BEPrevalidacionPV.XID_USUARIO_SOLICITANTE, VariablesWeb.AuthKey)),
                                new XElement("ID_USUARIO_ORIGEN", VariablesWeb.oT_Genm_Usuario.ID_USUARIO),                                
                                new XElement("ID_PV_AREA_EVALUACION", (emp.XID_PV_AREA_EVALUACION == null || DataUtil.NullString(emp.XID_PV_AREA_EVALUACION).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(emp.XID_PV_AREA_EVALUACION, VariablesWeb.AuthKey)),
                                new XElement("ID_USUARIO_DESTINO", (emp.XID_USUARIO_DESTINO == null || DataUtil.NullString(emp.XID_USUARIO_DESTINO).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(emp.XID_USUARIO_DESTINO, VariablesWeb.AuthKey)),
                                new XElement("ID_PV_CAT_PREVALI_TIPO_ADJ", (emp.XID_PV_CAT_PREVALI_TIPO_ADJ == null || DataUtil.NullString(emp.XID_PV_CAT_PREVALI_TIPO_ADJ).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(emp.XID_PV_CAT_PREVALI_TIPO_ADJ, VariablesWeb.AuthKey)),
                                new XElement("ID_PV_PREVALIDAR_FILE", (emp.XID_PV_PREVALIDAR_FILE == null || DataUtil.NullString(emp.XID_PV_PREVALIDAR_FILE).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(emp.XID_PV_PREVALIDAR_FILE, VariablesWeb.AuthKey)),                        
                                new XElement("OBSERVACION_DERIVACION", emp.OBSERVACION_DERIVACION.ToUpper())
                            ));

                result = new T_GENM_PV_DERIVACION_PREVALID_LN().Prd_Inserta_Derivacion_Origen(o_BEPrevalidacionPV, xEleDerivacion);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }

                bool flg_correo = Convert.ToBoolean(Convert.ToInt16(ConfigurationManager.AppSettings["Flg_Correo"].ToString()));
                if (flg_correo && Convert.ToBoolean(result["flag"]))
                {
                    for (int i = 1; i <= o_BEPrevalidacionPV.l_GENM_PV_DERIVACION_PREVALID.Count(); i++)
                    {
                        string tipoAdjunto = result["Tipo_Adjunto_" + i].ToString();
                        string nombreInspector = result["Nombre_Insp_" + i].ToString();
                        string correoInspector = result["Nombre_Correo_" + i].ToString();
                        StringBuilder messageCorreo = new StringBuilder();
                        messageCorreo.Append("<p>Buen día Estimad@ " + nombreInspector + ", <br>");
                        messageCorreo.Append("Se hace conocimiento que el día " + DataUtil.DateToStrDMY(o_BEPrevalidacionPV.FEC_REG) + " se le ha asignado la prevalidación de la documentación " + tipoAdjunto + ", correspondiente a la Categoría " + o_BEPrevalidacionPV.CATEGORIA + ", dicha documentación la usará el operador " + o_BEPrevalidacionPV.NOMBRE_RAZON_SOCIAL + " para poder solicitar permisos de vuelo.");
                        CCorreo mail = new CCorreo();
                        result_correo = mail.EnviarArchivoAdjunto(correoInspector, result["Usuario_Correo_Admin"].ToString(), "Nueva Revisión Asignada", messageCorreo, "", "", "", null);

                        if (!(bool)result_correo["flag"])
                        {
                            lista.Add("*", "Se detectó un error al enviar el correo." + result_correo["message"].ToString());
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
                        }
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
            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult AtenderDerivacion(T_GENM_PV_DERIVACION_PREVALID o_GENM_PV_DERIVACION_PREVALID/*string xid_proceso_certificacion = "", string xid_certif_reunines = "", string xid_designacion_reunion = ""*/)
        {
            BEPrevalidacionPV o_BEPrevalidacionPV = new BEPrevalidacionPV();
            o_BEPrevalidacionPV.ID_USUARIO = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            o_BEPrevalidacionPV.FLG_PERFIL_PREVALIDACION_OPERADOR = false;
            o_BEPrevalidacionPV.XID_PV_DERIVACION_PREVALID = o_GENM_PV_DERIVACION_PREVALID.XID_PV_DERIVACION_PREVALID;
            o_GENM_PV_DERIVACION_PREVALID = new T_GENM_PV_DERIVACION_PREVALID_LN().Prd_Obtener_Detalle_Documentacion_Derivada(o_GENM_PV_DERIVACION_PREVALID);
 
            if (!o_GENM_PV_DERIVACION_PREVALID.FLG_ATENDIDO)
            {
                o_GENM_PV_DERIVACION_PREVALID.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_GENM_PV_DERIVACION_PREVALID.FEC_RECEPCION = DateTime.Now;
                o_GENM_PV_DERIVACION_PREVALID.FEC_RESPUESTA = DateTime.Now;
               
                if (o_GENM_PV_DERIVACION_PREVALID.ESTADO_PREVALIDACION == null)
                    o_GENM_PV_DERIVACION_PREVALID.ESTADO_PREVALIDACION = "";
            }         
            
            if(!o_GENM_PV_DERIVACION_PREVALID.FLG_VISTO)
                new T_GENM_PV_DERIVACION_PREVALID_LN().Prd_Recepcionar_Derivacion(o_GENM_PV_DERIVACION_PREVALID);

            o_GENM_PV_DERIVACION_PREVALID.l_MAE_PV_ESTADO_PREVALIDACION = new T_MAE_PV_ESTADO_PREVALIDACION_LN().Prd_Select_Estado_Prevalidacion_Derivacion_Pv();
            o_GENM_PV_DERIVACION_PREVALID.l_GENM_PV_PREVALIDAR_TIT_HAB = new T_GENM_PV_PREVALIDAR_TIT_HAB_LN().Prd_Select_Prevalidacion_Titulo_Habilitante_Pv(o_BEPrevalidacionPV);
            o_GENM_PV_DERIVACION_PREVALID.l_GENM_PAIS = new T_GENM_PAIS_LN().prd_select_pais();
            o_GENM_PV_DERIVACION_PREVALID.l_T_GENM_FABRICANTE_PA = new T_GENM_FABRICANTE_PA_LN().prd_select_fabricante_pa();
            o_GENM_PV_DERIVACION_PREVALID.l_T_MAE_MODELO_TIPO_AERONAVE_PA = new T_MAE_MODELO_TIPO_AERONAVE_PA_LN().prd_sel_modelo_tip_aeroanve();
            o_GENM_PV_DERIVACION_PREVALID.l_T_MAE_TIPO_LICENCIA = new T_MAE_TIPO_LICENCIA_LN().Prd_Select_Tipo_Licencia_Prevalidacion();
            o_GENM_PV_DERIVACION_PREVALID.l_T_MAE_SITUACION_AERONAVE_PA = new T_MAE_SITUACION_AERONAVE_PA_LN().prd_sel_situac_aeronave_pa();


            int categoria = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_GENM_PV_DERIVACION_PREVALID.XID_PV_CATEGORIA_PREVALIDAR.Trim(), VariablesWeb.AuthKey));

            if (categoria == 1)
                o_GENM_PV_DERIVACION_PREVALID.l_GEND_PV_CAT_PREVALI_TIPO_ADJ = new T_GEND_PV_CAT_PREVALI_TIPO_ADJ_LN().Prd_Select_Categoria_Prevalidacion_Tipo_Adjunto((int)CategoriaPrevalidacion.TituloHabilitante);
            if (categoria == 2)
                o_GENM_PV_DERIVACION_PREVALID.l_GEND_PV_CAT_PREVALI_TIPO_ADJ = new T_GEND_PV_CAT_PREVALI_TIPO_ADJ_LN().Prd_Select_Categoria_Prevalidacion_Tipo_Adjunto((int)CategoriaPrevalidacion.EspecificacionDeOperacion);
            if (categoria == 3)
                o_GENM_PV_DERIVACION_PREVALID.l_GEND_PV_CAT_PREVALI_TIPO_ADJ = new T_GEND_PV_CAT_PREVALI_TIPO_ADJ_LN().Prd_Select_Categoria_Prevalidacion_Tipo_Adjunto((int)CategoriaPrevalidacion.Aeronave);
            if (categoria == 4)
                o_GENM_PV_DERIVACION_PREVALID.l_GEND_PV_CAT_PREVALI_TIPO_ADJ = new T_GEND_PV_CAT_PREVALI_TIPO_ADJ_LN().Prd_Select_Categoria_Prevalidacion_Tipo_Adjunto((int)CategoriaPrevalidacion.PersonalAeronautico);

            return PartialView("_AtenderDerivacionPV", o_GENM_PV_DERIVACION_PREVALID);
        }

         [UserSystemAttribute]
        public JsonResult SaveRespuestaDerivacion(T_GENM_PV_DERIVACION_PREVALID o_GENM_PV_DERIVACION_PREVALID/*, T_GENM_PV_DERIVACION_PREVALID o_GENM_PV_DERIVACION_PREVALID, List<T_MAE_AREA_EVALUACION_AUT> L_Area*/)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                o_GENM_PV_DERIVACION_PREVALID.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_GENM_PV_DERIVACION_PREVALID.FEC_RESPUESTA = DateTime.Now;

                if (!o_GENM_PV_DERIVACION_PREVALID.FLG_ATENDIDO)
                    result = new T_GENM_PV_DERIVACION_PREVALID_LN().Prd_Inserta_Derivacion_Respuesta(o_GENM_PV_DERIVACION_PREVALID);
                else
                    result = null;
                
                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }

                bool flg_correo = Convert.ToBoolean(Convert.ToInt16(ConfigurationManager.AppSettings["Flg_Correo"].ToString()));
                if (flg_correo && Convert.ToBoolean(result["flag"]) && Convert.ToString(result["Notificar_Por_Correo"]) != "0")
                {
                    StringBuilder messageCorreo = new StringBuilder();
                    messageCorreo.Append("<p>Buen día Estimad@ Operador " + o_GENM_PV_DERIVACION_PREVALID.NOMBRE_RAZON_SOCIAL + ", <br>");
                    
                    if(Convert.ToString(result["Notificar_Por_Correo"]) == "1")
                        messageCorreo.Append("Se hace conocimiento que el día " + DataUtil.DateToStrDMY(o_GENM_PV_DERIVACION_PREVALID.FEC_RESPUESTA) + " el especialista " + result["Nombre_Inspector"].ToString() + " ha dado respuesta de la documentación " + o_GENM_PV_DERIVACION_PREVALID.TIPO_ADJUNTO + ", correspondiente a la Categoría " + o_GENM_PV_DERIVACION_PREVALID.CATEGORIA + ", ingrese a <a href='https://siidgac.mtc.gob.pe/' target='_blank'>https://siidgac.mtc.gob.pe/</a> con su cuenta de usuario para obtener mayor información.");

                    if (Convert.ToString(result["Notificar_Por_Correo"]) == "2")
                        messageCorreo.Append("Se hace conocimiento que el día " + DataUtil.DateToStrDMY(o_GENM_PV_DERIVACION_PREVALID.FEC_RESPUESTA) + " el especialista " + result["Nombre_Inspector"].ToString() + " ha dado respuesta de la aeronave con Matrícula " + o_GENM_PV_DERIVACION_PREVALID.MATRICULA + ", correspondiente a la Categoría " + o_GENM_PV_DERIVACION_PREVALID.CATEGORIA + ", ingrese a <a href='https://siidgac.mtc.gob.pe/' target='_blank'>https://siidgac.mtc.gob.pe/</a> con su cuenta de usuario para obtener mayor información.");

                    if (Convert.ToString(result["Notificar_Por_Correo"]) == "3")
                        messageCorreo.Append("Se hace conocimiento que el día " + DataUtil.DateToStrDMY(o_GENM_PV_DERIVACION_PREVALID.FEC_RESPUESTA) + " el especialista " + result["Nombre_Inspector"].ToString() + " ha dado respuesta del tripulante " + o_GENM_PV_DERIVACION_PREVALID.NOMBRE + " " + o_GENM_PV_DERIVACION_PREVALID.APELLIDO_PATERNO + " con numero de licencia " + o_GENM_PV_DERIVACION_PREVALID.NUMERO_LICENCIA + ", correspondiente a la Categoría " + o_GENM_PV_DERIVACION_PREVALID.CATEGORIA + ", ingrese a <a href='https://siidgac.mtc.gob.pe/' target='_blank'>https://siidgac.mtc.gob.pe/</a> con su cuenta de usuario para obtener mayor información.");
                   
                    CCorreo mail = new CCorreo();
                    result_correo = mail.EnviarArchivoAdjunto(result["Correo_Operador"].ToString(), result["Usuario_Correo_Admin_E_Insp"].ToString(), "DOCUMENTACIÓN " + o_GENM_PV_DERIVACION_PREVALID.TIPO_ADJUNTO + " REVISADA", messageCorreo, "", "", "", null);

                    if (!(bool)result_correo["flag"])
                    {
                        lista.Add("*", "Se detectó un error al enviar el correo." + result_correo["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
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
            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }
    }
}