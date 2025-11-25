using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;


namespace PDGAC_Integrado.Controllers
{
    public class InspeccionController : Controller
    {
        //
        // GET: /Inspeccion/

        [UserSystem]
        public ActionResult Inspeccion(string IDINSPECCION = "", string ID_ACTIVIDAD = "", bool FLG_OFICIO = false)
        {
            ViewBag.flgRegistroOficio = FLG_OFICIO;
            int ID_CARGO = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCARGO, VariablesWeb.AuthKey));
            ViewData["XCARGO"] = ID_CARGO;
            int id_cordinacion_tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            ViewData["XCOORDINACION_TECNICA"] = id_cordinacion_tecnica;
            T_GENM_INSPECCION o_GENM_INSPECCION = null;

            IDINSPECCION = new T_GENM_INSPECCION_LN().prd_dato_Id_Inspeccion(ID_ACTIVIDAD);
            T_GEND_ACTIVIDAD_DS Actividad = new T_GEND_ACTIVIDAD_DS_LN().prd_get_actividad_ds(ID_ACTIVIDAD);

            //T_MAE_ANO o_Cierre = new T_MAE_ANO();
            //o_Cierre = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_get_cierre_pv(Actividad.ID_ANO, Actividad.ID_MES);

            //if (o_Cierre.FLG_CIERRE)
            //{
            //    if (IDINSPECCION.Trim().Equals(string.Empty))
            //    {
            //        if (o_Cierre.o_T_MAE_CIERRE_PV == null)
            //        {
            //            ViewBag.MensajeFechaCierre = "No se ha configurado una fecha de cierre para este período. Comuníquese con CTSIG.";
            //            return PartialView("_MensajeCierre");
            //        }
            //        else if (o_Cierre.o_T_MAE_CIERRE_PV.FECHA_CIERRE.Date < DateTime.Now.Date)
            //        {
            //            ViewBag.MensajeFechaCierre = "La fecha de cierre (" + o_Cierre.o_T_MAE_CIERRE_PV.FECHA_CIERRE.Date.ToString("dd/MM/yyyy") + ") ya ha pasado. No puede registrar la inspección.";
            //            return PartialView("_MensajeCierre");
            //        }
            //    }
            //}

            


            string Nombre_Inspector = Actividad.NOMBRE_COMPLETO;

            //ViewData["XPAIS_"] = CShrapEncryption.EncryptString(Id_Pais.ToString(), VariablesWeb.AuthKey).ToString();


            /* Inspeccion Base*/
            if (!IDINSPECCION.Trim().Equals(string.Empty))
            {
                string ID_INSPECCION_BASE = new T_GENM_INSPECCION_LN().prd_get_inspeccion_base(IDINSPECCION);
                ViewData["XINSPECCION_BASE"] = ID_INSPECCION_BASE;
            }
            /* Inspeccion Base */

            /* levantamiento y extension*/
            int Valida_Discrepancia = new T_GENM_DOCUMENTO_DISCREPANCIA_LN().prd_select_valida_discrepancia(IDINSPECCION);
            ViewData["XVALID_DISCREP"] = Valida_Discrepancia;

            int Valida_Doc_Discrepancia = new T_GENM_DOCUMENTO_DISCREPANCIA_LN().prd_select_valida_doc_discrep(IDINSPECCION);
            ViewData["XVALID_DOC_DISCREP"] = Valida_Doc_Discrepancia;

            string Id_Lenvantamiento = Convert.ToString((int)UtilFactoria.EnumTipDocDiscrepancia.Levantamiento);
            string Id_Extension = Convert.ToString((int)UtilFactoria.EnumTipDocDiscrepancia.Extension);

            ViewData["XLEVATAMIENTO"] = CShrapEncryption.EncryptString(Id_Lenvantamiento.Trim(), VariablesWeb.AuthKey).ToString();
            ViewData["XEXTENSION"] = CShrapEncryption.EncryptString(Id_Extension.Trim(), VariablesWeb.AuthKey).ToString();
            /*Fin levantamiento y extension*/

            string id_aerodromo = Convert.ToString((int)UtilFactoria.EnumInspeccionTipoLugar.Id_Aerodromo);
            string id_helipuerto = Convert.ToString((int)UtilFactoria.EnumInspeccionTipoLugar.Id_Helipuerto);
            string id_ubigeo = Convert.ToString((int)UtilFactoria.EnumInspeccionTipoLugar.Id_Ubigeo);
            string id_ciudad = Convert.ToString((int)UtilFactoria.EnumInspeccionTipoLugar.Id_Ciudad_Actual);
            string id_extranjero = Convert.ToString((int)UtilFactoria.EnumInspeccionTipoLugar.Id_Lugar_Extranjero);

            ViewData["XCB_ID_AERODROMO"] = CShrapEncryption.EncryptString(id_aerodromo.Trim(), VariablesWeb.AuthKey).ToString();
            ViewData["XCB_ID_HELIPUERTO"] = CShrapEncryption.EncryptString(id_helipuerto.Trim(), VariablesWeb.AuthKey).ToString();
            ViewData["XCB_ID_UBIGEO"] = CShrapEncryption.EncryptString(id_ubigeo.Trim(), VariablesWeb.AuthKey).ToString();
            ViewData["XCB_ID_CIUDAD_ACTUAL"] = CShrapEncryption.EncryptString(id_ciudad.Trim(), VariablesWeb.AuthKey).ToString();
            ViewData["XCB_ID_LUGAR_EXTRANJERO"] = CShrapEncryption.EncryptString(id_extranjero.Trim(), VariablesWeb.AuthKey).ToString();

            /*Sin Empresa*/
            string Id_SinEmpresa = Convert.ToString((int)UtilFactoria.EnumSinEmpresa.IdSinEmpresa);
            ViewData["XSINEMPRESA"] = CShrapEncryption.EncryptString(Id_SinEmpresa.Trim(), VariablesWeb.AuthKey).ToString();
            /**/
            if (Actividad.ID_TIPO_ACTIVIDAD_DS == (int)EnumTipoActividad.Id_Programada ||
                Actividad.ID_TIPO_ACTIVIDAD_DS == (int)EnumTipoActividad.Id_NoProgramada ||
                Actividad.ID_TIPO_ACTIVIDAD_DS == (int)EnumTipoActividad.Id_Complementaria)
            {

                if (IDINSPECCION.Trim().Equals(string.Empty))
                {
                    o_GENM_INSPECCION = new T_GENM_INSPECCION();
                    o_GENM_INSPECCION.XINSPECCION = IDINSPECCION;
                    o_GENM_INSPECCION.XFLG_VALIDAR = "0";
                    o_GENM_INSPECCION.FLG_SATISFACTORIA = true;
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS = new T_GEND_ACTIVIDAD_DS_LN().prd_detalle_actividas_ds(ID_ACTIVIDAD);
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.DESC_ANO = Actividad.DESC_ANO;
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.ID_MES = Actividad.ID_MES;
                    //o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_CIUDAD = CShrapEncryption.DecryptString(Actividad.XID_CIUDAD.Trim(), VariablesWeb.AuthKey);
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_CIUDAD = Actividad.XID_CIUDAD.Trim();
                    o_GENM_INSPECCION.T_GENM_INSPECTORES = new T_GENM_INSPECTOR_LN().prd_sel_inspector_cordtec_ds(id_cordinacion_tecnica);
                    o_GENM_INSPECCION.XID_INSPECTOR_OTRO = new T_GEND_ACTIVIDAD_DS_LN().prd_inspectores_x_base(id_cordinacion_tecnica, o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_TIPO_ACTIVIDAD_DS, o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_ACTIVIDAD_DS);
                    ViewBag.ListaInspector = new T_GEND_ACTIVIDAD_DS_LN().prd_inspector_x_base(id_cordinacion_tecnica, o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_TIPO_ACTIVIDAD_DS, o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_ACTIVIDAD_DS);
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.NOMBRE_INSPECTOR = Nombre_Inspector;

                    if (id_cordinacion_tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || id_cordinacion_tecnica == (int)EnumCoordinacionTecnica.Operaciones || id_cordinacion_tecnica == (int)EnumCoordinacionTecnica.Financiera)
                    {
                        ViewBag.ListaInspectorRegistra = o_GENM_INSPECCION.T_GENM_INSPECTORES;
                        o_GENM_INSPECCION.XINSPECTOR_REGISTRA = CShrapEncryption.EncryptString(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR.Trim(), VariablesWeb.AuthKey);
                    }
                    

                }
                else
                {
                    o_GENM_INSPECCION = new T_GENM_INSPECCION();
                    o_GENM_INSPECCION.XINSPECCION = IDINSPECCION;
                    o_GENM_INSPECCION = new T_GENM_INSPECCION_LN().prd_detalle_Inspeccion(o_GENM_INSPECCION);
                    o_GENM_INSPECCION.XID_OFICIO_INSP = new T_GENM_OFICIO_INSPECCION_LN().prd_dato_Id_Oficio(o_GENM_INSPECCION.XINSPECCION);
                    o_GENM_INSPECCION.NUM_OFI_PV = new T_GENM_OFICIO_INSPECCION_LN().prd_get_Numero_Oficio_PV(o_GENM_INSPECCION.XINSPECCION);
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.DESC_ANO = Actividad.DESC_ANO;
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.ID_MES = Actividad.ID_MES;
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.DESC_TIPO_ACTIVIDAD = "Editar Inspección " + o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.DESC_TIPO_ACTIVIDAD;
                    o_GENM_INSPECCION.T_GENM_INSPECTORES = new T_GENM_INSPECTOR_LN().prd_sel_inspector_cordtec_ds(id_cordinacion_tecnica);
                    o_GENM_INSPECCION.XID_INSPECTOR_OTRO = new T_GEND_ACTIVIDAD_DS_LN().prd_inspectores_x_base(id_cordinacion_tecnica, o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_TIPO_ACTIVIDAD_DS, o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_ACTIVIDAD_DS);
                    ViewBag.ListaInspector = new T_GEND_ACTIVIDAD_DS_LN().prd_inspector_x_base(id_cordinacion_tecnica, o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_TIPO_ACTIVIDAD_DS, o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_ACTIVIDAD_DS);
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_CIUDAD = Actividad.XID_CIUDAD.Trim();
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.NOMBRE_INSPECTOR = Nombre_Inspector;

                    if (id_cordinacion_tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || id_cordinacion_tecnica == (int)EnumCoordinacionTecnica.Operaciones || id_cordinacion_tecnica == (int)EnumCoordinacionTecnica.Financiera)
                    {
                        ViewBag.ListaInspectorRegistra = o_GENM_INSPECCION.T_GENM_INSPECTORES;
                    }
                    
                    

                }

                LlenarCombos(o_GENM_INSPECCION);
                ViewBag.ListaMatricula = new T_GENM_BANDEJA_LN().prd_sel_per_juri_razon_social(o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_PERSONA_JURIDICA);
                switch (id_cordinacion_tecnica)
                {
                    
                    case ((int)EnumCoordinacionTecnica.Aeronavegavilidad): return PartialView("_AeroNavegavilidad", o_GENM_INSPECCION);
                    case ((int)EnumCoordinacionTecnica.AVSEC): return PartialView("_Avsec", o_GENM_INSPECCION);
                    case ((int)EnumCoordinacionTecnica.NavegacionAerea): return PartialView("_NavegacionAerea", o_GENM_INSPECCION);
                    case ((int)EnumCoordinacionTecnica.Aerodromos): return PartialView("_Aerodromos", o_GENM_INSPECCION);
                    case ((int)EnumCoordinacionTecnica.Operaciones): return PartialView("_Operaciones", o_GENM_INSPECCION);
                    case ((int)EnumCoordinacionTecnica.Financiera): return PartialView("_Financiera", o_GENM_INSPECCION);
                    default: return PartialView("_AeroNavegavilidad", o_GENM_INSPECCION);
                    
                }
            }
            else
            {
                return PartialView("CalendarActividadInstor", Actividad);
            }
        }

        [UserSystem]
        public ActionResult InspeccionUlti(string IDINSPECCION = "", string ID_ACTIVIDAD = "", bool FLG_OFICIO = false)
        {
            ViewBag.flgRegistroOficio = FLG_OFICIO;
            int ID_CARGO = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCARGO, VariablesWeb.AuthKey));
            ViewData["XCARGO"] = ID_CARGO;
            int id_cordinacion_tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            ViewData["XCOORDINACION_TECNICA"] = id_cordinacion_tecnica;
            T_GENM_INSPECCION o_GENM_INSPECCION = null;

            IDINSPECCION = new T_GENM_INSPECCION_LN().prd_dato_Id_Inspeccion(ID_ACTIVIDAD);
            T_GEND_ACTIVIDAD_DS Actividad = new T_GEND_ACTIVIDAD_DS_LN().prd_get_actividad_ds(ID_ACTIVIDAD);

            string Nombre_Inspector = Actividad.NOMBRE_COMPLETO;

            //ViewData["XPAIS_"] = CShrapEncryption.EncryptString(Id_Pais.ToString(), VariablesWeb.AuthKey).ToString();


            /* Inspeccion Base*/
            if (!IDINSPECCION.Trim().Equals(string.Empty))
            {
                string ID_INSPECCION_BASE = new T_GENM_INSPECCION_LN().prd_get_inspeccion_base(IDINSPECCION);
                ViewData["XINSPECCION_BASE"] = ID_INSPECCION_BASE;
            }
            /* Inspeccion Base */

            /* levantamiento y extension*/
            int Valida_Discrepancia = new T_GENM_DOCUMENTO_DISCREPANCIA_LN().prd_select_valida_discrepancia(IDINSPECCION);
            ViewData["XVALID_DISCREP"] = Valida_Discrepancia;

            int Valida_Doc_Discrepancia = new T_GENM_DOCUMENTO_DISCREPANCIA_LN().prd_select_valida_doc_discrep(IDINSPECCION);
            ViewData["XVALID_DOC_DISCREP"] = Valida_Doc_Discrepancia;

            string Id_Lenvantamiento = Convert.ToString((int)UtilFactoria.EnumTipDocDiscrepancia.Levantamiento);
            string Id_Extension = Convert.ToString((int)UtilFactoria.EnumTipDocDiscrepancia.Extension);

            ViewData["XLEVATAMIENTO"] = CShrapEncryption.EncryptString(Id_Lenvantamiento.Trim(), VariablesWeb.AuthKey).ToString();
            ViewData["XEXTENSION"] = CShrapEncryption.EncryptString(Id_Extension.Trim(), VariablesWeb.AuthKey).ToString();
            /*Fin levantamiento y extension*/

            string id_aerodromo = Convert.ToString((int)UtilFactoria.EnumInspeccionTipoLugar.Id_Aerodromo);
            string id_helipuerto = Convert.ToString((int)UtilFactoria.EnumInspeccionTipoLugar.Id_Helipuerto);
            string id_ubigeo = Convert.ToString((int)UtilFactoria.EnumInspeccionTipoLugar.Id_Ubigeo);
            string id_ciudad = Convert.ToString((int)UtilFactoria.EnumInspeccionTipoLugar.Id_Ciudad_Actual);

            ViewData["XCB_ID_AERODROMO"] = CShrapEncryption.EncryptString(id_aerodromo.Trim(), VariablesWeb.AuthKey).ToString();
            ViewData["XCB_ID_HELIPUERTO"] = CShrapEncryption.EncryptString(id_helipuerto.Trim(), VariablesWeb.AuthKey).ToString();
            ViewData["XCB_ID_UBIGEO"] = CShrapEncryption.EncryptString(id_ubigeo.Trim(), VariablesWeb.AuthKey).ToString();
            ViewData["XCB_ID_CIUDAD_ACTUAL"] = CShrapEncryption.EncryptString(id_ciudad.Trim(), VariablesWeb.AuthKey).ToString();

            /*Sin Empresa*/
            string Id_SinEmpresa = Convert.ToString((int)UtilFactoria.EnumSinEmpresa.IdSinEmpresa);
            ViewData["XSINEMPRESA"] = CShrapEncryption.EncryptString(Id_SinEmpresa.Trim(), VariablesWeb.AuthKey).ToString();
            /**/
            if (Actividad.ID_TIPO_ACTIVIDAD_DS == (int)EnumTipoActividad.Id_Programada ||
                Actividad.ID_TIPO_ACTIVIDAD_DS == (int)EnumTipoActividad.Id_NoProgramada ||
                Actividad.ID_TIPO_ACTIVIDAD_DS == (int)EnumTipoActividad.Id_Complementaria)
            {

                if (IDINSPECCION.Trim().Equals(string.Empty))
                {
                    o_GENM_INSPECCION = new T_GENM_INSPECCION();
                    o_GENM_INSPECCION.XINSPECCION = IDINSPECCION;
                    o_GENM_INSPECCION.XFLG_VALIDAR = "0";
                    o_GENM_INSPECCION.FLG_SATISFACTORIA = true;
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS = new T_GEND_ACTIVIDAD_DS_LN().prd_detalle_actividas_ds(ID_ACTIVIDAD);
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.DESC_ANO = Actividad.DESC_ANO;
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.ID_MES = Actividad.ID_MES;
                    //o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_CIUDAD = CShrapEncryption.DecryptString(Actividad.XID_CIUDAD.Trim(), VariablesWeb.AuthKey);
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_CIUDAD = Actividad.XID_CIUDAD.Trim();
                    o_GENM_INSPECCION.T_GENM_INSPECTORES = new T_GENM_INSPECTOR_LN().prd_sel_inspector_cordtec_ds(id_cordinacion_tecnica);
                    o_GENM_INSPECCION.XID_INSPECTOR_OTRO = new T_GEND_ACTIVIDAD_DS_LN().prd_inspectores_x_base(id_cordinacion_tecnica, o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_TIPO_ACTIVIDAD_DS, o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_ACTIVIDAD_DS);
                    ViewBag.ListaInspector = new T_GEND_ACTIVIDAD_DS_LN().prd_inspector_x_base(id_cordinacion_tecnica, o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_TIPO_ACTIVIDAD_DS, o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_ACTIVIDAD_DS);
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.NOMBRE_INSPECTOR = Nombre_Inspector;
                }
                else
                {
                    o_GENM_INSPECCION = new T_GENM_INSPECCION();
                    o_GENM_INSPECCION.XINSPECCION = IDINSPECCION;
                    o_GENM_INSPECCION = new T_GENM_INSPECCION_LN().prd_detalle_Inspeccion(o_GENM_INSPECCION);
                    o_GENM_INSPECCION.XID_OFICIO_INSP = new T_GENM_OFICIO_INSPECCION_LN().prd_dato_Id_Oficio(o_GENM_INSPECCION.XINSPECCION);
                    o_GENM_INSPECCION.NUM_OFI_PV = new T_GENM_OFICIO_INSPECCION_LN().prd_get_Numero_Oficio_PV(o_GENM_INSPECCION.XINSPECCION);
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.DESC_ANO = Actividad.DESC_ANO;
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.ID_MES = Actividad.ID_MES;
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.DESC_TIPO_ACTIVIDAD = "Editar Inspección " + o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.DESC_TIPO_ACTIVIDAD;
                    o_GENM_INSPECCION.T_GENM_INSPECTORES = new T_GENM_INSPECTOR_LN().prd_sel_inspector_cordtec_ds(id_cordinacion_tecnica);
                    o_GENM_INSPECCION.XID_INSPECTOR_OTRO = new T_GEND_ACTIVIDAD_DS_LN().prd_inspectores_x_base(id_cordinacion_tecnica, o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_TIPO_ACTIVIDAD_DS, o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_ACTIVIDAD_DS);
                    ViewBag.ListaInspector = new T_GEND_ACTIVIDAD_DS_LN().prd_inspector_x_base(id_cordinacion_tecnica, o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_TIPO_ACTIVIDAD_DS, o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_ACTIVIDAD_DS);
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_CIUDAD = Actividad.XID_CIUDAD.Trim();
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.NOMBRE_INSPECTOR = Nombre_Inspector;                    
                }

                LlenarCombos(o_GENM_INSPECCION);
                ViewBag.ListaMatricula = new T_GENM_BANDEJA_LN().prd_sel_per_juri_razon_social(o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_PERSONA_JURIDICA);
                switch (id_cordinacion_tecnica)
                {
                    
                    case ((int)EnumCoordinacionTecnica.Aeronavegavilidad): return PartialView("_CTAeronavegabilidad", o_GENM_INSPECCION);
                    case ((int)EnumCoordinacionTecnica.AVSEC): return PartialView("_Avsec", o_GENM_INSPECCION);
                    case ((int)EnumCoordinacionTecnica.NavegacionAerea): return PartialView("_NavegacionAerea", o_GENM_INSPECCION);
                    case ((int)EnumCoordinacionTecnica.Aerodromos): return PartialView("_Aerodromos", o_GENM_INSPECCION);
                    case ((int)EnumCoordinacionTecnica.Operaciones): return PartialView("_Operaciones", o_GENM_INSPECCION);
                    default: return PartialView("_CTAeronavegabilidad", o_GENM_INSPECCION);

                }
            }
            else
            {
                return PartialView("CalendarActividadInstor", Actividad);
            }
        }

        [UserSystem]
        public ActionResult InspeccionNoProgramada(string XID_PERSONA_JURIDICA = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_GIRO = "", string XID_ANO = "", int ID_MES = 0, string XID_DIRECCION_COORDINACION = "", int ID_HABILITACION = 0, string DESC_ANO = "", string XID_AERODROMO = "", string XID_HELIPUERTO = "", string XCIUDAD = "", string XID_HABILITACION = "", string XDES_RAZON_SOCIAL = "", string XID_GIROS = "", string XID_HABILITACIONES = "", bool FLG_OFICIO = false)
        {
            //int Id_Anio = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(XID_ANO, VariablesWeb.AuthKey));
            //T_MAE_ANO o_Cierre = new T_MAE_ANO();
            //o_Cierre = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_get_cierre_pv(Id_Anio, ID_MES);

            //if (o_Cierre.FLG_CIERRE)
            //{
            //    if (o_Cierre.o_T_MAE_CIERRE_PV == null)
            //    {
            //        ViewBag.MensajeFechaCierre = "No se ha configurado una fecha de cierre para este período. Comuníquese con CTSIG.";
            //        return PartialView("_MensajeCierre");
            //    }
            //    else if (o_Cierre.o_T_MAE_CIERRE_PV.FECHA_CIERRE.Date < DateTime.Now.Date)
            //    {
            //        ViewBag.MensajeFechaCierre = "La fecha de cierre (" + o_Cierre.o_T_MAE_CIERRE_PV.FECHA_CIERRE.Date.ToString("dd/MM/yyyy") + ") ya ha pasado. No puede registrar la inspección.";
            //        return PartialView("_MensajeCierre");
            //    }
            //}

            

            


            ViewBag.flgRegistroOficio = FLG_OFICIO;
            int Id_NoProgramada = (int)UtilFactoria.EnumTipoActividad.Id_NoProgramada;
            ViewData["XTIPOACTIVIDAD_"] = Id_NoProgramada;

            int ID_CARGO = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCARGO, VariablesWeb.AuthKey));
            ViewData["XCARGO"] = ID_CARGO;

            int id_cordinacion_tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            ViewData["XCOORDINACION_TECNICA"] = id_cordinacion_tecnica;
            //string descr_giro = new T_GENM_INSPECCION_LN().prd_dato_desc_Giro(ID_GIRO.ToString());

            T_GENM_INSPECCION o_GENM_INSPECCION = null;

            string IDINSPECCION = " ";

            int idinspector = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
            ViewData["XINSPECTOR"] = idinspector;

            /* Inspeccion Base*/
            if (!IDINSPECCION.Trim().Equals(string.Empty))
            {
                string ID_INSPECCION_BASE = new T_GENM_INSPECCION_LN().prd_get_inspeccion_base(IDINSPECCION);
                ViewData["XINSPECCION_BASE"] = ID_INSPECCION_BASE;
            }
            /* Inspeccion Base */

            /* levantamiento y extension*/
            int Valida_Discrepancia = new T_GENM_DOCUMENTO_DISCREPANCIA_LN().prd_select_valida_discrepancia(IDINSPECCION);
            ViewData["XVALID_DISCREP"] = Valida_Discrepancia;

            int Valida_Doc_Discrepancia = new T_GENM_DOCUMENTO_DISCREPANCIA_LN().prd_select_valida_doc_discrep(IDINSPECCION);
            ViewData["XVALID_DOC_DISCREP"] = Valida_Doc_Discrepancia;

            string Id_Lenvantamiento = Convert.ToString((int)UtilFactoria.EnumTipDocDiscrepancia.Levantamiento);
            string Id_Extension = Convert.ToString((int)UtilFactoria.EnumTipDocDiscrepancia.Extension);

            ViewData["XLEVATAMIENTO"] = CShrapEncryption.EncryptString(Id_Lenvantamiento.Trim(), VariablesWeb.AuthKey).ToString();
            ViewData["XEXTENSION"] = CShrapEncryption.EncryptString(Id_Extension.Trim(), VariablesWeb.AuthKey).ToString();
            /*Fin levantamiento y extension*/

            string id_aerodromo = Convert.ToString((int)UtilFactoria.EnumInspeccionTipoLugar.Id_Aerodromo);
            string id_helipuerto = Convert.ToString((int)UtilFactoria.EnumInspeccionTipoLugar.Id_Helipuerto);
            string id_ubigeo = Convert.ToString((int)UtilFactoria.EnumInspeccionTipoLugar.Id_Ubigeo);
            string id_ciudad = Convert.ToString((int)UtilFactoria.EnumInspeccionTipoLugar.Id_Ciudad_Actual);

            ViewData["XCB_ID_AERODROMO"] = CShrapEncryption.EncryptString(id_aerodromo.Trim(), VariablesWeb.AuthKey).ToString();
            ViewData["XCB_ID_HELIPUERTO"] = CShrapEncryption.EncryptString(id_helipuerto.Trim(), VariablesWeb.AuthKey).ToString();
            ViewData["XCB_ID_UBIGEO"] = CShrapEncryption.EncryptString(id_ubigeo.Trim(), VariablesWeb.AuthKey).ToString();
            ViewData["XCB_ID_CIUDAD_ACTUAL"] = CShrapEncryption.EncryptString(id_ciudad.Trim(), VariablesWeb.AuthKey).ToString();

            ViewBag.ListaMatricula = new List<T_GENM_BANDEJA>();
            //Motivo tipo inspeccion plan de vigilancia "1"
            ViewBag.ListarTipoInspeccion = new List<T_MAE_TIPO_INSPECCION>();


            if (IDINSPECCION.Trim().Equals(string.Empty))
            {
                o_GENM_INSPECCION = new T_GENM_INSPECCION();
                o_GENM_INSPECCION.T_GENM_INSPECTORES = new List<T_GENM_INSPECTOR>();
                o_GENM_INSPECCION.XINSPECCION = IDINSPECCION;
                o_GENM_INSPECCION.FLG_SATISFACTORIA = true;

                if( id_cordinacion_tecnica == (int)UtilFactoria.EnumCoordinacionTecnica.AVSEC)
                {
                    T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_det_activi_avsec_ds();
                    o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
                    o_Actividad.ID_MES = ID_MES;
                    o_Actividad.XID_ANO = XID_ANO;
                    o_Actividad.DESC_ANO = DESC_ANO;
                    o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
                    ViewBag.ListaPersonaJuridica = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_emp_giro_por_lugar_avsec_a(CShrapEncryption.EncryptString(XCIUDAD, VariablesWeb.AuthKey), VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, XID_PERSONA_JURIDICA, XID_GIRO, XID_HABILITACION);
                    ViewData["XCOMBO_PERSONA_JUR"] = XID_PERSONA_JURIDICA;
                    o_Actividad.XID_CIUDAD = CShrapEncryption.EncryptString(XCIUDAD.Trim(), VariablesWeb.AuthKey);
                    o_Actividad.XID_GIRO = CShrapEncryption.EncryptString(XID_GIRO.Trim(), VariablesWeb.AuthKey);
                    o_Actividad.XID_HABILITACION = CShrapEncryption.EncryptString(XID_HABILITACION.Trim(), VariablesWeb.AuthKey);

                    
                    o_Actividad.ID_AERODROMO = 0;
                    o_Actividad.ID_HELIPUERTO = 0;
                    o_Actividad.XID_AERODROMO = "";
                    o_Actividad.XID_HELIPUERTO = "";
                    
                    ViewData["XID_AERODROMO_JUR"] = XID_AERODROMO;
                    ViewData["XID_HELIPUERTO_JUR"] = XID_HELIPUERTO;
                    o_Actividad.XID_ESTADO_ACTIVIDAD = CShrapEncryption.EncryptString("2", VariablesWeb.AuthKey);
                    
                    //ViewBag.ListaGiro = new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_giro(XID_GIRO);
                    
                    //o_Actividad.DESC_GIRO = descr_giro;

                    List<T_GENM_CIUDAD> l_t_genm_ciudad = new List<T_GENM_CIUDAD>();
                    l_t_genm_ciudad = new T_GENM_CIUDAD_LN().prd_select_pais_ciudad_ds();
                    l_t_genm_ciudad = l_t_genm_ciudad.Where(p => p.XID_CIUDAD == Convert.ToInt32(XCIUDAD.Trim())).ToList();
                    o_Actividad.DESC_CIUDAD = l_t_genm_ciudad[0].DESCRIPCION;

                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS = o_Actividad;
                }
                else if (id_cordinacion_tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || id_cordinacion_tecnica == (int)EnumCoordinacionTecnica.Operaciones || id_cordinacion_tecnica == (int)EnumCoordinacionTecnica.Financiera)
                {
                    T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_det_actividad_ds();
                    o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
                    //o_Actividad.ID_GIRO = ID_GIRO;
                    //o_Actividad.XID_GIRO = CShrapEncryption.EncryptString(ID_GIRO.ToString(), VariablesWeb.AuthKey);
                    o_Actividad.ID_MES = ID_MES;
                    o_Actividad.XID_ANO = XID_ANO;
                    o_Actividad.ID_HABILITACION = ID_HABILITACION;
                    o_Actividad.XID_HABILITACION = CShrapEncryption.EncryptString(ID_HABILITACION.ToString(), VariablesWeb.AuthKey);
                    o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
                    o_Actividad.ID_AERODROMO = 0;
                    o_Actividad.ID_HELIPUERTO = 0;
                    o_Actividad.XID_AERODROMO = "";
                    o_Actividad.XID_HELIPUERTO = "";
                    ViewData["XCOMBO_PERSONA_JUR"] = XID_PERSONA_JURIDICA;
                    ViewData["XID_AERODROMO_JUR"] = XID_AERODROMO;
                    ViewData["XID_HELIPUERTO_JUR"] = XID_HELIPUERTO;
                    o_Actividad.XID_ESTADO_ACTIVIDAD = CShrapEncryption.EncryptString("2", VariablesWeb.AuthKey);
                    ViewBag.ListaPersonaJuridica = new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_empresa(XDES_RAZON_SOCIAL);
                    o_Actividad.XID_GIROS = XID_GIROS;
                    o_Actividad.XID_HABILITACIONES = XID_HABILITACIONES;
                    ViewBag.ListaGiro = new List<T_GENM_GIRO>();
                    o_Actividad.DESC_ANO = DESC_ANO;
                    //o_Actividad.DESC_GIRO = descr_giro;
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS = o_Actividad;

                    ViewBag.ListaInspectorRegistra = new T_GENM_INSPECTOR_LN().prd_sel_inspector_cordtec_ds(id_cordinacion_tecnica);
                    o_GENM_INSPECCION.XINSPECTOR_REGISTRA = CShrapEncryption.EncryptString(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR.Trim(), VariablesWeb.AuthKey);
                }
                else
                {
                    T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_det_actividad_ds();
                    o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
                    //o_Actividad.ID_GIRO = ID_GIRO;
                    //o_Actividad.XID_GIRO = CShrapEncryption.EncryptString(ID_GIRO.ToString(), VariablesWeb.AuthKey);
                    o_Actividad.ID_MES = ID_MES;
                    o_Actividad.XID_ANO = XID_ANO;
                    o_Actividad.ID_HABILITACION = ID_HABILITACION;
                    o_Actividad.XID_HABILITACION = CShrapEncryption.EncryptString(ID_HABILITACION.ToString(), VariablesWeb.AuthKey);
                    o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
                    o_Actividad.ID_AERODROMO = 0;
                    o_Actividad.ID_HELIPUERTO = 0;
                    o_Actividad.XID_AERODROMO = "";
                    o_Actividad.XID_HELIPUERTO = "";
                    ViewData["XCOMBO_PERSONA_JUR"] = XID_PERSONA_JURIDICA;
                    ViewData["XID_AERODROMO_JUR"] = XID_AERODROMO;
                    ViewData["XID_HELIPUERTO_JUR"] = XID_HELIPUERTO;
                    o_Actividad.XID_ESTADO_ACTIVIDAD = CShrapEncryption.EncryptString("2", VariablesWeb.AuthKey);
                    ViewBag.ListaPersonaJuridica = new List<T_GENM_PERSONA_JURIDICA>();
                    ViewBag.ListaGiro = new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_giro(XID_GIRO);
                    o_Actividad.DESC_ANO = DESC_ANO;
                    //o_Actividad.DESC_GIRO = descr_giro;
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS = o_Actividad;
                }
                


                

            }
            else
            {
                o_GENM_INSPECCION = new T_GENM_INSPECCION();
                o_GENM_INSPECCION.XINSPECCION = IDINSPECCION;
                o_GENM_INSPECCION = new T_GENM_INSPECCION_LN().prd_detalle_Inspeccion(o_GENM_INSPECCION);

            }

            LlenarCombos(o_GENM_INSPECCION);

            switch (id_cordinacion_tecnica)
            {
                case ((int)EnumCoordinacionTecnica.Aeronavegavilidad): return PartialView("_NoProgramadaAeronavegavelidad", o_GENM_INSPECCION);
                case ((int)EnumCoordinacionTecnica.AVSEC): return PartialView("_NoProgramadaAvsec", o_GENM_INSPECCION);
                case ((int)EnumCoordinacionTecnica.NavegacionAerea): return PartialView("_NoProgramadaNavegacionAerea", o_GENM_INSPECCION);
                case ((int)EnumCoordinacionTecnica.Aerodromos): return PartialView("_NoProgramadaAerodromos", o_GENM_INSPECCION);
                case ((int)EnumCoordinacionTecnica.Operaciones): return PartialView("_NoProgramadaOperaciones", o_GENM_INSPECCION);
                case ((int)EnumCoordinacionTecnica.Financiera): return PartialView("_NoProgramadaFinanciera", o_GENM_INSPECCION);
                default: return PartialView("_NoProgramadaAeronavegavelidad", o_GENM_INSPECCION);

            }

        }

        [UserSystem]
        public ActionResult InspeccionComplementaria(string XID_PERSONA_JURIDICA = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_GIRO = "", string XID_ANO = "", int ID_MES = 0, string XID_DIRECCION_COORDINACION = "", int ID_HABILITACION = 0, string DESC_ANO = "", string XID_AERODROMO = "", string XID_HELIPUERTO = "", string XDES_RAZON_SOCIAL = "", string XID_GIROS = "", string XID_HABILITACIONES = "", bool FLG_OFICIO = false)
        {
            ViewBag.flgRegistroOficio = FLG_OFICIO;
            int Id_Complementaria = (int)UtilFactoria.EnumTipoActividad.Id_Complementaria;
            ViewData["XTIPOACTIVIDAD_"] = Id_Complementaria;

            int ID_CARGO = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCARGO, VariablesWeb.AuthKey));
            ViewData["XCARGO"] = ID_CARGO;

            int id_cordinacion_tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            ViewData["XCOORDINACION_TECNICA"] = id_cordinacion_tecnica;
            //string descr_giro = new T_GENM_INSPECCION_LN().prd_dato_desc_Giro(ID_GIRO.ToString()); 

            T_GENM_INSPECCION o_GENM_INSPECCION = null;

            string IDINSPECCION = " ";


            /* Inspeccion Base*/
            if (!IDINSPECCION.Trim().Equals(string.Empty))
            {
                string ID_INSPECCION_BASE = new T_GENM_INSPECCION_LN().prd_get_inspeccion_base(IDINSPECCION);
                ViewData["XINSPECCION_BASE"] = ID_INSPECCION_BASE;
            }
            /* Inspeccion Base */

            /* levantamiento y extension*/
            int Valida_Discrepancia = new T_GENM_DOCUMENTO_DISCREPANCIA_LN().prd_select_valida_discrepancia(IDINSPECCION);
            ViewData["XVALID_DISCREP"] = Valida_Discrepancia;

            int Valida_Doc_Discrepancia = new T_GENM_DOCUMENTO_DISCREPANCIA_LN().prd_select_valida_doc_discrep(IDINSPECCION);
            ViewData["XVALID_DOC_DISCREP"] = Valida_Doc_Discrepancia;

            string Id_Lenvantamiento = Convert.ToString((int)UtilFactoria.EnumTipDocDiscrepancia.Levantamiento);
            string Id_Extension = Convert.ToString((int)UtilFactoria.EnumTipDocDiscrepancia.Extension);

            ViewData["XLEVATAMIENTO"] = CShrapEncryption.EncryptString(Id_Lenvantamiento.Trim(), VariablesWeb.AuthKey).ToString();
            ViewData["XEXTENSION"] = CShrapEncryption.EncryptString(Id_Extension.Trim(), VariablesWeb.AuthKey).ToString();
            /*Fin levantamiento y extension*/

            string id_aerodromo = Convert.ToString((int)UtilFactoria.EnumInspeccionTipoLugar.Id_Aerodromo);
            string id_helipuerto = Convert.ToString((int)UtilFactoria.EnumInspeccionTipoLugar.Id_Helipuerto);
            string id_ubigeo = Convert.ToString((int)UtilFactoria.EnumInspeccionTipoLugar.Id_Ubigeo);
            string id_extranjero = Convert.ToString((int)UtilFactoria.EnumInspeccionTipoLugar.Id_Lugar_Extranjero);

            ViewData["XCB_ID_AERODROMO"] = CShrapEncryption.EncryptString(id_aerodromo.Trim(), VariablesWeb.AuthKey).ToString();
            ViewData["XCB_ID_HELIPUERTO"] = CShrapEncryption.EncryptString(id_helipuerto.Trim(), VariablesWeb.AuthKey).ToString();
            ViewData["XCB_ID_UBIGEO"] = CShrapEncryption.EncryptString(id_ubigeo.Trim(), VariablesWeb.AuthKey).ToString();
            ViewData["XCB_ID_LUGAR_EXTRANJERO"] = CShrapEncryption.EncryptString(id_extranjero.Trim(), VariablesWeb.AuthKey).ToString();

            int IdSinEmpresa = (int)EnumSinEmpresa.IdSinEmpresa;
            ViewData["XSIM_EMPRESA"] = CShrapEncryption.EncryptString(IdSinEmpresa.ToString(), VariablesWeb.AuthKey);
            ViewBag.ListaMatricula = new List<T_GENM_BANDEJA>();
            //Motivo tipo inspeccion complementaria "2"
            ViewBag.ListarTipoInspeccion = new List<T_MAE_TIPO_INSPECCION>();
            /*Tipo inspeccion complementaria aeronavegabilidad*/
            string IdExTecMant = Convert.ToString((int)UtilFactoria.EnumTipoInspComp.IdExTecMant);
            ViewData["XIDEXTECMANT"] = IdExTecMant;
            /*fin*/

            if (IDINSPECCION.Trim().Equals(string.Empty))
            {
                o_GENM_INSPECCION = new T_GENM_INSPECCION();
                o_GENM_INSPECCION.XINSPECCION = IDINSPECCION;
                o_GENM_INSPECCION.FLG_SATISFACTORIA = true;
                
                if (id_cordinacion_tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad )
                {
                    T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_det_actividad_ds();
                    o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
                    //o_Actividad.ID_GIRO = ID_GIRO;
                    //o_Actividad.XID_GIRO = CShrapEncryption.EncryptString(ID_GIRO.ToString(), VariablesWeb.AuthKey);
                    o_Actividad.ID_MES = ID_MES;
                    o_Actividad.XID_ANO = XID_ANO;
                    o_Actividad.ID_HABILITACION = ID_HABILITACION;
                    o_Actividad.XID_HABILITACION = CShrapEncryption.EncryptString(ID_HABILITACION.ToString(), VariablesWeb.AuthKey);
                    o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
                    ViewData["XCOMBO_PERSONA_JUR"] = XID_PERSONA_JURIDICA;
                    ViewData["XID_AERODROMO_JUR"] = XID_AERODROMO;
                    ViewData["XID_HELIPUERTO_JUR"] = XID_HELIPUERTO;
                    o_Actividad.XID_ESTADO_ACTIVIDAD = CShrapEncryption.EncryptString("2", VariablesWeb.AuthKey);
                    ViewBag.ListaPersonaJuridica = new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_empresa_insp(XDES_RAZON_SOCIAL);
                    o_Actividad.XID_GIROS = XID_GIROS;
                    o_Actividad.XGIROS = XID_GIRO;
                    o_Actividad.XID_HABILITACIONES = XID_HABILITACIONES;
                    ViewBag.ListaGiro = new List<T_GENM_GIRO>();
                    o_Actividad.DESC_ANO = DESC_ANO;
                    //o_Actividad.DESC_GIRO = descr_giro;
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS = o_Actividad;

                    ViewBag.ListaInspectorRegistra = new T_GENM_INSPECTOR_LN().prd_sel_inspector_cordtec_ds(id_cordinacion_tecnica);
                    o_GENM_INSPECCION.XINSPECTOR_REGISTRA = CShrapEncryption.EncryptString(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR.Trim(), VariablesWeb.AuthKey);

                }
                else if ( id_cordinacion_tecnica == (int)EnumCoordinacionTecnica.Operaciones )
                {
                    T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_det_actividad_ds();
                    o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
                    //o_Actividad.ID_GIRO = ID_GIRO;
                    //o_Actividad.XID_GIRO = CShrapEncryption.EncryptString(ID_GIRO.ToString(), VariablesWeb.AuthKey);
                    o_Actividad.ID_MES = ID_MES;
                    o_Actividad.XID_ANO = XID_ANO;
                    o_Actividad.ID_HABILITACION = ID_HABILITACION;
                    o_Actividad.XID_HABILITACION = CShrapEncryption.EncryptString(ID_HABILITACION.ToString(), VariablesWeb.AuthKey);
                    o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
                    ViewData["XCOMBO_PERSONA_JUR"] = XID_PERSONA_JURIDICA;
                    ViewData["XID_AERODROMO_JUR"] = XID_AERODROMO;
                    ViewData["XID_HELIPUERTO_JUR"] = XID_HELIPUERTO;
                    o_Actividad.XID_ESTADO_ACTIVIDAD = CShrapEncryption.EncryptString("2", VariablesWeb.AuthKey);
                    ViewBag.ListaPersonaJuridica = new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_empresa(XDES_RAZON_SOCIAL);
                    o_Actividad.XID_GIROS = XID_GIROS;
                    o_Actividad.XGIROS = XID_GIRO;
                    o_Actividad.XID_HABILITACIONES = XID_HABILITACIONES;
                    ViewBag.ListaGiro = new List<T_GENM_GIRO>();
                    o_Actividad.DESC_ANO = DESC_ANO;
                    //o_Actividad.DESC_GIRO = descr_giro;
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS = o_Actividad;

                    ViewBag.ListaInspectorRegistra = new T_GENM_INSPECTOR_LN().prd_sel_inspector_cordtec_ds(id_cordinacion_tecnica);
                    o_GENM_INSPECCION.XINSPECTOR_REGISTRA = CShrapEncryption.EncryptString(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR.Trim(), VariablesWeb.AuthKey);
                }
                else 
                {
                    T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_det_actividad_ds();
                    o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
                    //o_Actividad.ID_GIRO = ID_GIRO;
                    //o_Actividad.XID_GIRO = CShrapEncryption.EncryptString(ID_GIRO.ToString(), VariablesWeb.AuthKey);
                    o_Actividad.ID_MES = ID_MES;
                    o_Actividad.XID_ANO = XID_ANO;
                    o_Actividad.ID_HABILITACION = ID_HABILITACION;
                    o_Actividad.XID_HABILITACION = CShrapEncryption.EncryptString(ID_HABILITACION.ToString(), VariablesWeb.AuthKey);
                    o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
                    ViewData["XCOMBO_PERSONA_JUR"] = XID_PERSONA_JURIDICA;
                    ViewData["XID_AERODROMO_JUR"] = XID_AERODROMO;
                    ViewData["XID_HELIPUERTO_JUR"] = XID_HELIPUERTO;
                    o_Actividad.XID_ESTADO_ACTIVIDAD = CShrapEncryption.EncryptString("2", VariablesWeb.AuthKey);
                    ViewBag.ListaPersonaJuridica = new List<T_GENM_PERSONA_JURIDICA>();
                    ViewBag.ListaGiro = new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_giro(XID_GIRO);
                    o_Actividad.DESC_ANO = DESC_ANO;
                    //o_Actividad.DESC_GIRO = descr_giro;
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS = o_Actividad;
                }
               
            }
            else
            {
                o_GENM_INSPECCION = new T_GENM_INSPECCION();
                o_GENM_INSPECCION.XINSPECCION = IDINSPECCION;
                o_GENM_INSPECCION = new T_GENM_INSPECCION_LN().prd_detalle_Inspeccion(o_GENM_INSPECCION);

            }

            LlenarCombos(o_GENM_INSPECCION);

            switch (id_cordinacion_tecnica)
            {
                case ((int)EnumCoordinacionTecnica.Aeronavegavilidad): return PartialView("_ComplementariaAeronavegavelidad", o_GENM_INSPECCION);
                case ((int)EnumCoordinacionTecnica.AVSEC): return PartialView("_ComplementariaAvsec", o_GENM_INSPECCION);
                case ((int)EnumCoordinacionTecnica.NavegacionAerea): return PartialView("_ComplementariaNavegacionAerea", o_GENM_INSPECCION);
                case ((int)EnumCoordinacionTecnica.Aerodromos): return PartialView("_ComplementariaAerodromos", o_GENM_INSPECCION);
                case ((int)EnumCoordinacionTecnica.Operaciones): return PartialView("_ComplementariaOperaciones", o_GENM_INSPECCION);
                default: return PartialView("_ComplementariaAeronavegavelidad", o_GENM_INSPECCION);

            }

        }





        [UserSystemAttribute]
        [HttpPost]
        public JsonResult CargarMatricula(string XPERSONA_JURIDICA, string XAERODROMO = "", string XHELIPUERTO = "")
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_BANDEJA> l_GENM_MATRICULA = new List<T_GENM_BANDEJA>();

            int IdAerodromo = 0;
            int IdHelipuerto = 0;

            try
            {
                l_GENM_MATRICULA = new T_GENM_BANDEJA_LN().prd_sel_per_juri_razon_social(XPERSONA_JURIDICA);
                
                IdAerodromo = (DataUtil.ObjectToStringTryParse(XAERODROMO).Equals(string.Empty)) ? 0 : DataUtil.ObjectToIntTryParse((CShrapEncryption.DecryptString(XAERODROMO, VariablesWeb.AuthKey)));
                IdHelipuerto = (DataUtil.ObjectToStringTryParse(XHELIPUERTO).Equals(string.Empty)) ? 0 : DataUtil.ObjectToIntTryParse((CShrapEncryption.DecryptString(XHELIPUERTO, VariablesWeb.AuthKey)));
            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = flag,
                message = message,
                l_GENM_MATRICULA = l_GENM_MATRICULA,
                IdAerodromo = IdAerodromo,
                XAERODROMO = XAERODROMO,
                IdHelipuerto = IdHelipuerto,
                XHELIPUERTO = XHELIPUERTO
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult CargarMatriculaAvsec(string XPERSONA_JURIDICA, string XAERODROMO = "", string XHELIPUERTO = "")
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_BANDEJA> l_GENM_MATRICULA = new List<T_GENM_BANDEJA>();

            int IdAerodromo = 0;
            int IdHelipuerto = 0;

            string XID_PERSONA_JURIDICA = XPERSONA_JURIDICA.Split('^')[0].Trim();

            try
            {
                l_GENM_MATRICULA = new T_GENM_BANDEJA_LN().prd_sel_per_juri_razon_social(XID_PERSONA_JURIDICA);

                IdAerodromo = (DataUtil.ObjectToStringTryParse(XAERODROMO).Equals(string.Empty)) ? 0 : DataUtil.ObjectToIntTryParse((CShrapEncryption.DecryptString(XAERODROMO, VariablesWeb.AuthKey)));
                IdHelipuerto = (DataUtil.ObjectToStringTryParse(XHELIPUERTO).Equals(string.Empty)) ? 0 : DataUtil.ObjectToIntTryParse((CShrapEncryption.DecryptString(XHELIPUERTO, VariablesWeb.AuthKey)));
            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = flag,
                message = message,
                l_GENM_MATRICULA = l_GENM_MATRICULA,
                IdAerodromo = IdAerodromo,
                XAERODROMO = XAERODROMO,
                IdHelipuerto = IdHelipuerto,
                XHELIPUERTO = XHELIPUERTO
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult CargarMatriculaAerodromo(string XPERSONA_JURIDICA, string XID_AERODROMO = "", string XID_HELIPUERTO = "", string Giro = "")
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_BANDEJA> l_GENM_MATRICULA = new List<T_GENM_BANDEJA>();
            List<T_MAE_AERODROMO> l_T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

            int IdAerodromo = 0;
            int IdHelipuerto = 0;

            try
            {
                l_GENM_MATRICULA = new T_GENM_BANDEJA_LN().prd_sel_per_juri_razon_social(XPERSONA_JURIDICA);

                //IdAerodromo = (DataUtil.ObjectToStringTryParse(XAERODROMO).Equals(string.Empty)) ? 0 : DataUtil.ObjectToIntTryParse((CShrapEncryption.DecryptString(XAERODROMO, VariablesWeb.AuthKey)));
                //IdHelipuerto = (DataUtil.ObjectToStringTryParse(XHELIPUERTO).Equals(string.Empty)) ? 0 : DataUtil.ObjectToIntTryParse((CShrapEncryption.DecryptString(XHELIPUERTO, VariablesWeb.AuthKey)));

                int Id_Giro = Giro.Trim().Equals(string.Empty) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(Giro.Split('^')[1], VariablesWeb.AuthKey));
                int Id_Habilitacion = Giro.Trim().Equals(string.Empty) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(Giro.Split('^')[2], VariablesWeb.AuthKey));
                int Id_Persona_Juridica = Convert.ToInt32(CShrapEncryption.DecryptString(XPERSONA_JURIDICA.Trim(), VariablesWeb.AuthKey));

                //l_T_Mae_Aerodromo = new T_GENM_GIRO_LN().prd_sel_per_aerodromo_helip(Id_Giro, Id_Habilitacion, Id_Persona_Juridica);
                l_T_Mae_Aerodromo = new T_GENM_GIRO_LN().prd_sel_per_aerodromo_helip_ae(Id_Persona_Juridica, XID_AERODROMO, XID_HELIPUERTO);

            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = flag,
                message = message,
                l_GENM_MATRICULA = l_GENM_MATRICULA,
                IdAerodromo = IdAerodromo,
                //XAERODROMO = XAERODROMO,
                IdHelipuerto = IdHelipuerto,
                //XHELIPUERTO = XHELIPUERTO,
                l_T_Mae_Aerodromo = l_T_Mae_Aerodromo
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult DetalleAerodromoEmpresa(string XAERODROMO = "")
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            int IdAerodromo = 0;
            int IdHelipuerto = 0;
            string XIdAerodromo = "";
            string XIdHelipuerto = "";

            if (!XAERODROMO.Trim().Equals(string.Empty))
            {
                IdAerodromo = Convert.ToInt32(CShrapEncryption.DecryptString(XAERODROMO.Split('^')[1].ToString(),VariablesWeb.AuthKey));
                IdHelipuerto = Convert.ToInt32(CShrapEncryption.DecryptString(XAERODROMO.Split('^')[2].ToString(), VariablesWeb.AuthKey));
                XIdAerodromo = XAERODROMO.Split('^')[1].ToString().Trim();
                XIdHelipuerto = XAERODROMO.Split('^')[2].ToString().Trim();
            }
                        
            return Json(new
            {
                rpta = flag,
                message = message,
                IdAerodromo = IdAerodromo,
                XIdAerodromo = XIdAerodromo,
                IdHelipuerto = IdHelipuerto,
                XIdHelipuerto = XIdHelipuerto
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ComboPersonaJuridicaXGiro(string XID_GIRO = "", string XID_PERSONA_JURIDICA = "", string XID_AERODROMO = "", string XID_HELIPUERTO = "")
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            List<int> l_Giros_AerodromoAutorizacion = new List<int>();
            l_Giros_AerodromoAutorizacion.Add((int)EnumGiro.Id_AerodromoAutorizacion);
            l_Giros_AerodromoAutorizacion.Add((int)EnumGiro.Id_AsosiacionAerodeportiva);

            try
            {

                if (XID_GIRO != "")
                {
                    int ID_GIRO = Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[1], VariablesWeb.AuthKey), 10);
                    int ID_HABILITACION = Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[2], VariablesWeb.AuthKey));

                    if ((Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aerodromos) && (l_Giros_AerodromoAutorizacion.Where(p => p == ID_GIRO).Count() > 0))
                    {
                        int Id_TipoAutorizacion = (ID_GIRO == (int)EnumGiro.Id_AerodromoAutorizacion ? (int)EnumTipoAutorizacion.Id_FuncionamientoAerodromoHelipuerto : (int)EnumTipoAutorizacion.Id_Aeroclubes);
                        l_GENM_PERSONA_JURIDICA = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_per_giro_auto_hab_aero(ID_GIRO, XID_PERSONA_JURIDICA, ID_HABILITACION, (int)EnumAutorizacionEstado.Id_EstadoVigente, Id_TipoAutorizacion);

                    }
                    else if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.NavegacionAerea)
                    {
                        l_GENM_PERSONA_JURIDICA = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_per_cer_giro_nav(ID_GIRO, XID_PERSONA_JURIDICA, ID_HABILITACION, XID_AERODROMO);
                    }
                    else
                    {
                        l_GENM_PERSONA_JURIDICA = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_per_giro_hab_aero(ID_GIRO, XID_PERSONA_JURIDICA, ID_HABILITACION);
                    }
                }

            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = flag,
                message = message,
                l_GENM_PERSONA_JURIDICA = l_GENM_PERSONA_JURIDICA
            }, JsonRequestBehavior.AllowGet);
        }

        /*AGREGADO*/
        [UserSystem]
        [AjaxOnly]
        public ActionResult ComboPersonaJuridicaXGiroAirOpe(string XID_GIRO = "", string XID_PERSONA_JURIDICA = "", string XID_AERODROMO = "", string XID_HELIPUERTO = "", string XID_HABILITACION = "")
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_GIRO> Giros = new List<T_GENM_GIRO>();
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            try
            {

                if (XID_PERSONA_JURIDICA != "")
                {
                    int ID_PERSONA_JURIDICA = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA.Split('^')[0], VariablesWeb.AuthKey));

                    int FLG_NACIONAL = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA.Split('^')[4], VariablesWeb.AuthKey));

                    if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Financiera)
                    {
                        Giros = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_giro_habi_x_perj(Id_Coordinacion_Tecnica, ID_PERSONA_JURIDICA, XID_GIRO, XID_HABILITACION);

                        foreach (var obj in new T_GEND_ACTIVIDAD_DS_LN().prd_sel_giha_x_pj_int(Id_Coordinacion_Tecnica, ID_PERSONA_JURIDICA, XID_GIRO, XID_HABILITACION))
                        {
                            Giros.Add(obj);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }
            return Json(new
            {
                rpta = flag,
                message = message,
                T_GENM_GIRO = Giros
            }, JsonRequestBehavior.AllowGet);
            
        }
        /*AGREGADO*/

        [UserSystem]
        [AjaxOnly]
        public ActionResult ComboPersonaJuridicaXGiroAirOpeInsp(string XID_GIRO = "", string XID_PERSONA_JURIDICA = "", string XID_AERODROMO = "", string XID_HELIPUERTO = "", string HABILITACION = "", string XID_HABILITACION = "")
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            string listHabilitacion = "";

            List<T_GENM_GIRO> Giros = new List<T_GENM_GIRO>();
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            try
            {

                if (XID_PERSONA_JURIDICA != "")
                {
                    int ID_PERSONA_JURIDICA = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA.Split('^')[0], VariablesWeb.AuthKey));

                    

                    List<string> l_Id_Habilitacion = new List<string>();
                    foreach (var item in HABILITACION.Split(','))
                    {
                        var itemValue = CShrapEncryption.DecryptString(item.Split('^')[2].Trim(), VariablesWeb.AuthKey);
                        l_Id_Habilitacion.Add(itemValue);
                    }
                    listHabilitacion = String.Join(",", l_Id_Habilitacion.ToArray());

                    if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                    {

                        if (ID_PERSONA_JURIDICA == (int)EnumSinEmpresa.IdSinEmpresa)
                        {
                            Giros = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_list_giro_habi(Id_Coordinacion_Tecnica, XID_GIRO, listHabilitacion);
                        }
                        else
                        {
                            
                            Giros = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_giro_habi_x_perj(Id_Coordinacion_Tecnica, ID_PERSONA_JURIDICA, XID_GIRO, XID_HABILITACION);
                            
                            foreach (var obj in new T_GEND_ACTIVIDAD_DS_LN().prd_sel_giha_x_pj_int(Id_Coordinacion_Tecnica, ID_PERSONA_JURIDICA, XID_GIRO, XID_HABILITACION))
                            {
                                Giros.Add(obj);
                            }

                        }


                    }

                }
            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }
            return Json(new
            {
                rpta = flag,
                message = message,
                T_GENM_GIRO = Giros
            }, JsonRequestBehavior.AllowGet);

        }


        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ComboPersonaJuridicaXGiroSE(string XID_GIRO = "", string XID_PERSONA_JURIDICA = "", string XID_AERODROMO = "")
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            try
            {
                if (XID_GIRO != "")
                {
                    var ID_GIRO = Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[1], VariablesWeb.AuthKey));

                    if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                    {
                        l_GENM_PERSONA_JURIDICA = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_per_cer_giro2_SE(ID_GIRO, XID_PERSONA_JURIDICA);
                    }
                    else
                    {
                        l_GENM_PERSONA_JURIDICA = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_per_cer_giro2_SE_ae(ID_GIRO, XID_PERSONA_JURIDICA, XID_AERODROMO);
                    }
                }

            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = flag,
                message = message,
                l_GENM_PERSONA_JURIDICA = l_GENM_PERSONA_JURIDICA
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult CargarTipoInspeccionAvsec(string XID_PERSONA_JURIDICA = "")
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_MAE_TIPO_INSPECCION> l_MAE_TIPO_INSPECCION = new List<T_MAE_TIPO_INSPECCION>();

            try
            {

                if (XID_PERSONA_JURIDICA != "")
                {
                    var ID_GIRO = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA.Split('^')[1], VariablesWeb.AuthKey));
                    l_MAE_TIPO_INSPECCION = new T_MAE_TIPO_INSPECCION_LN().prd_lista_tip_ins_cordi(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, "1", ID_GIRO);
                }

            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = flag,
                message = message,
                l_MAE_TIPO_INSPECCION = l_MAE_TIPO_INSPECCION
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult CargarTipoInspeccion(string XID_GIRO = "")
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_MAE_TIPO_INSPECCION> l_MAE_TIPO_INSPECCION = new List<T_MAE_TIPO_INSPECCION>();
            var excludedIds = Enum.GetValues(typeof(Enum_Lista_Tipo_SMS)).Cast<int>();

            try
            {

                if (XID_GIRO != "")
                {
                    var ID_GIRO = Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[1], VariablesWeb.AuthKey));
                    l_MAE_TIPO_INSPECCION = new T_MAE_TIPO_INSPECCION_LN().prd_lista_tip_ins_cordi(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, "1", ID_GIRO);
                    l_MAE_TIPO_INSPECCION = l_MAE_TIPO_INSPECCION.Where(p => !excludedIds.Contains(p.ID_TIPO_INSPECCION)).ToList();
                }

            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = flag,
                message = message,
                l_MAE_TIPO_INSPECCION = l_MAE_TIPO_INSPECCION
            }, JsonRequestBehavior.AllowGet);
        }


        [UserSystemAttribute]
        [HttpPost]
        public JsonResult CargarTipoInspeccionComplementaria(string XID_GIRO = "")
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_MAE_TIPO_INSPECCION> l_MAE_TIPO_INSPECCION = new List<T_MAE_TIPO_INSPECCION>();

            try
            {

                if (XID_GIRO != "")
                {
                    var ID_GIRO = Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[1], VariablesWeb.AuthKey));
                    l_MAE_TIPO_INSPECCION = new T_MAE_TIPO_INSPECCION_LN().prd_lista_tip_ins_cordi(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, "2", ID_GIRO);
                }

            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = flag,
                message = message,
                l_MAE_TIPO_INSPECCION = l_MAE_TIPO_INSPECCION
            }, JsonRequestBehavior.AllowGet);
        }

        /**/
        [UserSystem]
        public ActionResult CalendarIndexAerodromo(string XID_PLAN_VIGILANCIA_DS = "", string XID_DIRECCION_COORDINACION = "", List<string> XGIRO = null, List<string> ID_PERSONA_JURIDICA = null, List<string> XAERODROMO = null, string XID_ANO = "", int ID_MES = 0, string DESCRIPCION_ANO = "")
        {
            string XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
            string XID_PERSONA_JURIDICA = String.Empty;

            //if (ID_PERSONA_JURIDICA != null) XID_PERSONA_JURIDICA = String.Join(",", ID_PERSONA_JURIDICA.ToArray());

            List<int> l_Id_Persona_Juridica = new List<int>();
            List<int> l_Id_Aerodromo = new List<int>();
            List<int> l_Id_Helipuerto = new List<int>();

            foreach (string obj in ID_PERSONA_JURIDICA)
            {
                l_Id_Persona_Juridica.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[0], VariablesWeb.AuthKey)));
            }

            if (XAERODROMO != null)
            {
                foreach (string obj in XAERODROMO)
                {
                    l_Id_Aerodromo.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[1], VariablesWeb.AuthKey)));
                    l_Id_Helipuerto.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[2], VariablesWeb.AuthKey)));
                }
            }

            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
            o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
            o_Actividad.XID_GIRO = String.Join(",", XGIRO.ToArray());
            //o_Actividad.ID_GIRO = ID_GIRO;
            o_Actividad.ID_MES = ID_MES;
            o_Actividad.XID_ANO = XID_ANO;
            o_Actividad.DESC_ANO = DESCRIPCION_ANO;
            o_Actividad.XID_PERSONA_JURIDICA = String.Join(",", l_Id_Persona_Juridica.ToArray());
            o_Actividad.XID_AERODROMO = String.Join(",", l_Id_Aerodromo.ToArray());
            o_Actividad.XID_HELIPUERTO = String.Join(",", l_Id_Helipuerto.ToArray());
            o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;

            ViewBag.ListTipoActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_tipo_actividad_x_coord(XID_COORDINACION_TECNICA);
            ViewBag.ListEstadoActividad = new T_MAE_ESTADO_ACTIVIDAD_DS_LN().prd_select_est_actividad_ds();

            return PartialView(o_Actividad);
        }
        /**/

        [UserSystem]
        public ActionResult CalendarIndex(string XID_PLAN_VIGILANCIA_DS = "", string XID_DIRECCION_COORDINACION = "", List<string> XGIRO = null, List<string> ID_PERSONA_JURIDICA = null, string XID_ANO = "", int ID_MES = 0, string DESCRIPCION_ANO = "")
        {
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            string XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
            string XID_PERSONA_JURIDICA = String.Empty;

            int idinspector = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
            ViewData["XINSPECTOR_ACCESO"] = idinspector;

            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();

            if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones)
            {
                List<int> l_Id_Persona_Juridica = new List<int>();
                List<int> l_Id_Aerodromo = new List<int>();
                List<int> l_Id_Helipuerto = new List<int>();

                foreach (string obj in ID_PERSONA_JURIDICA)
                {
                    l_Id_Persona_Juridica.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[0], VariablesWeb.AuthKey)));
                    l_Id_Aerodromo.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[1], VariablesWeb.AuthKey)));
                    l_Id_Helipuerto.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[2], VariablesWeb.AuthKey)));
                }

                
                List<int> l_Id_Giro = new List<int>();
                List<int> l_Id_Habilitacion = new List<int>();
                foreach (string objg in XGIRO)
                {
                    l_Id_Giro.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objg.Split('^')[1], VariablesWeb.AuthKey)));
                    l_Id_Habilitacion.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objg.Split('^')[2], VariablesWeb.AuthKey)));
                }

                o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
                o_Actividad.XID_GIRO = String.Join(",", XGIRO.ToArray());
                o_Actividad.ID_MES = ID_MES;
                o_Actividad.XID_ANO = XID_ANO;
                o_Actividad.DESC_ANO = DESCRIPCION_ANO;
                o_Actividad.XID_PERSONA_JURIDICA = String.Join(",", l_Id_Persona_Juridica.ToArray());
                o_Actividad.XID_AERODROMO = String.Join(",", l_Id_Aerodromo.ToArray());
                o_Actividad.XID_HELIPUERTO = String.Join(",", l_Id_Helipuerto.ToArray());
                o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
                o_Actividad.FLG_COORDINACION_TECNICA = Id_Coordinacion_Tecnica;
                o_Actividad.XDES_RAZON_SOCIAL = String.Join(",", ID_PERSONA_JURIDICA.ToArray());

                o_Actividad.XID_GIROS = String.Join(",", l_Id_Giro.ToArray());
                o_Actividad.XID_HABILITACIONES = String.Join(",", l_Id_Habilitacion.ToArray()); 

                ViewBag.ListTipoActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_tipo_actividad_x_coord(XID_COORDINACION_TECNICA);
                ViewBag.ListEstadoActividad = new T_MAE_ESTADO_ACTIVIDAD_DS_LN().prd_select_est_actividad_ds();
            }
            else
            {
                List<int> l_Id_Persona_Juridica = new List<int>();
                List<int> l_Id_Aerodromo = new List<int>();
                List<int> l_Id_Helipuerto = new List<int>();

                foreach (string obj in ID_PERSONA_JURIDICA)
                {
                    l_Id_Persona_Juridica.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[0], VariablesWeb.AuthKey)));
                    l_Id_Aerodromo.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[1], VariablesWeb.AuthKey)));
                    l_Id_Helipuerto.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[2], VariablesWeb.AuthKey)));
                }


                o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
                o_Actividad.XID_GIRO = String.Join(",", XGIRO.ToArray());
                o_Actividad.ID_MES = ID_MES;
                o_Actividad.XID_ANO = XID_ANO;
                o_Actividad.DESC_ANO = DESCRIPCION_ANO;
                o_Actividad.XID_PERSONA_JURIDICA = String.Join(",", l_Id_Persona_Juridica.ToArray());
                o_Actividad.XID_AERODROMO = String.Join(",", l_Id_Aerodromo.ToArray());
                o_Actividad.XID_HELIPUERTO = String.Join(",", l_Id_Helipuerto.ToArray());
                o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;

                o_Actividad.FLG_COORDINACION_TECNICA = Id_Coordinacion_Tecnica;
                o_Actividad.XDES_RAZON_SOCIAL = String.Join(",", ID_PERSONA_JURIDICA.ToArray());

                ViewBag.ListTipoActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_tipo_actividad_x_coord(XID_COORDINACION_TECNICA);
                ViewBag.ListEstadoActividad = new T_MAE_ESTADO_ACTIVIDAD_DS_LN().prd_select_est_actividad_ds();
            }

            return PartialView(o_Actividad);
        }

        [UserSystem]
        public ActionResult CalendarIndexAirOpe(string XID_PLAN_VIGILANCIA_DS = "", string XID_DIRECCION_COORDINACION = "", List<string> XGIRO = null, List<string> ID_PERSONA_JURIDICA = null, string XID_ANO = "", int ID_MES = 0, string DESCRIPCION_ANO = "")
        {
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            string XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
            string XID_PERSONA_JURIDICA = String.Empty;

            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();

            if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones)
            {
                List<int> l_Id_Persona_Juridica = new List<int>();
                List<int> l_Id_Aerodromo = new List<int>();
                List<int> l_Id_Helipuerto = new List<int>();

                foreach (string obj in ID_PERSONA_JURIDICA)
                {
                    l_Id_Persona_Juridica.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[0], VariablesWeb.AuthKey)));
                    l_Id_Aerodromo.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[1], VariablesWeb.AuthKey)));
                    l_Id_Helipuerto.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[2], VariablesWeb.AuthKey)));
                }


                List<int> l_Id_Giro = new List<int>();
                List<int> l_Id_Habilitacion = new List<int>();
                foreach (string objg in XGIRO)
                {
                    l_Id_Giro.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objg.Split('^')[1], VariablesWeb.AuthKey)));
                    l_Id_Habilitacion.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objg.Split('^')[2], VariablesWeb.AuthKey)));
                }

                o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
                o_Actividad.XID_GIRO = String.Join(",", XGIRO.ToArray());
                o_Actividad.ID_MES = ID_MES;
                o_Actividad.XID_ANO = XID_ANO;
                o_Actividad.DESC_ANO = DESCRIPCION_ANO;
                o_Actividad.XID_PERSONA_JURIDICA = String.Join(",", l_Id_Persona_Juridica.ToArray());
                o_Actividad.XID_AERODROMO = String.Join(",", l_Id_Aerodromo.ToArray());
                o_Actividad.XID_HELIPUERTO = String.Join(",", l_Id_Helipuerto.ToArray());
                o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
                o_Actividad.FLG_COORDINACION_TECNICA = Id_Coordinacion_Tecnica;
                o_Actividad.XDES_RAZON_SOCIAL = String.Join(",", ID_PERSONA_JURIDICA.ToArray());

                o_Actividad.XID_GIROS = String.Join(",", l_Id_Giro.ToArray());
                o_Actividad.XID_HABILITACIONES = String.Join(",", l_Id_Habilitacion.ToArray());

                ViewBag.ListTipoActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_tipo_actividad_x_coord(XID_COORDINACION_TECNICA);
                ViewBag.ListEstadoActividad = new T_MAE_ESTADO_ACTIVIDAD_DS_LN().prd_select_est_actividad_ds();
            }
            else
            {
                List<int> l_Id_Persona_Juridica = new List<int>();
                List<int> l_Id_Aerodromo = new List<int>();
                List<int> l_Id_Helipuerto = new List<int>();

                foreach (string obj in ID_PERSONA_JURIDICA)
                {
                    l_Id_Persona_Juridica.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[0], VariablesWeb.AuthKey)));
                    l_Id_Aerodromo.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[1], VariablesWeb.AuthKey)));
                    l_Id_Helipuerto.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[2], VariablesWeb.AuthKey)));
                }


                o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
                o_Actividad.XID_GIRO = String.Join(",", XGIRO.ToArray());
                o_Actividad.ID_MES = ID_MES;
                o_Actividad.XID_ANO = XID_ANO;
                o_Actividad.DESC_ANO = DESCRIPCION_ANO;
                o_Actividad.XID_PERSONA_JURIDICA = String.Join(",", l_Id_Persona_Juridica.ToArray());
                o_Actividad.XID_AERODROMO = String.Join(",", l_Id_Aerodromo.ToArray());
                o_Actividad.XID_HELIPUERTO = String.Join(",", l_Id_Helipuerto.ToArray());
                o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;

                o_Actividad.FLG_COORDINACION_TECNICA = Id_Coordinacion_Tecnica;
                o_Actividad.XDES_RAZON_SOCIAL = String.Join(",", ID_PERSONA_JURIDICA.ToArray());

                ViewBag.ListTipoActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_tipo_actividad_x_coord(XID_COORDINACION_TECNICA);
                ViewBag.ListEstadoActividad = new T_MAE_ESTADO_ACTIVIDAD_DS_LN().prd_select_est_actividad_ds();
            }

            return PartialView(o_Actividad);
        }

        [UserSystem]
        public ActionResult CalendarIndexAvsec(string XID_PLAN_VIGILANCIA_DS = "", string XID_DIRECCION_COORDINACION = "", List<string> XPERSONAJURIDICA = null, string XID_ANO = "", int ID_MES = 0, string DESCRIPCION_ANO = "", string XCIUDAD = "")
        {
            string XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
            

            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
            o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
            o_Actividad.ID_MES = ID_MES;
            o_Actividad.DESC_ANO = DESCRIPCION_ANO;
            o_Actividad.XID_ANO = XID_ANO;
            o_Actividad.XID_GIRO = "";
            o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;

            o_Actividad.XID_PERSONA_JURIDICA = "";
            o_Actividad.XID_AERODROMO = "";
            o_Actividad.XID_HELIPUERTO = "";

            o_Actividad.XCIUDAD = CShrapEncryption.DecryptString(XCIUDAD.Split('^')[1].ToString(), VariablesWeb.AuthKey);
            o_Actividad.XID_PERSONA_JURIDICA = "";

            foreach (string obj in XPERSONAJURIDICA)
            {
                o_Actividad.XID_PERSONA_JURIDICA += CShrapEncryption.DecryptString(obj.Split('^')[0], VariablesWeb.AuthKey) + ",";
                o_Actividad.XID_GIRO += CShrapEncryption.DecryptString(obj.Split('^')[1], VariablesWeb.AuthKey) + ",";
                o_Actividad.XID_HABILITACION += CShrapEncryption.DecryptString(obj.Split('^')[2], VariablesWeb.AuthKey) + ",";
                o_Actividad.XID_COORDINACIONTEC_GIRO += CShrapEncryption.DecryptString(obj.Split('^')[3], VariablesWeb.AuthKey) + ",";
            }

            o_Actividad.XID_PERSONA_JURIDICA = o_Actividad.XID_PERSONA_JURIDICA.TrimEnd(',');
            o_Actividad.XID_GIRO = o_Actividad.XID_GIRO.TrimEnd(',');
            o_Actividad.XID_HABILITACION = o_Actividad.XID_HABILITACION.TrimEnd(',');
            o_Actividad.XID_COORDINACIONTEC_GIRO = o_Actividad.XID_COORDINACIONTEC_GIRO.TrimEnd(',');

            ViewBag.ListTipoActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_tipo_actividad_x_coord(XID_COORDINACION_TECNICA);
            ViewBag.ListEstadoActividad = new T_MAE_ESTADO_ACTIVIDAD_DS_LN().prd_select_est_actividad_ds();

            return PartialView(o_Actividad);
        }

        private void LlenarCombos(T_GENM_INSPECCION o_GENM_INSPECCION)
        {
            int id_cordinacion_tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            
            if (o_GENM_INSPECCION.XINSPECCION.Trim().Equals(string.Empty))
            {
                
                //ViewBag.ListaPais = new T_GENM_PAIS_LN().prd_select_pais_Sin_Peru();
                ViewBag.ListaPais = new T_GENM_PAIS_LN().prd_select_pais();
                ViewBag.ListaCiudad = new List<T_GENM_CIUDAD>();
                ViewBag.ListaDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_select_departamento();
                ViewBag.ListaProvincia = new List<T_GENM_PROVINCIA>();
                ViewBag.ListaDistrito = new List<T_GENM_DISTRITO>();
                ViewBag.ListarTipoLugar = new T_MAE_TIPO_LUGAR_DS_LN().prd_select_tipo_lugar_ds();
                ViewBag.ListarAerodromo = new T_MAE_AERODROMO_LN().prd_sel_cb_aerodromo();
                ViewBag.ListarHelipuerto = new T_GENM_HELIPUERTO_LN().prd_sel_cb_helipuerto();
                
                if (id_cordinacion_tecnica == (int)UtilFactoria.EnumCoordinacionTecnica.AVSEC)
                {
                    string ciudad = CShrapEncryption.DecryptString(o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_CIUDAD.Trim(), VariablesWeb.AuthKey);
                    ViewBag.ListarTipoLugarAvsec = new T_MAE_TIPO_LUGAR_DS_LN().prd_select_tip_lug_avse_ds().Where(p => p.ID_TIPO_LUGAR_DS != (int)UtilFactoria.EnumInspeccionTipoLugar.Id_Ubigeo).ToList();
                    ViewBag.ListarAerodromoAvsec = new T_MAE_AERODROMO_LN().prd_sel_cb_aerodromo().Where(p => p.ID_CIUDAD == Convert.ToInt32(ciudad)).ToList();
                    ViewBag.ListarHelipuertoAvsec = new T_GENM_HELIPUERTO_LN().prd_sel_cb_helipuerto().Where(p => p.ID_CIUDAD == Convert.ToInt32(ciudad)).ToList();
                }
                
            }
            else
            {
                if (o_GENM_INSPECCION.CT_GENM_PAIS.XPAIS == null)
                {
                    ViewBag.ListaPais = new T_GENM_PAIS_LN().prd_select_pais();
                    ViewBag.ListaCiudad = new List<T_GENM_CIUDAD>();
                }
                else
                {
                    ViewBag.ListaPais = new T_GENM_PAIS_LN().prd_select_pais();
                    ViewBag.ListaCiudad = new T_GENM_CIUDAD_LN().prd_select_cb_ciudad(o_GENM_INSPECCION.CT_GENM_PAIS.XPAIS);
                }

                if (o_GENM_INSPECCION.XDEPARTAMENTO == null)
                {
                    ViewBag.ListaDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_select_departamento();
                    ViewBag.ListaProvincia = new List<T_GENM_PROVINCIA>();
                    ViewBag.ListaDistrito = new List<T_GENM_DISTRITO>();
                }
                else
                {
                    ViewBag.ListaDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_select_departamento();
                    ViewBag.ListaProvincia = new T_GENM_PROVINCIA_LN().prd_select_provicnia(o_GENM_INSPECCION.XDEPARTAMENTO);
                    ViewBag.ListaDistrito = new T_GENM_DISTRITO_LN().prd_select_distrito(o_GENM_INSPECCION.CT_GENM_PROVINCIA.XPROVINCIA);
                }

                ViewBag.ListarTipoLugar = new T_MAE_TIPO_LUGAR_DS_LN().prd_select_tipo_lugar_ds();
                ViewBag.ListarAerodromo = new T_MAE_AERODROMO_LN().prd_sel_cb_aerodromo();
                ViewBag.ListarHelipuerto = new T_GENM_HELIPUERTO_LN().prd_sel_cb_helipuerto();
                ViewBag.ListaMatricula = new T_GENM_BANDEJA_LN().prd_sel_per_juri_razon_social(o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_PERSONA_JURIDICA);
                
                if (id_cordinacion_tecnica == (int)UtilFactoria.EnumCoordinacionTecnica.AVSEC)
                {
                    string ciudad = CShrapEncryption.DecryptString(o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_CIUDAD.Trim(), VariablesWeb.AuthKey);
                    ViewBag.ListarTipoLugarAvsec = new T_MAE_TIPO_LUGAR_DS_LN().prd_select_tip_lug_avse_ds().Where(p => p.ID_TIPO_LUGAR_DS != (int)UtilFactoria.EnumInspeccionTipoLugar.Id_Ubigeo).ToList();
                    ViewBag.ListarAerodromoAvsec = new T_MAE_AERODROMO_LN().prd_sel_cb_aerodromo().Where(p => p.ID_CIUDAD == Convert.ToInt32(ciudad)).ToList();
                    ViewBag.ListarHelipuertoAvsec = new T_GENM_HELIPUERTO_LN().prd_sel_cb_helipuerto().Where(p => p.ID_CIUDAD == Convert.ToInt32(ciudad)).ToList();
                }
                
            }


        }

        private void LlenarCombosInspeccionBase(T_GENM_INSPECCION o_GENM_INSPECCION)
        {
           
            if (o_GENM_INSPECCION.XINSPECCION.Trim().Equals(string.Empty))
            {

                //ViewBag.ListaPais = new T_GENM_PAIS_LN().prd_select_pais_Sin_Peru();
                ViewBag.ListaPais = new T_GENM_PAIS_LN().prd_select_pais();
                ViewBag.ListaCiudad = new List<T_GENM_CIUDAD>();
                ViewBag.ListaDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_select_departamento();
                ViewBag.ListaProvincia = new List<T_GENM_PROVINCIA>();
                ViewBag.ListaDistrito = new List<T_GENM_DISTRITO>();
                ViewBag.ListarTipoLugar = new T_MAE_TIPO_LUGAR_DS_LN().prd_select_tipo_lugar_ds();
                ViewBag.ListarAerodromo = new T_MAE_AERODROMO_LN().prd_sel_cb_aerodromo();
                ViewBag.ListarHelipuerto = new T_GENM_HELIPUERTO_LN().prd_sel_cb_helipuerto();

            }
            else
            {
                if (o_GENM_INSPECCION.CT_GENM_PAIS.XPAIS == null)
                {
                    ViewBag.ListaPais = new T_GENM_PAIS_LN().prd_select_pais();
                    ViewBag.ListaCiudad = new List<T_GENM_CIUDAD>();
                }
                else
                {
                    ViewBag.ListaPais = new T_GENM_PAIS_LN().prd_select_pais();
                    ViewBag.ListaCiudad = new T_GENM_CIUDAD_LN().prd_select_cb_ciudad(o_GENM_INSPECCION.CT_GENM_PAIS.XPAIS);
                }

                if (o_GENM_INSPECCION.XDEPARTAMENTO == null)
                {
                    ViewBag.ListaDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_select_departamento();
                    ViewBag.ListaProvincia = new List<T_GENM_PROVINCIA>();
                    ViewBag.ListaDistrito = new List<T_GENM_DISTRITO>();
                }
                else
                {
                    ViewBag.ListaDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_select_departamento();
                    ViewBag.ListaProvincia = new T_GENM_PROVINCIA_LN().prd_select_provicnia(o_GENM_INSPECCION.XDEPARTAMENTO);
                    ViewBag.ListaDistrito = new T_GENM_DISTRITO_LN().prd_select_distrito(o_GENM_INSPECCION.CT_GENM_PROVINCIA.XPROVINCIA);
                }

                ViewBag.ListarTipoLugar = new T_MAE_TIPO_LUGAR_DS_LN().prd_select_tipo_lugar_ds();
                ViewBag.ListarAerodromo = new T_MAE_AERODROMO_LN().prd_sel_cb_aerodromo();
                ViewBag.ListarHelipuerto = new T_GENM_HELIPUERTO_LN().prd_sel_cb_helipuerto();
                ViewBag.ListaMatricula = new T_GENM_BANDEJA_LN().prd_sel_per_juri_razon_social(o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_PERSONA_JURIDICA);
                               

            }


        }

        /**/
        [UserSystem]
        public ActionResult IndexAerodromo(string Index = "")
        {
            if (String.IsNullOrEmpty(Index)) return HttpNotFound("No se suministro el parámetro correcto.");

            T_GENM_PLAN_VIGILANCIA_DS o_PlanVigilanciaDS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_det_plan_vigilancia_ds(Index);
            //List<T_GENM_GIRO> Giros = new T_GENM_GIRO_LN().prd_select_giro_x_coordinacion(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)));
            List<T_MAE_MES> Meses = new T_MAE_MES_LN().prd_select_mes();

            ViewBag.ListGiro = new T_GEND_ACTIVIDAD_DS_LN().prd_select_coord_x_giro_habil(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);
            ViewBag.ListMes = Meses;
            ViewBag.ListaAerodromo = new List<T_MAE_AERODROMO>();

            var mes_pa = DateTime.Now.Month.ToString();
            o_PlanVigilanciaDS.ID_MES = Convert.ToInt32(mes_pa);

            return View(o_PlanVigilanciaDS);

        }

        [UserSystem]
        public ActionResult IndexAvsec(string Index = "")
        {
            if (String.IsNullOrEmpty(Index)) return HttpNotFound("No se suministro el parámetro correcto.");

            T_GENM_PLAN_VIGILANCIA_DS o_PlanVigilanciaDS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_det_plan_vigilancia_ds(Index);

            ViewBag.ListMes = new T_MAE_MES_LN().prd_select_mes();
            ViewBag.ListaCiudad = new T_GENM_CIUDAD_LN().prd_select_pais_ciudad_ds();

            var mes_pa = DateTime.Now.Month.ToString();
            o_PlanVigilanciaDS.ID_MES = Convert.ToInt32(mes_pa);

            return View(o_PlanVigilanciaDS);
        }
        /**/
        [UserSystem]
        public ActionResult Index(string Index = "")
        {
            if (String.IsNullOrEmpty(Index)) return HttpNotFound("No se suministro el parámetro correcto.");

            T_GENM_PLAN_VIGILANCIA_DS o_PlanVigilanciaDS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_det_plan_vigilancia_ds(Index);

            //ViewBag.ListGiro = new T_GEND_ACTIVIDAD_DS_LN().prd_select_coord_x_giro_habil(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);
            List<T_GENM_GIRO> l_T_Genm_Giro = new T_GEND_ACTIVIDAD_DS_LN().prd_select_coord_x_giro_habil(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);
            ViewBag.ListGiro = l_T_Genm_Giro;
            ViewBag.ListMes = new T_MAE_MES_LN().prd_select_mes();

            o_PlanVigilanciaDS.XGIRO = l_T_Genm_Giro.Select(x => x.XGIRO).ToList();

            var mes_pa = DateTime.Now.Month.ToString();
            o_PlanVigilanciaDS.ID_MES = Convert.ToInt32(mes_pa);

            return View(o_PlanVigilanciaDS);

        }
        /*AGREGADO*/        
        /*AGREGADO*/
        [UserSystem]
        public ActionResult IndexAirOpe(string Index = "")
        {
            if (String.IsNullOrEmpty(Index)) return HttpNotFound("No se suministro el parámetro correcto.");

            T_GENM_PLAN_VIGILANCIA_DS o_PlanVigilanciaDS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_det_plan_vigilancia_ds(Index);
                        
            ViewBag.ListPersonaJuridica = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_air_ope_coord_tecnica_insp_int(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);
            ViewBag.ListMes = new T_MAE_MES_LN().prd_select_mes();

            var mes_pa = DateTime.Now.Month.ToString();
            o_PlanVigilanciaDS.ID_MES = Convert.ToInt32(mes_pa);

            return View(o_PlanVigilanciaDS);

        }

        /*AGREGADO*/
        [UserSystem]
        [AjaxOnly]
        public ActionResult GetActividades(string XID_PLAN_VIGILANCIA_DS = "", string XID_DIRECCION_COORDINACION = "", int ID_GIRO = 0, List<int> ID_PERSONA_JURIDICA = null, string XID_ANO = "", int ID_MES = 0)
        {
            string XID_PERSONA_JURIDICA = ID_PERSONA_JURIDICA == null ? "" : String.Join(",", ID_PERSONA_JURIDICA.ToArray()); ;
            int XID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);

            List<T_GEND_ACTIVIDAD_DS> Actividades = new T_GEND_ACTIVIDAD_DS_LN().prd_select_actividad_ds(XID_DIRECCION_COORDINACION, ID_MES, XID_ANO, ID_GIRO, XID_PERSONA_JURIDICA, XID_PLAN_VIGILANCIA_DS, XID_INSPECTOR);

            return Json(Actividades, JsonRequestBehavior.AllowGet);
        }


        [UserSystem]
        public ActionResult NewInspeccion(string Index = "")
        {
            T_GENM_INSPECCION o_GENM_INSPECCION = new T_GENM_INSPECCION();

            return PartialView("NewInspeccion", o_GENM_INSPECCION);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveInspeccion(T_GENM_INSPECCION oInspeccion)
        {
            oInspeccion.FEC_ACT = DateTime.Now;
            oInspeccion.FEC_REG = DateTime.Now;

            var valido = TryUpdateModel<T_GENM_INSPECCION>(oInspeccion);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultDiscrepancia = new Dictionary<string, object>();
            string id_inspeccion = "";

            try
            {
                if (oInspeccion.XINSPECCION.Trim().Equals(string.Empty))
                {
                    oInspeccion.FEC_REG = Variables.FechaHoy;
                    oInspeccion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oInspeccion.FLG_ESTADO = true;
                    result = new T_GENM_INSPECCION_LN().prd_inserta_Inspeccion(oInspeccion);
                    id_inspeccion = Convert.ToString(result["Id_Inspeccion"]);
                }
                else
                {
                    oInspeccion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oInspeccion.FEC_ACT = Variables.FechaHoy;
                    oInspeccion.FLG_ESTADO = true;

                    result = new T_GENM_INSPECCION_LN().prd_actualiza_inspeccion(oInspeccion);
                    id_inspeccion = oInspeccion.XINSPECCION;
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

            return Json(new
            {
                rpta = valido,
                inspeccion = id_inspeccion,
                errores = Utiles.GetErrorsFromModelState(ModelState)
            }, JsonRequestBehavior.AllowGet);

        }
        
        [UserSystemAttribute]
        [HttpPost]
        public ActionResult SaveInspeccionNoProgramada(T_GEND_ACTIVIDAD_DS oActividad, T_GENM_INSPECCION oInspeccion)
        {
            
            oInspeccion.FEC_ACT = DateTime.Now;
            oInspeccion.FEC_REG = DateTime.Now;

            string r1 = CShrapEncryption.DecryptString(oInspeccion.XACTIVIDAD_DS, VariablesWeb.AuthKey);

            var valido = TryUpdateModel<T_GENM_INSPECCION>(oInspeccion);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultDiscrepancia = new Dictionary<string, object>();
            Dictionary<string, object> resultActividad = new Dictionary<string, object>();
            string id_inspeccion = "";

            try
            {
                int IdCoordinacionTecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                if (oInspeccion.XINSPECCION.Trim().Equals(string.Empty))
                {

                    oActividad.FEC_REG = Variables.FechaHoy;
                    oActividad.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oActividad.ID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
                    oActividad.ID_TIPO_ACTIVIDAD_DS = (int)UtilFactoria.EnumTipoActividad.Id_NoProgramada;
                    oActividad.ID_GIRO = Convert.ToInt32(CShrapEncryption.DecryptString(oInspeccion.XGIRO.Split('^')[1], VariablesWeb.AuthKey));
                    oActividad.ID_HABILITACION = Convert.ToInt32(CShrapEncryption.DecryptString(oInspeccion.XGIRO.Split('^')[2], VariablesWeb.AuthKey));
                    if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Operaciones || IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Financiera)
                    {
                        oActividad.ID_AERODROMO = Convert.ToInt32(oActividad.ID_AERODROMO);
                        oActividad.ID_HELIPUERTO = Convert.ToInt32(oActividad.ID_HELIPUERTO);
                    }
                    else
                    {
                        oActividad.ID_AERODROMO = Convert.ToInt32(CShrapEncryption.DecryptString(oActividad.XID_AERODROMO, VariablesWeb.AuthKey));
                        oActividad.ID_HELIPUERTO = Convert.ToInt32(CShrapEncryption.DecryptString(oActividad.XID_HELIPUERTO, VariablesWeb.AuthKey));                        
                    }
                    oActividad.XID_PERSONA_JURIDICA = CShrapEncryption.DecryptString(oActividad.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);

                    if (Convert.ToInt32(oActividad.XID_TIPO_INSPECCION) == (int)EnumTipoInspeccion.IdInspeccionBase || Convert.ToInt32(oActividad.XID_TIPO_INSPECCION) == (int)EnumTipoInspeccion.IdInspeccionCiac || Convert.ToInt32(oActividad.XID_TIPO_INSPECCION) == (int)EnumTipoInspeccion.IdInspeccionCiac2)
                    {
                        if (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Operaciones) || IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                        {
                            oActividad.ID_INSPECTOR_OPS = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Operaciones)) ? oActividad.ID_INSPECTOR : 0;
                            oActividad.ID_INSPECTOR_AIR = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Aeronavegavilidad)) ? oActividad.ID_INSPECTOR : 0;

                            resultActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_orden_insp_no_programada_base(oActividad);

                            if (Convert.ToBoolean(resultActividad["flag"]))
                            {
                                if (oActividad.XID_INSPECTOR_OTRO != null)
                                {
                                    foreach (int obj in oActividad.XID_INSPECTOR_OTRO)
                                    {
                                        T_GEND_INSPEC_BASE_DET_INSPEC T_Gend_Inspec_Base_Det_Inspec = new T_GEND_INSPEC_BASE_DET_INSPEC();
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECTOR = obj;
                                        T_Gend_Inspec_Base_Det_Inspec.FLG_ESTADO = true;
                                        T_Gend_Inspec_Base_Det_Inspec.FEC_REG = DateTime.Now;
                                        T_Gend_Inspec_Base_Det_Inspec.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE_DETALLE = Convert.ToInt32(resultActividad["Out_Id_Inspec_Base_Detalle"].ToString());
                                        T_Gend_Inspec_Base_Det_Inspec.ID_ACTIVIDAD = Convert.ToInt32(resultActividad["Out_Id_Actividad"].ToString());
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE = Convert.ToInt32(resultActividad["Out_Id_Inspeccion_Base"].ToString());

                                        Dictionary<string, object> resultDetalle = new Dictionary<string, object>();
                                        resultDetalle = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_det_inp_base(T_Gend_Inspec_Base_Det_Inspec);

                                    }
                                }
                                
                            }
                        }
                        else
                        {                            
                            resultActividad = new T_GENM_INSPECCION_LN().prd_create_orden_inspeccion_no_prog(oActividad);                                                   
                        }
                    }
                    else if (Convert.ToInt32(oActividad.XID_TIPO_INSPECCION) == (int)EnumTipoInspeccion.IdInspeccionOMA || Convert.ToInt32(oActividad.XID_TIPO_INSPECCION) == (int)EnumTipoInspeccion.IdInspeccionOMAE || Convert.ToInt32(oActividad.XID_TIPO_INSPECCION) == (int)EnumTipoInspeccion.IdInspeccionCITM)
                    {
                        if ( IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad )
                        {
                            oActividad.ID_INSPECTOR_AIR = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Aeronavegavilidad)) ? oActividad.ID_INSPECTOR : 0;

                            resultActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_insert_insp_no_prog_base(oActividad);

                            if (Convert.ToBoolean(resultActividad["flag"]))
                            {
                                if (oActividad.XID_INSPECTOR_OTRO != null)
                                {
                                    foreach (int obj in oActividad.XID_INSPECTOR_OTRO)
                                    {
                                        T_GEND_INSPEC_BASE_DET_INSPEC T_Gend_Inspec_Base_Det_Inspec = new T_GEND_INSPEC_BASE_DET_INSPEC();
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECTOR = obj;
                                        T_Gend_Inspec_Base_Det_Inspec.FLG_ESTADO = true;
                                        T_Gend_Inspec_Base_Det_Inspec.FEC_REG = DateTime.Now;
                                        T_Gend_Inspec_Base_Det_Inspec.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE_DETALLE = Convert.ToInt32(resultActividad["Out_Id_Inspec_Base_Detalle"].ToString());
                                        T_Gend_Inspec_Base_Det_Inspec.ID_ACTIVIDAD = Convert.ToInt32(resultActividad["Out_Id_Actividad"].ToString());
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE = Convert.ToInt32(resultActividad["Out_Id_Inspeccion_Base"].ToString());

                                        Dictionary<string, object> resultDetalle = new Dictionary<string, object>();
                                        resultDetalle = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_det_inp_base(T_Gend_Inspec_Base_Det_Inspec);

                                    }
                                }

                            }
                        }
                        else
                        {
                            resultActividad = new T_GENM_INSPECCION_LN().prd_create_orden_inspeccion_no_prog(oActividad);
                        }
                    }
                    else if (Convert.ToInt32(oActividad.XID_TIPO_INSPECCION) == (int)EnumTipoInspeccion.IdInspeccionCiac1 )
                    {
                        if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Operaciones)
                        {
                            oActividad.ID_INSPECTOR_OPS = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Operaciones)) ? oActividad.ID_INSPECTOR : 0;

                            resultActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_insert_no_prog_ops_base(oActividad);

                            if (Convert.ToBoolean(resultActividad["flag"]))
                            {
                                if (oActividad.XID_INSPECTOR_OTRO != null)
                                {
                                    foreach (int obj in oActividad.XID_INSPECTOR_OTRO)
                                    {
                                        T_GEND_INSPEC_BASE_DET_INSPEC T_Gend_Inspec_Base_Det_Inspec = new T_GEND_INSPEC_BASE_DET_INSPEC();
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECTOR = obj;
                                        T_Gend_Inspec_Base_Det_Inspec.FLG_ESTADO = true;
                                        T_Gend_Inspec_Base_Det_Inspec.FEC_REG = DateTime.Now;
                                        T_Gend_Inspec_Base_Det_Inspec.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE_DETALLE = Convert.ToInt32(resultActividad["Out_Id_Inspec_Base_Detalle"].ToString());
                                        T_Gend_Inspec_Base_Det_Inspec.ID_ACTIVIDAD = Convert.ToInt32(resultActividad["Out_Id_Actividad"].ToString());
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE = Convert.ToInt32(resultActividad["Out_Id_Inspeccion_Base"].ToString());

                                        Dictionary<string, object> resultDetalle = new Dictionary<string, object>();
                                        resultDetalle = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_det_inp_base(T_Gend_Inspec_Base_Det_Inspec);

                                    }
                                }

                            }
                        }
                        else
                        {
                            resultActividad = new T_GENM_INSPECCION_LN().prd_create_orden_inspeccion_no_prog(oActividad);
                        }
                    }
                    else
                    {                        
                            resultActividad = new T_GENM_INSPECCION_LN().prd_create_orden_inspeccion_no_prog(oActividad);                         
                    }

                    if (Convert.ToBoolean(resultActividad["flag"]))
                    {
                        oInspeccion.FEC_REG = Variables.FechaHoy;
                        oInspeccion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oInspeccion.FLG_ESTADO = true;
                        string id_actividad = CShrapEncryption.EncryptString(resultActividad["Out_Id_Actividad"].ToString(), VariablesWeb.AuthKey);
                        string XGIRO = oInspeccion.XGIRO;

                        oActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_detalle_actividas_ds(id_actividad);
                        oInspeccion.XACTIVIDAD_DS = oActividad.XID_ACTIVIDAD_DS;
                        string N1 = CShrapEncryption.DecryptString(oActividad.XID_ACTIVIDAD_DS, VariablesWeb.AuthKey);
                        oInspeccion.XTIPO_ACTIVIDAD_DS = oActividad.XID_TIPO_ACTIVIDAD_DS;
                        string N2 = CShrapEncryption.DecryptString(oActividad.XID_TIPO_ACTIVIDAD_DS, VariablesWeb.AuthKey);
                        oInspeccion.XPERSONA_JURIDICA = oActividad.XID_PERSONA_JURIDICA;
                        oInspeccion.XTIPO_INSPECCION = oActividad.XID_TIPO_INSPECCION;
                        oInspeccion.XGIRO = XGIRO.Split('^')[1];
                        oInspeccion.XHABILITACION = XGIRO.Split('^')[2];
                        oInspeccion.ID_AERODROMO = oActividad.ID_AERODROMO;
                        oInspeccion.ID_HELIPUERTO = oActividad.ID_HELIPUERTO;

                        result = new T_GENM_INSPECCION_LN().prd_inserta_Inspeccion(oInspeccion);
                        id_inspeccion = Convert.ToString(result["Id_Inspeccion"]);
                    }
                }
                else
                {

                    oActividad.ID_INSPECTOR_OPS = 0;
                    oActividad.ID_INSPECTOR_AIR = 0;
                    oActividad.FEC_REG = Variables.FechaHoy;
                    oActividad.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oActividad.ID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
                    oActividad.ID_TIPO_ACTIVIDAD_DS = (int)UtilFactoria.EnumTipoActividad.Id_NoProgramada;
                    oActividad.ID_GIRO = Convert.ToInt32(CShrapEncryption.DecryptString(oInspeccion.XGIRO.Split('^')[1], VariablesWeb.AuthKey));
                    oActividad.ID_HABILITACION = Convert.ToInt32(CShrapEncryption.DecryptString(oInspeccion.XGIRO.Split('^')[2], VariablesWeb.AuthKey));
                    oActividad.XID_ACTIVIDAD_DS = oInspeccion.XACTIVIDAD_DS;
                    if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Operaciones || IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Financiera)
                    {
                        oActividad.ID_AERODROMO = Convert.ToInt32(oActividad.ID_AERODROMO);
                        oActividad.ID_HELIPUERTO = Convert.ToInt32(oActividad.ID_HELIPUERTO);
                    }
                    else
                    {
                        oActividad.ID_AERODROMO = Convert.ToInt32(CShrapEncryption.DecryptString(oActividad.XID_AERODROMO, VariablesWeb.AuthKey));
                        oActividad.ID_HELIPUERTO = Convert.ToInt32(CShrapEncryption.DecryptString(oActividad.XID_HELIPUERTO, VariablesWeb.AuthKey));
                    }
                    oActividad.XID_PERSONA_JURIDICA = CShrapEncryption.DecryptString(oActividad.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);

                    if (Convert.ToInt32(oActividad.XID_TIPO_INSPECCION) == (int)EnumTipoInspeccion.IdInspeccionBase || Convert.ToInt32(oActividad.XID_TIPO_INSPECCION) == (int)EnumTipoInspeccion.IdInspeccionCiac || Convert.ToInt32(oActividad.XID_TIPO_INSPECCION) == (int)EnumTipoInspeccion.IdInspeccionCiac2 )
                    {
                        if (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Operaciones) || IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                        {
                            oActividad.ID_INSPECTOR_OPS = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Operaciones)) ? oActividad.ID_INSPECTOR : 0;
                            oActividad.ID_INSPECTOR_AIR = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Aeronavegavilidad)) ? oActividad.ID_INSPECTOR : 0;

                            resultActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_actualiza_orden_insp_no_programada_base(oActividad);

                            if (Convert.ToBoolean(resultActividad["flag"]))
                            {
                                if (oActividad.XID_INSPECTOR_OTRO != null)
                                {
                                    foreach (int obj in oActividad.XID_INSPECTOR_OTRO)
                                    {
                                        T_GEND_INSPEC_BASE_DET_INSPEC T_Gend_Inspec_Base_Det_Inspec = new T_GEND_INSPEC_BASE_DET_INSPEC();
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECTOR = obj;
                                        T_Gend_Inspec_Base_Det_Inspec.FLG_ESTADO = true;
                                        T_Gend_Inspec_Base_Det_Inspec.FEC_REG = DateTime.Now;
                                        T_Gend_Inspec_Base_Det_Inspec.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE_DETALLE = Convert.ToInt32(resultActividad["Out_Id_Inspec_Base_Detalle"].ToString());
                                        T_Gend_Inspec_Base_Det_Inspec.ID_ACTIVIDAD = Convert.ToInt32(resultActividad["Out_Id_Actividad"].ToString());
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE = Convert.ToInt32(resultActividad["Out_Id_Inspeccion_Base"].ToString());

                                        Dictionary<string, object> resultDetalle = new Dictionary<string, object>();
                                        resultDetalle = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_det_inp_base(T_Gend_Inspec_Base_Det_Inspec);

                                    }
                                }
                            }
                        }
                        else
                        {
                            result = new T_GEND_ACTIVIDAD_DS_LN().prd_actualiza_orden_inspeccion(oActividad);
                        }
                    }
                    else if (Convert.ToInt32(oActividad.XID_TIPO_INSPECCION) == (int)EnumTipoInspeccion.IdInspeccionOMA || Convert.ToInt32(oActividad.XID_TIPO_INSPECCION) == (int)EnumTipoInspeccion.IdInspeccionOMAE || Convert.ToInt32(oActividad.XID_TIPO_INSPECCION) == (int)EnumTipoInspeccion.IdInspeccionCITM)
                    {
                        if ( IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad )
                        {
                            oActividad.ID_INSPECTOR_AIR = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Aeronavegavilidad)) ? oActividad.ID_INSPECTOR : 0;

                            resultActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_actua_insp_no_prog_base(oActividad);

                            if (Convert.ToBoolean(resultActividad["flag"]))
                            {
                                if (oActividad.XID_INSPECTOR_OTRO != null)
                                {
                                    foreach (int obj in oActividad.XID_INSPECTOR_OTRO)
                                    {
                                        T_GEND_INSPEC_BASE_DET_INSPEC T_Gend_Inspec_Base_Det_Inspec = new T_GEND_INSPEC_BASE_DET_INSPEC();
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECTOR = obj;
                                        T_Gend_Inspec_Base_Det_Inspec.FLG_ESTADO = true;
                                        T_Gend_Inspec_Base_Det_Inspec.FEC_REG = DateTime.Now;
                                        T_Gend_Inspec_Base_Det_Inspec.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE_DETALLE = Convert.ToInt32(resultActividad["Out_Id_Inspec_Base_Detalle"].ToString());
                                        T_Gend_Inspec_Base_Det_Inspec.ID_ACTIVIDAD = Convert.ToInt32(resultActividad["Out_Id_Actividad"].ToString());
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE = Convert.ToInt32(resultActividad["Out_Id_Inspeccion_Base"].ToString());

                                        Dictionary<string, object> resultDetalle = new Dictionary<string, object>();
                                        resultDetalle = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_det_inp_base(T_Gend_Inspec_Base_Det_Inspec);

                                    }
                                }
                            }
                        }
                        else
                        {
                            result = new T_GEND_ACTIVIDAD_DS_LN().prd_actualiza_orden_inspeccion(oActividad);
                        }
                    }
                    else if (Convert.ToInt32(oActividad.XID_TIPO_INSPECCION) == (int)EnumTipoInspeccion.IdInspeccionCiac1 )
                    {
                        if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Operaciones)
                        {
                            oActividad.ID_INSPECTOR_OPS = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Operaciones)) ? oActividad.ID_INSPECTOR : 0;

                            resultActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_actua_no_prog_ope_base(oActividad);

                            if (Convert.ToBoolean(resultActividad["flag"]))
                            {
                                if (oActividad.XID_INSPECTOR_OTRO != null)
                                {
                                    foreach (int obj in oActividad.XID_INSPECTOR_OTRO)
                                    {
                                        T_GEND_INSPEC_BASE_DET_INSPEC T_Gend_Inspec_Base_Det_Inspec = new T_GEND_INSPEC_BASE_DET_INSPEC();
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECTOR = obj;
                                        T_Gend_Inspec_Base_Det_Inspec.FLG_ESTADO = true;
                                        T_Gend_Inspec_Base_Det_Inspec.FEC_REG = DateTime.Now;
                                        T_Gend_Inspec_Base_Det_Inspec.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE_DETALLE = Convert.ToInt32(resultActividad["Out_Id_Inspec_Base_Detalle"].ToString());
                                        T_Gend_Inspec_Base_Det_Inspec.ID_ACTIVIDAD = Convert.ToInt32(resultActividad["Out_Id_Actividad"].ToString());
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE = Convert.ToInt32(resultActividad["Out_Id_Inspeccion_Base"].ToString());

                                        Dictionary<string, object> resultDetalle = new Dictionary<string, object>();
                                        resultDetalle = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_det_inp_base(T_Gend_Inspec_Base_Det_Inspec);

                                    }
                                }
                            }
                        }
                        else
                        {
                            result = new T_GEND_ACTIVIDAD_DS_LN().prd_actualiza_orden_inspeccion(oActividad);
                        }
                    }
                    else
                    {
                        result = new T_GEND_ACTIVIDAD_DS_LN().prd_actualiza_orden_inspeccion(oActividad);
                    }


                    oActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_detalle_actividas_ds(oInspeccion.XACTIVIDAD_DS);

                    string activ = CShrapEncryption.DecryptString(oInspeccion.XACTIVIDAD_DS, VariablesWeb.AuthKey);
                    string XGIRO = oInspeccion.XGIRO;

                    oInspeccion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oInspeccion.FEC_ACT = Variables.FechaHoy;
                    oInspeccion.FLG_ESTADO = true;
                    oInspeccion.XPERSONA_JURIDICA = oInspeccion.XPERSONA_JURIDICA;
                    oInspeccion.XTIPO_INSPECCION = CShrapEncryption.EncryptString(oInspeccion.XTIPO_INSPECCION, VariablesWeb.AuthKey);
                    oInspeccion.XGIRO = XGIRO.Split('^')[1];
                    oInspeccion.XHABILITACION = XGIRO.Split('^')[2];
                    oInspeccion.ID_AERODROMO = oActividad.ID_AERODROMO;
                    oInspeccion.ID_HELIPUERTO = oActividad.ID_HELIPUERTO;

                    result = new T_GENM_INSPECCION_LN().prd_actualiza_inspeccion(oInspeccion);
                    id_inspeccion = oInspeccion.XINSPECCION;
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

            return Json(new
            {
                rpta = true,
                inspeccion = id_inspeccion,
                actividad = oActividad.XID_ACTIVIDAD_DS,
                persona_juridica = oActividad.XID_PERSONA_JURIDICA,
                tipo_inspeccion = oActividad.XID_TIPO_ACTIVIDAD_DS,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                isRedirect = false,
                redirectUrl = string.Empty
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public ActionResult SaveInspeccionNoProgramadaAvsec(T_GEND_ACTIVIDAD_DS oActividad, T_GENM_INSPECCION oInspeccion)
        {

            oInspeccion.FEC_ACT = DateTime.Now;
            oInspeccion.FEC_REG = DateTime.Now;

            string r1 = CShrapEncryption.DecryptString(oInspeccion.XACTIVIDAD_DS, VariablesWeb.AuthKey);

            var valido = TryUpdateModel<T_GENM_INSPECCION>(oInspeccion);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultDiscrepancia = new Dictionary<string, object>();
            Dictionary<string, object> resultActividad = new Dictionary<string, object>();
            string id_inspeccion = "";

            try
            {
                int IdCoordinacionTecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                if (oInspeccion.XINSPECCION.Trim().Equals(string.Empty))
                {

                    oActividad.FEC_REG = Variables.FechaHoy;
                    oActividad.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oActividad.ID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
                    oActividad.ID_TIPO_ACTIVIDAD_DS = (int)UtilFactoria.EnumTipoActividad.Id_NoProgramada;
                    oActividad.ID_PERSONA_JURIDICA = Convert.ToInt32(CShrapEncryption.DecryptString(oActividad.XID_PERSONA_JURIDICA.Split('^')[0].Trim(), VariablesWeb.AuthKey));
                    oActividad.ID_GIRO = Convert.ToInt32(CShrapEncryption.DecryptString(oActividad.XID_PERSONA_JURIDICA.Split('^')[1].Trim(), VariablesWeb.AuthKey));
                    oActividad.ID_HABILITACION = Convert.ToInt32(CShrapEncryption.DecryptString(oActividad.XID_PERSONA_JURIDICA.Split('^')[2].Trim(), VariablesWeb.AuthKey));
                    oActividad.ID_AERODROMO = Convert.ToInt32(oActividad.ID_AERODROMO);
                    oActividad.ID_HELIPUERTO = Convert.ToInt32(oActividad.ID_HELIPUERTO);
                    oActividad.XID_CIUDAD = oActividad.XID_CIUDAD.Trim();

                    /*
                    oActividad.ID_GIRO = Convert.ToInt32(CShrapEncryption.DecryptString(oInspeccion.XGIRO.Split('^')[1], VariablesWeb.AuthKey));
                    oActividad.ID_HABILITACION = Convert.ToInt32(CShrapEncryption.DecryptString(oInspeccion.XGIRO.Split('^')[2], VariablesWeb.AuthKey));
                    oActividad.ID_AERODROMO = Convert.ToInt32(CShrapEncryption.DecryptString(oActividad.XID_AERODROMO, VariablesWeb.AuthKey));
                    oActividad.ID_HELIPUERTO = Convert.ToInt32(CShrapEncryption.DecryptString(oActividad.XID_HELIPUERTO, VariablesWeb.AuthKey));
                    oActividad.XID_PERSONA_JURIDICA = CShrapEncryption.DecryptString(oActividad.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    */
                    if (Convert.ToInt32(oActividad.XID_TIPO_INSPECCION) == (int)EnumTipoInspeccion.IdInspeccionBase || Convert.ToInt32(oActividad.XID_TIPO_INSPECCION) == (int)EnumTipoInspeccion.IdInspeccionCiac)
                    {
                        if (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Operaciones) || IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                        {
                            oActividad.ID_INSPECTOR_OPS = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Operaciones)) ? oActividad.ID_INSPECTOR : 0;
                            oActividad.ID_INSPECTOR_AIR = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Aeronavegavilidad)) ? oActividad.ID_INSPECTOR : 0;

                            resultActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_orden_insp_no_programada_base(oActividad);

                            if (Convert.ToBoolean(resultActividad["flag"]))
                            {
                                foreach (int obj in oActividad.XID_INSPECTOR_OTRO)
                                {
                                    T_GEND_INSPEC_BASE_DET_INSPEC T_Gend_Inspec_Base_Det_Inspec = new T_GEND_INSPEC_BASE_DET_INSPEC();
                                    T_Gend_Inspec_Base_Det_Inspec.ID_INSPECTOR = obj;
                                    T_Gend_Inspec_Base_Det_Inspec.FLG_ESTADO = true;
                                    T_Gend_Inspec_Base_Det_Inspec.FEC_REG = DateTime.Now;
                                    T_Gend_Inspec_Base_Det_Inspec.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                    T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE_DETALLE = Convert.ToInt32(resultActividad["Out_Id_Inspec_Base_Detalle"].ToString());
                                    T_Gend_Inspec_Base_Det_Inspec.ID_ACTIVIDAD = Convert.ToInt32(resultActividad["Out_Id_Actividad"].ToString());
                                    T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE = Convert.ToInt32(resultActividad["Out_Id_Inspeccion_Base"].ToString());

                                    Dictionary<string, object> resultDetalle = new Dictionary<string, object>();
                                    resultDetalle = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_det_inp_base(T_Gend_Inspec_Base_Det_Inspec);

                                }
                            }
                        }
                        else
                        {
                            resultActividad = new T_GENM_INSPECCION_LN().prd_create_orden_inspeccion_no_prog(oActividad);
                        }
                    }
                    else
                    {
                        resultActividad = new T_GENM_INSPECCION_LN().prd_create_orde_inspec_no_prog_avsec(oActividad);
                    }

                    if (Convert.ToBoolean(resultActividad["flag"]))
                    {
                        oInspeccion.FEC_REG = Variables.FechaHoy;
                        oInspeccion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oInspeccion.FLG_ESTADO = true;
                        string id_actividad = CShrapEncryption.EncryptString(resultActividad["Out_Id_Actividad"].ToString(), VariablesWeb.AuthKey);
                        
                        //string XGIRO = oInspeccion.XGIRO;
                        string XPERSONAJURIDICA = oInspeccion.XPERSONA_JURIDICA;

                        oActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_detalle_actividas_ds(id_actividad);
                        oInspeccion.XACTIVIDAD_DS = oActividad.XID_ACTIVIDAD_DS;
                        string N1 = CShrapEncryption.DecryptString(oActividad.XID_ACTIVIDAD_DS, VariablesWeb.AuthKey);
                        oInspeccion.XTIPO_ACTIVIDAD_DS = oActividad.XID_TIPO_ACTIVIDAD_DS;
                        string N2 = CShrapEncryption.DecryptString(oActividad.XID_TIPO_ACTIVIDAD_DS, VariablesWeb.AuthKey);
                        oInspeccion.XTIPO_INSPECCION = oActividad.XID_TIPO_INSPECCION;
                        
                        //oInspeccion.XPERSONA_JURIDICA = oActividad.XID_PERSONA_JURIDICA;
                        oInspeccion.XPERSONA_JURIDICA = XPERSONAJURIDICA.Split('^')[0];

                        oInspeccion.XGIRO = XPERSONAJURIDICA.Split('^')[1];
                        oInspeccion.XHABILITACION = XPERSONAJURIDICA.Split('^')[2];
                        oInspeccion.ID_AERODROMO = oActividad.ID_AERODROMO;
                        oInspeccion.ID_HELIPUERTO = oActividad.ID_HELIPUERTO;
                        oInspeccion.XID_CIUDAD = oActividad.XID_CIUDAD;
                        

                        result = new T_GENM_INSPECCION_LN().prd_inserta_Inspeccion(oInspeccion);
                        id_inspeccion = Convert.ToString(result["Id_Inspeccion"]);
                    }
                }
                else
                {

                    oActividad.ID_INSPECTOR_OPS = 0;
                    oActividad.ID_INSPECTOR_AIR = 0;
                    oActividad.FEC_REG = Variables.FechaHoy;
                    oActividad.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oActividad.ID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
                    oActividad.ID_TIPO_ACTIVIDAD_DS = (int)UtilFactoria.EnumTipoActividad.Id_NoProgramada;
                    oActividad.XID_ACTIVIDAD_DS = oInspeccion.XACTIVIDAD_DS;

                    string XPERSONA_JURIDICA = oActividad.XID_PERSONA_JURIDICA;

                    
                    oActividad.ID_GIRO = Convert.ToInt32(CShrapEncryption.DecryptString(XPERSONA_JURIDICA.Split('^')[1].Trim(), VariablesWeb.AuthKey));
                    oActividad.ID_HABILITACION = Convert.ToInt32(CShrapEncryption.DecryptString(XPERSONA_JURIDICA.Split('^')[2].Trim(), VariablesWeb.AuthKey));
                    oActividad.ID_AERODROMO = Convert.ToInt32(oActividad.ID_AERODROMO);
                    oActividad.ID_HELIPUERTO = Convert.ToInt32(oActividad.ID_HELIPUERTO);         
                    oActividad.XID_PERSONA_JURIDICA = CShrapEncryption.DecryptString(XPERSONA_JURIDICA.Split('^')[0].Trim(), VariablesWeb.AuthKey);
                    
                    if (Convert.ToInt32(oActividad.XID_TIPO_INSPECCION) == (int)EnumTipoInspeccion.IdInspeccionBase || Convert.ToInt32(oActividad.XID_TIPO_INSPECCION) == (int)EnumTipoInspeccion.IdInspeccionCiac)
                    {
                        if (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Operaciones) || IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                        {
                            oActividad.ID_INSPECTOR_OPS = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Operaciones)) ? oActividad.ID_INSPECTOR : 0;
                            oActividad.ID_INSPECTOR_AIR = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Aeronavegavilidad)) ? oActividad.ID_INSPECTOR : 0;

                            resultActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_actualiza_orden_insp_no_programada_base(oActividad);

                            if (Convert.ToBoolean(resultActividad["flag"]))
                            {
                                foreach (int obj in oActividad.XID_INSPECTOR_OTRO)
                                {
                                    T_GEND_INSPEC_BASE_DET_INSPEC T_Gend_Inspec_Base_Det_Inspec = new T_GEND_INSPEC_BASE_DET_INSPEC();
                                    T_Gend_Inspec_Base_Det_Inspec.ID_INSPECTOR = obj;
                                    T_Gend_Inspec_Base_Det_Inspec.FLG_ESTADO = true;
                                    T_Gend_Inspec_Base_Det_Inspec.FEC_REG = DateTime.Now;
                                    T_Gend_Inspec_Base_Det_Inspec.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                    T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE_DETALLE = Convert.ToInt32(resultActividad["Out_Id_Inspec_Base_Detalle"].ToString());
                                    T_Gend_Inspec_Base_Det_Inspec.ID_ACTIVIDAD = Convert.ToInt32(resultActividad["Out_Id_Actividad"].ToString());
                                    T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE = Convert.ToInt32(resultActividad["Out_Id_Inspeccion_Base"].ToString());

                                    Dictionary<string, object> resultDetalle = new Dictionary<string, object>();
                                    resultDetalle = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_det_inp_base(T_Gend_Inspec_Base_Det_Inspec);

                                }
                            }
                        }
                        else
                        {
                            result = new T_GEND_ACTIVIDAD_DS_LN().prd_actualiza_orden_inspeccion(oActividad);
                        }
                    }
                    else
                    {
                        result = new T_GEND_ACTIVIDAD_DS_LN().prd_actualiza_orden_inspeccion(oActividad);
                    }


                    oActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_detalle_actividas_ds(oInspeccion.XACTIVIDAD_DS);

                    string activ = CShrapEncryption.DecryptString(oInspeccion.XACTIVIDAD_DS, VariablesWeb.AuthKey);
                    //string XPERSONA_JURIDICA = oActividad.XID_PERSONA_JURIDICA;
                    string XPERSONA_JURIDICA_INS = oInspeccion.XPERSONA_JURIDICA;

                    oInspeccion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oInspeccion.FEC_ACT = Variables.FechaHoy;
                    oInspeccion.FLG_ESTADO = true;
                    //oInspeccion.XPERSONA_JURIDICA = oInspeccion.XPERSONA_JURIDICA;
                    oInspeccion.XTIPO_INSPECCION = CShrapEncryption.EncryptString(oInspeccion.XTIPO_INSPECCION, VariablesWeb.AuthKey);
                    oInspeccion.XPERSONA_JURIDICA = XPERSONA_JURIDICA_INS.Split('^')[0];
                    oInspeccion.XGIRO = XPERSONA_JURIDICA_INS.Split('^')[1];
                    oInspeccion.XHABILITACION = XPERSONA_JURIDICA_INS.Split('^')[2];
                    oInspeccion.ID_AERODROMO = oActividad.ID_AERODROMO;
                    oInspeccion.ID_HELIPUERTO = oActividad.ID_HELIPUERTO;
                    oInspeccion.XID_CIUDAD = oActividad.XID_CIUDAD.Trim();

                    result = new T_GENM_INSPECCION_LN().prd_actualiza_inspeccion(oInspeccion);
                    id_inspeccion = oInspeccion.XINSPECCION;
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

            return Json(new
            {
                rpta = true,
                inspeccion = id_inspeccion,
                actividad = oActividad.XID_ACTIVIDAD_DS,
                persona_juridica = oActividad.XID_PERSONA_JURIDICA,
                tipo_inspeccion = oActividad.XID_TIPO_ACTIVIDAD_DS,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                isRedirect = false,
                redirectUrl = string.Empty
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveInspeccionComplementaria(T_GEND_ACTIVIDAD_DS oActividad, T_GENM_INSPECCION oInspeccion)
        {
            oInspeccion.FEC_ACT = DateTime.Now;
            oInspeccion.FEC_REG = DateTime.Now;

            string r1 = CShrapEncryption.DecryptString(oInspeccion.XACTIVIDAD_DS, VariablesWeb.AuthKey);

            var valido = TryUpdateModel<T_GENM_INSPECCION>(oInspeccion);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultDiscrepancia = new Dictionary<string, object>();
            Dictionary<string, object> resultActividad = new Dictionary<string, object>();
            string id_inspeccion = "";

            try
            {
                int IdCoordinacionTecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                if (oInspeccion.XINSPECCION.Trim().Equals(string.Empty))
                {
                    oActividad.FEC_REG = Variables.FechaHoy;
                    oActividad.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oActividad.ID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
                    oActividad.ID_TIPO_ACTIVIDAD_DS = (int)UtilFactoria.EnumTipoActividad.Id_Complementaria;
                    oActividad.ID_GIRO = Convert.ToInt32(CShrapEncryption.DecryptString(oInspeccion.XGIRO.Split('^')[1], VariablesWeb.AuthKey));
                    oActividad.ID_HABILITACION = Convert.ToInt32(CShrapEncryption.DecryptString(oInspeccion.XGIRO.Split('^')[2], VariablesWeb.AuthKey));
                    oActividad.XID_PERSONA_JURIDICA = CShrapEncryption.DecryptString(oActividad.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);

                    if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Operaciones)
                    {
                        oActividad.ID_AERODROMO = Convert.ToInt32(oActividad.ID_AERODROMO);
                    }
                    else
                    {
                        oActividad.ID_AERODROMO = Convert.ToInt32(CShrapEncryption.DecryptString(oActividad.XID_AERODROMO, VariablesWeb.AuthKey));
                    }
                    

                    resultActividad = new T_GENM_INSPECCION_LN().prd_create_orden_inspeccion(oActividad);
                    if (Convert.ToBoolean(resultActividad["flag"]))
                    {
                        oInspeccion.FEC_REG = Variables.FechaHoy;
                        oInspeccion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oInspeccion.FLG_ESTADO = true;
                        string id_actividad = resultActividad["Out_Id_Actividad"].ToString();
                        string XGIRO = oInspeccion.XGIRO;

                        oActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_detalle_actividas_ds(id_actividad);
                        oInspeccion.XACTIVIDAD_DS = oActividad.XID_ACTIVIDAD_DS;
                        string N1 = CShrapEncryption.DecryptString(oActividad.XID_ACTIVIDAD_DS, VariablesWeb.AuthKey);
                        oInspeccion.XTIPO_ACTIVIDAD_DS = oActividad.XID_TIPO_ACTIVIDAD_DS;
                        string N2 = CShrapEncryption.DecryptString(oActividad.XID_TIPO_ACTIVIDAD_DS, VariablesWeb.AuthKey);
                        oInspeccion.XPERSONA_JURIDICA = oActividad.XID_PERSONA_JURIDICA;
                        oInspeccion.XTIPO_INSPECCION = oActividad.XID_TIPO_INSPECCION;
                        oInspeccion.XGIRO = XGIRO.Split('^')[1];
                        oInspeccion.XHABILITACION = XGIRO.Split('^')[2];
                        oInspeccion.ID_AERODROMO = oActividad.ID_AERODROMO;

                        result = new T_GENM_INSPECCION_LN().prd_inserta_Inspeccion(oInspeccion);
                        id_inspeccion = Convert.ToString(result["Id_Inspeccion"]);
                    }
                }
                else
                {
                    oActividad.ID_INSPECTOR_OPS = 0;
                    oActividad.ID_INSPECTOR_AIR = 0;
                    oActividad.FEC_REG = Variables.FechaHoy;
                    oActividad.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oActividad.ID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
                    oActividad.ID_TIPO_ACTIVIDAD_DS = (int)UtilFactoria.EnumTipoActividad.Id_Complementaria;
                    oActividad.ID_GIRO = Convert.ToInt32(CShrapEncryption.DecryptString(oInspeccion.XGIRO.Split('^')[1], VariablesWeb.AuthKey));
                    oActividad.ID_HABILITACION = Convert.ToInt32(CShrapEncryption.DecryptString(oInspeccion.XGIRO.Split('^')[2], VariablesWeb.AuthKey));
                    oActividad.XID_ACTIVIDAD_DS = oInspeccion.XACTIVIDAD_DS;
                    oActividad.XID_PERSONA_JURIDICA = CShrapEncryption.DecryptString(oActividad.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    

                    if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Operaciones)
                    {
                        oActividad.ID_AERODROMO = Convert.ToInt32(oActividad.ID_AERODROMO);
                    }
                    else
                    {
                        oActividad.ID_AERODROMO = Convert.ToInt32(CShrapEncryption.DecryptString(oActividad.XID_AERODROMO, VariablesWeb.AuthKey));
                    }

                    result = new T_GEND_ACTIVIDAD_DS_LN().prd_actualiza_orden_inspeccion(oActividad);

                    oActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_detalle_actividas_ds(oInspeccion.XACTIVIDAD_DS);
                    string activ = CShrapEncryption.DecryptString(oInspeccion.XACTIVIDAD_DS, VariablesWeb.AuthKey);
                    string XGIRO = oInspeccion.XGIRO;

                    oInspeccion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oInspeccion.FEC_ACT = Variables.FechaHoy;
                    oInspeccion.FLG_ESTADO = true;
                    oInspeccion.XPERSONA_JURIDICA = oInspeccion.XPERSONA_JURIDICA;
                    oInspeccion.ID_AERODROMO = oActividad.ID_AERODROMO;
                    oInspeccion.XTIPO_INSPECCION = CShrapEncryption.EncryptString(oInspeccion.XTIPO_INSPECCION, VariablesWeb.AuthKey);
                    oInspeccion.XGIRO = XGIRO.Split('^')[1];
                    oInspeccion.XHABILITACION = XGIRO.Split('^')[2];
                    result = new T_GENM_INSPECCION_LN().prd_actualiza_inspeccion(oInspeccion);
                    id_inspeccion = oInspeccion.XINSPECCION;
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

            return Json(new
            {
                rpta = true,
                inspeccion = id_inspeccion,
                actividad = oActividad.XID_ACTIVIDAD_DS,
                persona_juridica = oActividad.XID_PERSONA_JURIDICA,
                tipo_inspeccion = oActividad.XID_TIPO_ACTIVIDAD_DS,
                errores = Utiles.GetErrorsFromModelState(ModelState)
            }, JsonRequestBehavior.AllowGet);

        }


        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarDiscrepancias(string inspeccion)
        {
            List<T_GENM_DISCREPANCIA> l_Discrepancias = new T_GENM_INSPECCION_LN().prd_detalle_Discrepancias(inspeccion);
            return Json(new { l_Discrepancias = l_Discrepancias }, JsonRequestBehavior.AllowGet);
        }
        /**/
        [UserSystem]
        [AjaxOnly]
        public ActionResult GetActividadesInspAerodromo(string XID_PLAN_VIGILANCIA_DS = "", string XID_DIRECCION_COORDINACION = "", string XID_GIRO = "", string XID_PERSONA_JURIDICA = "", string XID_ANO = "", int ID_MES = 0, string XID_AERODROMO = "", string XID_HELIPUERTO = "")
        {
            List<int> Id_Giros = new List<int>();
            List<int> Id_Habilitacion = new List<int>();
            List<int> Id_Tipo_Inspeccion_Base = new List<int>();
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionBase);
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionCiac);

            List<T_GEND_ACTIVIDAD_DS> Actividades = new List<T_GEND_ACTIVIDAD_DS>();

            foreach (var item in XID_GIRO.Split(','))
            {
                var itemValue = CShrapEncryption.DecryptString(item.Split('^')[1], VariablesWeb.AuthKey);
                var itemValue2 = CShrapEncryption.DecryptString(item.Split('^')[2], VariablesWeb.AuthKey);

                Id_Giros.Add(Convert.ToInt32(itemValue));
                Id_Habilitacion.Add(Convert.ToInt32(itemValue2));
            }

            int ID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones)
            {
                Actividades = new T_GENM_INSPECCION_LN().prd_select_act_instor_base_ap(XID_DIRECCION_COORDINACION, ID_MES, XID_ANO, String.Join(",", Id_Giros), XID_PERSONA_JURIDICA, XID_PLAN_VIGILANCIA_DS, ID_INSPECTOR, 0, String.Join(",", Id_Habilitacion), VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, String.Join(",", Id_Tipo_Inspeccion_Base));
                Actividades = Actividades.Where(p => p.FLG_REPROGRAMADO != 1).ToList();
            }
            else
            {
                Actividades = new T_GENM_INSPECCION_LN().prd_select_actividad_ins_ap_ae(XID_DIRECCION_COORDINACION, ID_MES, XID_ANO, String.Join(",", Id_Giros), XID_PERSONA_JURIDICA, XID_PLAN_VIGILANCIA_DS, ID_INSPECTOR, 0, String.Join(",", Id_Habilitacion), XID_AERODROMO, XID_HELIPUERTO);
            }

            List<T_GEND_ACTIVIDAD_DS> Actividades_l = new List<T_GEND_ACTIVIDAD_DS>();

            foreach (T_GEND_ACTIVIDAD_DS o_T_Gend_Actividad_DS in Actividades)
            {
                o_T_Gend_Actividad_DS.color = fn_ColorActividad(o_T_Gend_Actividad_DS.FLG_CUMPLIDO, o_T_Gend_Actividad_DS.ID_TIPO_ACTIVIDAD_DS, (DateTime)o_T_Gend_Actividad_DS.FECHA_FIN, o_T_Gend_Actividad_DS.XID_ACTIVIDAD_DS);
                Actividades_l.Add(o_T_Gend_Actividad_DS);
            }

            return Json(Actividades_l, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult GetActividadesInspAvsec(string XID_PLAN_VIGILANCIA_DS = "", string XID_DIRECCION_COORDINACION = "", string XID_GIRO = "", string XID_PERSONA_JURIDICA = "", string XID_ANO = "", int ID_MES = 0, string XID_HABILITACION = "", string XCIUDAD = "")
        {

            int ID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
            List<T_GEND_ACTIVIDAD_DS> Actividades = new List<T_GEND_ACTIVIDAD_DS>();

            Actividades = new T_GENM_INSPECCION_LN().prd_select_activi_insp_avse_ds(XID_DIRECCION_COORDINACION, ID_MES, XID_ANO, XID_GIRO, XID_PERSONA_JURIDICA, XID_PLAN_VIGILANCIA_DS, ID_INSPECTOR, XID_HABILITACION, XCIUDAD);

            List<T_GEND_ACTIVIDAD_DS> Actividades_l = new List<T_GEND_ACTIVIDAD_DS>();

            foreach (T_GEND_ACTIVIDAD_DS o_T_Gend_Actividad_DS in Actividades)
            {
                o_T_Gend_Actividad_DS.color = fn_ColorActividad(o_T_Gend_Actividad_DS.FLG_CUMPLIDO, o_T_Gend_Actividad_DS.ID_TIPO_ACTIVIDAD_DS, (DateTime)o_T_Gend_Actividad_DS.FECHA_FIN, o_T_Gend_Actividad_DS.XID_ACTIVIDAD_DS);
                Actividades_l.Add(o_T_Gend_Actividad_DS);
            }

            return Json(Actividades_l, JsonRequestBehavior.AllowGet);
        }
        /**/
        [UserSystem]
        [AjaxOnly]
        public ActionResult GetActividadesInsp(string XID_PLAN_VIGILANCIA_DS = "", string XID_DIRECCION_COORDINACION = "", string XID_GIRO = "", string XID_PERSONA_JURIDICA = "", string XID_ANO = "", int ID_MES = 0, string XID_AERODROMO = "", string XID_HELIPUERTO = "")
        {
            List<int> Id_Giros = new List<int>();
            List<int> Id_Habilitacion = new List<int>();

            /*List<int> Id_Tipo_Inspeccion_Base = new List<int>();
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionBase);
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionCiac);
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionOMA);
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionOMAE);
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionCITM);
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionCiac1);
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionCiac2);*/

            string valorTipoInspeccion = string.Join(", ", Enum.GetValues(typeof(EnumTipoInspeccion))
                                                    .Cast<EnumTipoInspeccion>()
                                                    .Select(v => ((int)v).ToString()));

            List<T_GEND_ACTIVIDAD_DS> Actividades = new List<T_GEND_ACTIVIDAD_DS>();

            foreach (var item in XID_GIRO.Split(','))
            {
                var itemValue = CShrapEncryption.DecryptString(item.Split('^')[1], VariablesWeb.AuthKey);
                var itemValue2 = CShrapEncryption.DecryptString(item.Split('^')[2], VariablesWeb.AuthKey);

                Id_Giros.Add(Convert.ToInt32(itemValue));
                Id_Habilitacion.Add(Convert.ToInt32(itemValue2));
            }

            int ID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones)
            {
                Actividades = new T_GENM_INSPECCION_LN().prd_select_act_instor_base_ap(XID_DIRECCION_COORDINACION, ID_MES, XID_ANO, String.Join(",", Id_Giros), XID_PERSONA_JURIDICA, XID_PLAN_VIGILANCIA_DS, ID_INSPECTOR, 0, String.Join(",", Id_Habilitacion), VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, valorTipoInspeccion);
                Actividades = Actividades.Where(p => p.FLG_REPROGRAMADO != 1).ToList();
            }
            else
            {
                Actividades = new T_GENM_INSPECCION_LN().prd_select_actividad_ds_aprob(XID_DIRECCION_COORDINACION, ID_MES, XID_ANO, String.Join(",", Id_Giros), XID_PERSONA_JURIDICA, XID_PLAN_VIGILANCIA_DS, ID_INSPECTOR, 0, String.Join(",", Id_Habilitacion), XID_AERODROMO, XID_HELIPUERTO);
            }

            List<T_GEND_ACTIVIDAD_DS> Actividades_l = new List<T_GEND_ACTIVIDAD_DS>();

            foreach (T_GEND_ACTIVIDAD_DS o_T_Gend_Actividad_DS in Actividades)
            {
                o_T_Gend_Actividad_DS.color = fn_ColorActividad(o_T_Gend_Actividad_DS.FLG_CUMPLIDO, o_T_Gend_Actividad_DS.ID_TIPO_ACTIVIDAD_DS, (DateTime)o_T_Gend_Actividad_DS.FECHA_FIN, o_T_Gend_Actividad_DS.XID_ACTIVIDAD_DS);
                Actividades_l.Add(o_T_Gend_Actividad_DS);
            }

            return Json(Actividades_l, JsonRequestBehavior.AllowGet);
        }

        private string fn_ColorActividad(bool FLG_CUMPLIDO, int ID_TIPO_ACTIVIDAD_DS, DateTime FECHA_FIN, string XID_ACTIVIDAD_DS)
        {
            bool levantamiento = new T_GENM_INSPECCION_LN().prd_get_inspeccion_levantada(XID_ACTIVIDAD_DS);

            string color;
            if (ID_TIPO_ACTIVIDAD_DS == (int)EnumTipoActividad.Id_Programada || ID_TIPO_ACTIVIDAD_DS == (int)EnumTipoActividad.Id_NoProgramada)
            {
                if (FLG_CUMPLIDO)
                {
                    if (levantamiento)
                    {
                        color = "#42855A";
                    }
                    else
                    {
                        color = "#FE9A2E";
                    }
                }
                else
                {
                    if (FECHA_FIN >= DateTime.Now)
                    {
                        color = "#DFE76F";
                    }
                    else
                    {
                        color = "#F83F51";
                    }
                }
            }
            else if (ID_TIPO_ACTIVIDAD_DS == (int)EnumTipoActividad.Id_Complementaria)
            {
                color = "#B0C4DE";
            }
            else
            {
                color = "#777";
            }

            return color;
        }
        [UserSystem]
        [AjaxOnly]
        public ActionResult ComboPersonaJuridica(string XGIRO = "")
        {
            var ID_GIRO = (String.IsNullOrEmpty(XGIRO) ? 0 : Convert.ToInt32(XGIRO));

            List<T_GENM_PERSONA_JURIDICA> PersonaJuridica = new T_GENM_GIRO_LN().prd_sel_per_cer_giro(ID_GIRO);

            return Json(new { T_GENM_PERSONA_JURIDICA = PersonaJuridica }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ActualizarFlgValidar(string Inspeccion = "", string Inspeccion_Avsec = "")
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                bool flag = false;
                int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                List<int> l_Id_Inspeccion = new List<int>();

                if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.AVSEC)
                {
                    string Id_Inspeccion = CShrapEncryption.DecryptString(Inspeccion, VariablesWeb.AuthKey);

                    if (Inspeccion_Avsec.Equals(string.Empty))
                    {
                        flag = true;
                        l_Id_Inspeccion.Add(DataUtil.ObjectToIntTryParse(Id_Inspeccion));
                    }
                    else
                    {
                        flag = false;
                        foreach (string objg in Inspeccion_Avsec.Split(','))
                        {
                            l_Id_Inspeccion.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objg, VariablesWeb.AuthKey)));
                        
                        }
                    }

                    
                    
                    T_GENM_INSPECCION oInspeccion = new T_GENM_INSPECCION();
                    oInspeccion.XID_INSP_AVSEC = String.Join(",", l_Id_Inspeccion.ToArray());
                    oInspeccion.FLG_VALIDAR = true;

                    if (flag)
                    {
                        result = new T_GENM_INSPECCION_LN().prd_update_flg_valid_avs(oInspeccion);
                    }
                    else
                    {
                        result = new T_GENM_INSPECCION_LN().prd_actualiza_flg_valid_avs(oInspeccion);
                    }
                    
                }
                else
                {
                    T_GENM_INSPECCION oInspeccion = new T_GENM_INSPECCION();
                    oInspeccion.XINSPECCION = Inspeccion;
                    oInspeccion.FLG_VALIDAR = true;
                    result = new T_GENM_INSPECCION_LN().prd_actualiza_flg_validar(oInspeccion);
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

            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState)
            }, JsonRequestBehavior.AllowGet);

        }


        [UserSystem]
        public ActionResult InspeccionBase(string IDINSPECCION = "", string ID_ACTIVIDAD = "", string ID_INSPECCION_BASE = "", bool FLG_OFICIO = false)
        {
            ViewBag.flgRegistroOficio = FLG_OFICIO;
            string cordina_tec = new T_GENM_OFICIO_INSPECCION_LN().prd_dato_Id_cordinacion_tec(IDINSPECCION);//Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            int dato_cordinacion_tecnica = Int32.Parse(CShrapEncryption.DecryptString(cordina_tec, VariablesWeb.AuthKey));
            int id_cordinacion_tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            ViewData["XCOORDINACION_TECNICA"] = id_cordinacion_tecnica;


            ViewData["XINSPECCION_BASE"] = ID_INSPECCION_BASE;

            T_GENM_INSPECCION o_GENM_INSPECCION = null;

            IDINSPECCION = new T_GENM_INSPECCION_LN().prd_dato_Id_Inspeccion(ID_ACTIVIDAD);
            T_GEND_ACTIVIDAD_DS Actividad = new T_GEND_ACTIVIDAD_DS_LN().prd_get_actividad_ds(ID_ACTIVIDAD);

            //ViewData["XPAIS_"] = CShrapEncryption.EncryptString(Id_Pais.ToString(), VariablesWeb.AuthKey).ToString();

            /* levantamiento y extension*/
            int Valida_Discrepancia = new T_GENM_DOCUMENTO_DISCREPANCIA_LN().prd_select_valida_discrepancia(IDINSPECCION);
            ViewData["XVALID_DISCREP"] = Valida_Discrepancia;

            int Valida_Doc_Discrepancia = new T_GENM_DOCUMENTO_DISCREPANCIA_LN().prd_select_valida_doc_discrep(IDINSPECCION);
            ViewData["XVALID_DOC_DISCREP"] = Valida_Doc_Discrepancia;

            string Id_Lenvantamiento = Convert.ToString((int)UtilFactoria.EnumTipDocDiscrepancia.Levantamiento);
            string Id_Extension = Convert.ToString((int)UtilFactoria.EnumTipDocDiscrepancia.Extension);

            ViewData["XLEVATAMIENTO"] = CShrapEncryption.EncryptString(Id_Lenvantamiento.Trim(), VariablesWeb.AuthKey).ToString();
            ViewData["XEXTENSION"] = CShrapEncryption.EncryptString(Id_Extension.Trim(), VariablesWeb.AuthKey).ToString();
            /*Fin levantamiento y extension*/

            string id_aerodromo = Convert.ToString((int)UtilFactoria.EnumInspeccionTipoLugar.Id_Aerodromo);
            string id_helipuerto = Convert.ToString((int)UtilFactoria.EnumInspeccionTipoLugar.Id_Helipuerto);
            string id_ubigeo = Convert.ToString((int)UtilFactoria.EnumInspeccionTipoLugar.Id_Ubigeo);

            ViewData["XCB_ID_AERODROMO"] = CShrapEncryption.EncryptString(id_aerodromo.Trim(), VariablesWeb.AuthKey).ToString();
            ViewData["XCB_ID_HELIPUERTO"] = CShrapEncryption.EncryptString(id_helipuerto.Trim(), VariablesWeb.AuthKey).ToString();
            ViewData["XCB_ID_UBIGEO"] = CShrapEncryption.EncryptString(id_ubigeo.Trim(), VariablesWeb.AuthKey).ToString();

            /*Sin Empresa*/
            string Id_SinEmpresa = Convert.ToString((int)UtilFactoria.EnumSinEmpresa.IdSinEmpresa);
            ViewData["XSINEMPRESA"] = CShrapEncryption.EncryptString(Id_SinEmpresa.Trim(), VariablesWeb.AuthKey).ToString();
            /**/
            if (Actividad.ID_TIPO_ACTIVIDAD_DS == (int)EnumTipoActividad.Id_Programada ||
                Actividad.ID_TIPO_ACTIVIDAD_DS == (int)EnumTipoActividad.Id_NoProgramada ||
                Actividad.ID_TIPO_ACTIVIDAD_DS == (int)EnumTipoActividad.Id_Complementaria)
            {

                if (IDINSPECCION.Trim().Equals(string.Empty))
                {
                    o_GENM_INSPECCION = new T_GENM_INSPECCION();
                    o_GENM_INSPECCION.XINSPECCION = IDINSPECCION;
                    o_GENM_INSPECCION.XFLG_VALIDAR = "0";
                    o_GENM_INSPECCION.FLG_SATISFACTORIA = true;
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS = new T_GEND_ACTIVIDAD_DS_LN().prd_detalle_actividas_ds(ID_ACTIVIDAD);
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.DESC_ANO = Actividad.DESC_ANO;
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.ID_MES = Actividad.ID_MES;

                    o_GENM_INSPECCION.T_GENM_INSPECTORES = new T_GENM_INSPECTOR_LN().prd_sel_inspector_cordtec_ds(dato_cordinacion_tecnica);
                    o_GENM_INSPECCION.XID_INSPECTOR_OTRO = new T_GEND_ACTIVIDAD_DS_LN().prd_inspectores_x_base(dato_cordinacion_tecnica, o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_TIPO_ACTIVIDAD_DS, o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_ACTIVIDAD_DS);
                    ViewBag.ListaInspector = new T_GEND_ACTIVIDAD_DS_LN().prd_inspector_x_base(dato_cordinacion_tecnica, o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_TIPO_ACTIVIDAD_DS, o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_ACTIVIDAD_DS);

                    if (id_cordinacion_tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || id_cordinacion_tecnica == (int)EnumCoordinacionTecnica.Operaciones)
                    {
                        ViewBag.ListaInspectorRegistra = o_GENM_INSPECCION.T_GENM_INSPECTORES;
                        o_GENM_INSPECCION.XINSPECTOR_REGISTRA = CShrapEncryption.EncryptString(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR.Trim(), VariablesWeb.AuthKey);
                    }

                }
                else
                {
                    o_GENM_INSPECCION = new T_GENM_INSPECCION();
                    o_GENM_INSPECCION.XINSPECCION = IDINSPECCION;
                    o_GENM_INSPECCION = new T_GENM_INSPECCION_LN().prd_detalle_Inspeccion(o_GENM_INSPECCION);
                    o_GENM_INSPECCION.XID_OFICIO_INSP = new T_GENM_OFICIO_INSPECCION_LN().prd_dato_Id_Oficio(o_GENM_INSPECCION.XINSPECCION);
                    o_GENM_INSPECCION.NUM_OFI_PV = new T_GENM_OFICIO_INSPECCION_LN().prd_get_Numero_Oficio_PV(o_GENM_INSPECCION.XINSPECCION);
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.DESC_ANO = Actividad.DESC_ANO;
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.ID_MES = Actividad.ID_MES;

                    o_GENM_INSPECCION.T_GENM_INSPECTORES = new T_GENM_INSPECTOR_LN().prd_sel_inspector_cordtec_ds(dato_cordinacion_tecnica);
                    o_GENM_INSPECCION.XID_INSPECTOR_OTRO = new T_GEND_ACTIVIDAD_DS_LN().prd_inspectores_x_base(dato_cordinacion_tecnica, o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_TIPO_ACTIVIDAD_DS, o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_ACTIVIDAD_DS);
                    ViewBag.ListaInspector = new T_GEND_ACTIVIDAD_DS_LN().prd_inspector_x_base(dato_cordinacion_tecnica, o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_TIPO_ACTIVIDAD_DS, o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_ACTIVIDAD_DS);

                    if (id_cordinacion_tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || id_cordinacion_tecnica == (int)EnumCoordinacionTecnica.Operaciones)
                    {
                        ViewBag.ListaInspectorRegistra = o_GENM_INSPECCION.T_GENM_INSPECTORES;
                    }

                }

                LlenarCombosInspeccionBase(o_GENM_INSPECCION);
                ViewBag.ListaMatricula = new T_GENM_BANDEJA_LN().prd_sel_per_juri_razon_social(o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_PERSONA_JURIDICA);
                switch (dato_cordinacion_tecnica)
                {
                    case ((int)EnumCoordinacionTecnica.Aeronavegavilidad): return PartialView("_AeroNavegavilidad", o_GENM_INSPECCION);
                    case ((int)EnumCoordinacionTecnica.AVSEC): return PartialView("_Avsec", o_GENM_INSPECCION);
                    case ((int)EnumCoordinacionTecnica.NavegacionAerea): return PartialView("_NavegacionAerea", o_GENM_INSPECCION);
                    case ((int)EnumCoordinacionTecnica.Aerodromos): return PartialView("_Aerodromos", o_GENM_INSPECCION);
                    case ((int)EnumCoordinacionTecnica.Operaciones): return PartialView("_Operaciones", o_GENM_INSPECCION);
                    default: return PartialView("_AeroNavegavilidad", o_GENM_INSPECCION);

                }
            }
            else
            {
                return PartialView("CalendarActividadInstor", Actividad);
            }
        }


        [UserSystemAttribute]
        public ActionResult ReasignacionInspector(string Index = "")
        {
            T_GENM_INSPECCION o_GENM_INSPECCION = new T_GENM_INSPECCION();

            int anio = Variables.FechaHoy.Year;
                        
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            List<T_MAE_TIPO_INSPECTOR_DS> l_MAE_TIPO_INSPECTOR_DS = new T_MAE_TIPO_INSPECTOR_DS_LN().prd_sel_tip_inspec_cordtec_ds(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)));
            List<T_GENM_INSPECTOR> l_GENM_INSPECTOR = new T_GENM_INSPECTOR_LN().prd_sel_det_inspectores(Index);

            ViewData["XTIPO_INSPECTOR_DS_"] = l_MAE_TIPO_INSPECTOR_DS[0].XTIPO_INSPECTOR_DS;
            ViewData["XDESCRIPCION_"] = l_MAE_TIPO_INSPECTOR_DS[0].DESCRIPCION;
            ViewData["XINSPECTOR_"] = Index;

            ViewData["XNOMBREINSPECTOR_"] = l_GENM_INSPECTOR[0].XNOMBRECOMPLETO;

            ViewData["ANIO"] = anio;

            ViewBag.ListaPersonaJuridica = new T_GEND_ACTIVIDAD_DS_LN().prd_select_emp_x_baja(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, Index);           
            ViewBag.ListGiro = new List<T_GENM_GIRO>();
            List<T_GENM_INSPECTOR> l_T_GENM_INSPECTOR = new T_GENM_INSPECTOR_LN().prd_sel_inspector_cordtec_ds(Id_Coordinacion_Tecnica);
            l_T_GENM_INSPECTOR = l_T_GENM_INSPECTOR.Where(p => p.XIDINSPECTOR != Index).ToList();
            ViewBag.ListaInspector = l_T_GENM_INSPECTOR;

            return PartialView("ReasignacionInspector", o_GENM_INSPECCION);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult ComboPersonaJuridicaGiroHab(string XID_PERSONA_JURIDICA = "", string XID_INSPECTOR = "")
        {
            List<T_GENM_GIRO> Giros = new List<T_GENM_GIRO>();
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            
            if (XID_PERSONA_JURIDICA != "")
            {
                List<int> Id_Persona_Juridica = new List<int>();

                foreach (var item in XID_PERSONA_JURIDICA.Split(','))
                {
                    var itemValue = CShrapEncryption.DecryptString(item.Split('^')[0], VariablesWeb.AuthKey);

                    Id_Persona_Juridica.Add(Convert.ToInt32(itemValue));
                }

                if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                {
                    Giros = new T_GEND_ACTIVIDAD_DS_LN().prd_select_gir_hab_x_baja(Id_Coordinacion_Tecnica, XID_INSPECTOR, Id_Persona_Juridica);
                }
            }

            return Json(new { T_GENM_GIRO = Giros }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ConsultaInspecciones(List<string> objPersonaJuridica, List<string> objGiro, string objInspector)
        {
            List<T_GEND_ACTIVIDAD_DS> l_T_Gend_Actividad_DS = new List<T_GEND_ACTIVIDAD_DS>();


            if (objPersonaJuridica != null && objGiro != null)
            {
                List<int> Id_Persona_Juridica = new List<int>();
                List<int> Id_Giros = new List<int>();
                List<int> Id_Habilitacion = new List<int>();

                foreach (var item in objGiro)
                {
                    var itemValue = CShrapEncryption.DecryptString(item.Split('^')[0], VariablesWeb.AuthKey);
                    var itemValue2 = CShrapEncryption.DecryptString(item.Split('^')[1], VariablesWeb.AuthKey);

                    Id_Giros.Add(Convert.ToInt32(itemValue));
                    Id_Habilitacion.Add(Convert.ToInt32(itemValue2));
                }

                foreach (var itempj in objPersonaJuridica)
                {
                    var itemValue3 = CShrapEncryption.DecryptString(itempj, VariablesWeb.AuthKey);

                    Id_Persona_Juridica.Add(Convert.ToInt32(itemValue3));
                }

                l_T_Gend_Actividad_DS = new T_GEND_ACTIVIDAD_DS_LN().prd_select_bandeja_insp_baja(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, objInspector, String.Join(",", Id_Giros.ToArray()), String.Join(",", Id_Habilitacion.ToArray()), String.Join(",", Id_Persona_Juridica.ToArray()));                
            }
            
            return Json(new { l_T_Gend_Actividad_DS = l_T_Gend_Actividad_DS.OrderBy(p => p.RAZON_SOCIAL) });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveReasignacionInspector(List<T_GENM_INSPECCION> objInspecciones)
        {

            Dictionary<string, object> listaError = new Dictionary<string, object>();
            Dictionary<string, object> result = new Dictionary<string, object>();

            try
            {
                if (objInspecciones != null)
                {
                    foreach (var obj in objInspecciones)
                    {
                        
                        obj.FEC_REG = Variables.FechaHoy;
                        obj.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        obj.FLG_ESTADO = true;

                        if (obj.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionBase || obj.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionCiac || obj.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionOMA || obj.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionOMAE || obj.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionCITM || obj.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionCiac1 || obj.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionCiac2)
                        {
                            if (obj.ID_TIPO_ACTIVIDAD_DS == (int)EnumTipoActividad.Id_Programada)
                            {
                                result = new T_GENM_INSPECCION_LN().prd_inserta_hist_pvigi_base_DS(obj);
                            }
                            else
                            {
                                result = new T_GENM_INSPECCION_LN().prd_inserta_hist_pvi_bas_comp(obj);
                            }
                        }
                        else
                        {
                            result = new T_GENM_INSPECCION_LN().prd_inserta_hist_plan_vigi_DS(obj);
                        }

                        

                        if (!Convert.ToBoolean(result["flag"]))
                        {
                            listaError.Add("*", result["message"].ToString());
                            return Json(new
                            {
                                rpta = false,
                                errores = listaError
                            }, JsonRequestBehavior.AllowGet);
                            break;
                        }

                    }
                    return Json(new
                    {
                        rpta = true
                    }, JsonRequestBehavior.AllowGet);
                }
                return Json(new
                {
                    rpta = true
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveBajaInspector(T_GENM_INSPECCION objInspecciones)
        {

            Dictionary<string, object> listaError = new Dictionary<string, object>();
            Dictionary<string, object> result = new Dictionary<string, object>();

            try
            {
               if (objInspecciones != null)
               {
                   objInspecciones.FEC_ACT = Variables.FechaHoy;
                   objInspecciones.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                   objInspecciones.FLG_ESTADO = true;

                   result = new T_GENM_INSPECCION_LN().prd_update_baja_inspector(objInspecciones);

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        listaError.Add("*", result["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = listaError
                        }, JsonRequestBehavior.AllowGet);
                    }                    
                }
                return Json(new
                {
                    rpta = true
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult EliminarInspeccion(string INSPECCION)
        {

            Dictionary<string, object> listaError = new Dictionary<string, object>();
            Dictionary<string, object> result = new Dictionary<string, object>();

            try
            {
                if (INSPECCION != null)
                {
                    T_GENM_INSPECCION o_Genm_Inspeccion = new T_GENM_INSPECCION();

                    o_Genm_Inspeccion.XINSPECCION = INSPECCION;
                    o_Genm_Inspeccion.FEC_ACT = Variables.FechaHoy;
                    o_Genm_Inspeccion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;


                    result = new T_GENM_INSPECCION_LN().prd_eliminar_inspeccion(o_Genm_Inspeccion);

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        listaError.Add("*", result["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = listaError
                        }, JsonRequestBehavior.AllowGet);
                    }
                }
                return Json(new
                {
                    rpta = true
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

        }

        [UserSystemAttribute]
        public ActionResult VerInspeccion()
        {
            int id_cordinacion_tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            ViewData["XCOORDINACION_TECNICA"] = id_cordinacion_tecnica;

            List<T_MAE_MES> Meses = new T_MAE_MES_LN().prd_select_mes();
            List<T_MAE_ANO> Ano = new T_MAE_ANO_LN().prd_cb_Ano();
            ViewBag.ListAno = Ano;
            ViewBag.ListMes = Meses;
            ViewBag.ListaPersonaJuridica = new T_GENM_PERSONA_JURIDICA_LN().prd_select_razon_social();


            return View();
        }

        [UserSystemAttribute]
        public JsonResult ListarInspecciones(string objPersonaJuridica, string objMes, string objAno, int page = 0, int pageSize = 10)
        {

            int id_cordinacion_tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            List<T_GENM_INSPECCION> l_GENM_INSPECCIONES = new T_GENM_INSPECCION_LN().prd_select_lista_inspeccion(objPersonaJuridica, objMes, objAno, id_cordinacion_tecnica, page, pageSize);
            pageSize = l_GENM_INSPECCIONES.Count == 0 ? 0 : l_GENM_INSPECCIONES[0].TotalVirtual;
            return Json(new { l_GENM_INSPECCIONES = l_GENM_INSPECCIONES, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public JsonResult ListarInspeccionesDetalle(string objPersonaJuridica, string objMes, string objAno, string objTipoInspeccion, string objDireccionCoordinacion, int page = 0, int pageSize = 10)
        {
            List<T_GENM_INSPECCION> l_GEND_INSPECCION = new T_GENM_INSPECCION_LN().prd_sel_lista_det_inspeccion(objPersonaJuridica, objMes, objAno, objTipoInspeccion, objDireccionCoordinacion, page, pageSize);
            pageSize = l_GEND_INSPECCION.Count == 0 ? 0 : l_GEND_INSPECCION[0].TotalVirtual;
            return Json(new { l_GEND_INSPECCION = l_GEND_INSPECCION, pageSize = pageSize });
        }

        [UserSystem]        
        public ActionResult InspeccionValidarOficio(string IDINSPECCION = "", string ID_ACTIVIDAD = "")
        {
            int ID_CARGO = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCARGO, VariablesWeb.AuthKey));
            ViewData["XCARGO"] = ID_CARGO;
            int id_cordinacion_tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            ViewData["XCOORDINACION_TECNICA"] = id_cordinacion_tecnica;
            T_GENM_INSPECCION o_GENM_INSPECCION = null;

            IDINSPECCION = new T_GENM_INSPECCION_LN().prd_dato_Id_Inspeccion(ID_ACTIVIDAD);
            T_GEND_ACTIVIDAD_DS Actividad = new T_GEND_ACTIVIDAD_DS_LN().prd_get_actividad_ds(ID_ACTIVIDAD);

            //ViewData["XPAIS_"] = CShrapEncryption.EncryptString(Id_Pais.ToString(), VariablesWeb.AuthKey).ToString();


            /* Inspeccion Base*/
            if (!IDINSPECCION.Trim().Equals(string.Empty))
            {
                string ID_INSPECCION_BASE = new T_GENM_INSPECCION_LN().prd_get_inspeccion_base(IDINSPECCION);
                ViewData["XINSPECCION_BASE"] = ID_INSPECCION_BASE;
            }
            /* Inspeccion Base */

            /* levantamiento y extension*/
            int Valida_Discrepancia = new T_GENM_DOCUMENTO_DISCREPANCIA_LN().prd_select_valida_discrepancia(IDINSPECCION);
            ViewData["XVALID_DISCREP"] = Valida_Discrepancia;

            int Valida_Doc_Discrepancia = new T_GENM_DOCUMENTO_DISCREPANCIA_LN().prd_select_valida_doc_discrep(IDINSPECCION);
            ViewData["XVALID_DOC_DISCREP"] = Valida_Doc_Discrepancia;

            string Id_Lenvantamiento = Convert.ToString((int)UtilFactoria.EnumTipDocDiscrepancia.Levantamiento);
            string Id_Extension = Convert.ToString((int)UtilFactoria.EnumTipDocDiscrepancia.Extension);

            ViewData["XLEVATAMIENTO"] = CShrapEncryption.EncryptString(Id_Lenvantamiento.Trim(), VariablesWeb.AuthKey).ToString();
            ViewData["XEXTENSION"] = CShrapEncryption.EncryptString(Id_Extension.Trim(), VariablesWeb.AuthKey).ToString();
            /*Fin levantamiento y extension*/

            string id_aerodromo = Convert.ToString((int)UtilFactoria.EnumInspeccionTipoLugar.Id_Aerodromo);
            string id_helipuerto = Convert.ToString((int)UtilFactoria.EnumInspeccionTipoLugar.Id_Helipuerto);
            string id_ubigeo = Convert.ToString((int)UtilFactoria.EnumInspeccionTipoLugar.Id_Ubigeo);
            string id_ciudad = Convert.ToString((int)UtilFactoria.EnumInspeccionTipoLugar.Id_Ciudad_Actual);

            ViewData["XCB_ID_AERODROMO"] = CShrapEncryption.EncryptString(id_aerodromo.Trim(), VariablesWeb.AuthKey).ToString();
            ViewData["XCB_ID_HELIPUERTO"] = CShrapEncryption.EncryptString(id_helipuerto.Trim(), VariablesWeb.AuthKey).ToString();
            ViewData["XCB_ID_UBIGEO"] = CShrapEncryption.EncryptString(id_ubigeo.Trim(), VariablesWeb.AuthKey).ToString();
            ViewData["XCB_ID_CIUDAD_ACTUAL"] = CShrapEncryption.EncryptString(id_ciudad.Trim(), VariablesWeb.AuthKey).ToString();

            /*Sin Empresa*/
            string Id_SinEmpresa = Convert.ToString((int)UtilFactoria.EnumSinEmpresa.IdSinEmpresa);
            ViewData["XSINEMPRESA"] = CShrapEncryption.EncryptString(Id_SinEmpresa.Trim(), VariablesWeb.AuthKey).ToString();
            /**/
            if (Actividad.ID_TIPO_ACTIVIDAD_DS == (int)EnumTipoActividad.Id_Programada ||
                Actividad.ID_TIPO_ACTIVIDAD_DS == (int)EnumTipoActividad.Id_NoProgramada ||
                Actividad.ID_TIPO_ACTIVIDAD_DS == (int)EnumTipoActividad.Id_Complementaria)
            {

                if (IDINSPECCION.Trim().Equals(string.Empty))
                {
                    o_GENM_INSPECCION = new T_GENM_INSPECCION();
                    o_GENM_INSPECCION.XINSPECCION = IDINSPECCION;
                    o_GENM_INSPECCION.XFLG_VALIDAR = "0";
                    o_GENM_INSPECCION.FLG_SATISFACTORIA = true;
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS = new T_GEND_ACTIVIDAD_DS_LN().prd_detalle_actividas_ds(ID_ACTIVIDAD);
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.DESC_ANO = Actividad.DESC_ANO;
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.ID_MES = Actividad.ID_MES;
                    //o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_CIUDAD = CShrapEncryption.DecryptString(Actividad.XID_CIUDAD.Trim(), VariablesWeb.AuthKey);
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_CIUDAD = Actividad.XID_CIUDAD.Trim();
                    o_GENM_INSPECCION.T_GENM_INSPECTORES = new T_GENM_INSPECTOR_LN().prd_sel_inspector_cordtec_ds(id_cordinacion_tecnica);
                    o_GENM_INSPECCION.XID_INSPECTOR_OTRO = new T_GEND_ACTIVIDAD_DS_LN().prd_inspectores_x_base(id_cordinacion_tecnica, o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_TIPO_ACTIVIDAD_DS, o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_ACTIVIDAD_DS);
                    ViewBag.ListaInspector = new T_GEND_ACTIVIDAD_DS_LN().prd_inspector_x_base(id_cordinacion_tecnica, o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_TIPO_ACTIVIDAD_DS, o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_ACTIVIDAD_DS);
                    
                }
                else
                {
                    o_GENM_INSPECCION = new T_GENM_INSPECCION();
                    o_GENM_INSPECCION.XINSPECCION = IDINSPECCION;
                    o_GENM_INSPECCION = new T_GENM_INSPECCION_LN().prd_detalle_Inspeccion(o_GENM_INSPECCION);
                    o_GENM_INSPECCION.XID_OFICIO_INSP = new T_GENM_OFICIO_INSPECCION_LN().prd_dato_Id_Oficio(o_GENM_INSPECCION.XINSPECCION);
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.DESC_ANO = Actividad.DESC_ANO;
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.ID_MES = Actividad.ID_MES;
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.DESC_TIPO_ACTIVIDAD = "Editar Inspección " + o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.DESC_TIPO_ACTIVIDAD;
                    o_GENM_INSPECCION.T_GENM_INSPECTORES = new T_GENM_INSPECTOR_LN().prd_sel_inspector_cordtec_ds(id_cordinacion_tecnica);
                    o_GENM_INSPECCION.XID_INSPECTOR_OTRO = new T_GEND_ACTIVIDAD_DS_LN().prd_inspectores_x_base(id_cordinacion_tecnica, o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_TIPO_ACTIVIDAD_DS, o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_ACTIVIDAD_DS);
                    ViewBag.ListaInspector = new T_GEND_ACTIVIDAD_DS_LN().prd_inspector_x_base(id_cordinacion_tecnica, o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_TIPO_ACTIVIDAD_DS, o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_ACTIVIDAD_DS);
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_CIUDAD = Actividad.XID_CIUDAD.Trim();
                }

                LlenarCombos(o_GENM_INSPECCION);
                ViewBag.ListaMatricula = new T_GENM_BANDEJA_LN().prd_sel_per_juri_razon_social(o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_PERSONA_JURIDICA);
                switch (id_cordinacion_tecnica)
                {
                    case ((int)EnumCoordinacionTecnica.Aeronavegavilidad): return PartialView("_AeroNavegavilidad", o_GENM_INSPECCION);
                    case ((int)EnumCoordinacionTecnica.AVSEC): return PartialView("_Avsec", o_GENM_INSPECCION);
                    case ((int)EnumCoordinacionTecnica.NavegacionAerea): return PartialView("_NavegacionAerea", o_GENM_INSPECCION);
                    case ((int)EnumCoordinacionTecnica.Aerodromos): return PartialView("_Aerodromos", o_GENM_INSPECCION);
                    case ((int)EnumCoordinacionTecnica.Operaciones): return PartialView("_Operaciones", o_GENM_INSPECCION);
                    default: return PartialView("_AeroNavegavilidad", o_GENM_INSPECCION);

                }
            }
            else
            {
                return PartialView("CalendarActividadInstor", Actividad);
            }
        }

        [UserSystem]
        public ActionResult InspeccionesProgramadas(string XID_PERSONA_JURIDICA = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_GIRO = "", string XID_ANO = "", int ID_MES = 0, string XID_DIRECCION_COORDINACION = "", int ID_HABILITACION = 0, string DESC_ANO = "", string XID_AERODROMO = "", string XID_HELIPUERTO = "", string XCIUDAD = "", string XID_HABILITACION = "", string XDES_RAZON_SOCIAL = "", string XID_GIROS = "", string XID_HABILITACIONES = "", bool FLG_OFICIO = false)
        {

            ViewBag.flgRegistroOficio = FLG_OFICIO;

            int id_cordinacion_tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            ViewData["XCOORDINACION_TECNICA"] = id_cordinacion_tecnica;

            if (id_cordinacion_tecnica == (int)UtilFactoria.EnumCoordinacionTecnica.AVSEC)
            {
                int Id_NoProgramada = (int)UtilFactoria.EnumTipoActividad.Id_NoProgramada;
                ViewData["XTIPOACTIVIDAD_"] = Id_NoProgramada;
            }
            else
            {
                ViewData["XTIPOACTIVIDAD_"] = "";
            }
            
            

            int ID_CARGO = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCARGO, VariablesWeb.AuthKey));
            ViewData["XCARGO"] = ID_CARGO;

            
            //string descr_giro = new T_GENM_INSPECCION_LN().prd_dato_desc_Giro(ID_GIRO.ToString());

            T_GENM_INSPECCION o_GENM_INSPECCION = null;

            string IDINSPECCION = " ";

            int idinspector = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
            ViewData["XINSPECTOR"] = idinspector;

            /* Inspeccion Base*/
            if (!IDINSPECCION.Trim().Equals(string.Empty))
            {
                string ID_INSPECCION_BASE = new T_GENM_INSPECCION_LN().prd_get_inspeccion_base(IDINSPECCION);
                ViewData["XINSPECCION_BASE"] = ID_INSPECCION_BASE;
            }
            /* Inspeccion Base */

            /* levantamiento y extension*/
            int Valida_Discrepancia = new T_GENM_DOCUMENTO_DISCREPANCIA_LN().prd_select_valida_discrepancia(IDINSPECCION);
            ViewData["XVALID_DISCREP"] = Valida_Discrepancia;

            int Valida_Doc_Discrepancia = new T_GENM_DOCUMENTO_DISCREPANCIA_LN().prd_select_valida_doc_discrep(IDINSPECCION);
            ViewData["XVALID_DOC_DISCREP"] = Valida_Doc_Discrepancia;

            string Id_Lenvantamiento = Convert.ToString((int)UtilFactoria.EnumTipDocDiscrepancia.Levantamiento);
            string Id_Extension = Convert.ToString((int)UtilFactoria.EnumTipDocDiscrepancia.Extension);

            ViewData["XLEVATAMIENTO"] = CShrapEncryption.EncryptString(Id_Lenvantamiento.Trim(), VariablesWeb.AuthKey).ToString();
            ViewData["XEXTENSION"] = CShrapEncryption.EncryptString(Id_Extension.Trim(), VariablesWeb.AuthKey).ToString();
            /*Fin levantamiento y extension*/

            string id_aerodromo = Convert.ToString((int)UtilFactoria.EnumInspeccionTipoLugar.Id_Aerodromo);
            string id_helipuerto = Convert.ToString((int)UtilFactoria.EnumInspeccionTipoLugar.Id_Helipuerto);
            string id_ubigeo = Convert.ToString((int)UtilFactoria.EnumInspeccionTipoLugar.Id_Ubigeo);
            string id_ciudad = Convert.ToString((int)UtilFactoria.EnumInspeccionTipoLugar.Id_Ciudad_Actual);

            ViewData["XCB_ID_AERODROMO"] = CShrapEncryption.EncryptString(id_aerodromo.Trim(), VariablesWeb.AuthKey).ToString();
            ViewData["XCB_ID_HELIPUERTO"] = CShrapEncryption.EncryptString(id_helipuerto.Trim(), VariablesWeb.AuthKey).ToString();
            ViewData["XCB_ID_UBIGEO"] = CShrapEncryption.EncryptString(id_ubigeo.Trim(), VariablesWeb.AuthKey).ToString();
            ViewData["XCB_ID_CIUDAD_ACTUAL"] = CShrapEncryption.EncryptString(id_ciudad.Trim(), VariablesWeb.AuthKey).ToString();

            ViewBag.ListaMatricula = new List<T_GENM_BANDEJA>();
            //Motivo tipo inspeccion plan de vigilancia "1"
            ViewBag.ListarTipoInspeccion = new List<T_MAE_TIPO_INSPECCION>();


            if (IDINSPECCION.Trim().Equals(string.Empty))
            {
                o_GENM_INSPECCION = new T_GENM_INSPECCION();
                o_GENM_INSPECCION.T_GENM_INSPECTORES = new List<T_GENM_INSPECTOR>();
                o_GENM_INSPECCION.XINSPECCION = IDINSPECCION;
                o_GENM_INSPECCION.FLG_SATISFACTORIA = true;
                
                if (id_cordinacion_tecnica == (int)UtilFactoria.EnumCoordinacionTecnica.AVSEC)
                {
                    o_GENM_INSPECCION.OBSERVACION = "INSPECCIÓN SIN DISCREPANCIAS.";
                    T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_det_activi_avsec_ds();
                    o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
                    o_Actividad.ID_MES = ID_MES;
                    o_Actividad.XID_ANO = XID_ANO;
                    o_Actividad.DESC_ANO = DESC_ANO;
                    o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
                    ViewBag.ListaPersonaJuridica = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_emp_giro_por_lugar_avsec_a(CShrapEncryption.EncryptString(XCIUDAD, VariablesWeb.AuthKey), VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, XID_PERSONA_JURIDICA, XID_GIRO, XID_HABILITACION);
                    ViewData["XCOMBO_PERSONA_JUR"] = XID_PERSONA_JURIDICA;
                    o_Actividad.XID_CIUDAD = CShrapEncryption.EncryptString(XCIUDAD.Trim(), VariablesWeb.AuthKey);
                    o_Actividad.XID_GIRO = CShrapEncryption.EncryptString(XID_GIRO.Trim(), VariablesWeb.AuthKey);
                    o_Actividad.XID_HABILITACION = CShrapEncryption.EncryptString(XID_HABILITACION.Trim(), VariablesWeb.AuthKey);


                    o_Actividad.ID_AERODROMO = 0;
                    o_Actividad.ID_HELIPUERTO = 0;
                    o_Actividad.XID_AERODROMO = "";
                    o_Actividad.XID_HELIPUERTO = "";

                    ViewData["XID_AERODROMO_JUR"] = XID_AERODROMO;
                    ViewData["XID_HELIPUERTO_JUR"] = XID_HELIPUERTO;
                    o_Actividad.XID_ESTADO_ACTIVIDAD = CShrapEncryption.EncryptString("2", VariablesWeb.AuthKey);

                    ViewBag.ListarTipoActividadDS = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_tip_act_x_cord_avsec(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);
                    //ViewBag.ListaGiro = new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_giro(XID_GIRO);

                    //o_Actividad.DESC_GIRO = descr_giro;

                    List<T_GENM_CIUDAD> l_t_genm_ciudad = new List<T_GENM_CIUDAD>();
                    l_t_genm_ciudad = new T_GENM_CIUDAD_LN().prd_select_pais_ciudad_ds();
                    l_t_genm_ciudad = l_t_genm_ciudad.Where(p => p.XID_CIUDAD == Convert.ToInt32(XCIUDAD.Trim())).ToList();
                    o_Actividad.DESC_CIUDAD = l_t_genm_ciudad[0].DESCRIPCION;

                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS = o_Actividad;
                }
                else if (id_cordinacion_tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || id_cordinacion_tecnica == (int)EnumCoordinacionTecnica.Operaciones)
                {
                    T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_det_actividad_ds();
                    o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
                    //o_Actividad.ID_GIRO = ID_GIRO;
                    //o_Actividad.XID_GIRO = CShrapEncryption.EncryptString(ID_GIRO.ToString(), VariablesWeb.AuthKey);
                    o_Actividad.ID_MES = ID_MES;
                    o_Actividad.XID_ANO = XID_ANO;
                    o_Actividad.ID_HABILITACION = ID_HABILITACION;
                    o_Actividad.XID_HABILITACION = CShrapEncryption.EncryptString(ID_HABILITACION.ToString(), VariablesWeb.AuthKey);
                    o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
                    o_Actividad.ID_AERODROMO = 0;
                    o_Actividad.ID_HELIPUERTO = 0;
                    o_Actividad.XID_AERODROMO = "";
                    o_Actividad.XID_HELIPUERTO = "";
                    ViewData["XCOMBO_PERSONA_JUR"] = XID_PERSONA_JURIDICA;
                    ViewData["XID_AERODROMO_JUR"] = XID_AERODROMO;
                    ViewData["XID_HELIPUERTO_JUR"] = XID_HELIPUERTO;
                    o_Actividad.XID_ESTADO_ACTIVIDAD = CShrapEncryption.EncryptString("2", VariablesWeb.AuthKey);
                    ViewBag.ListaPersonaJuridica = new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_empresa(XDES_RAZON_SOCIAL);
                    o_Actividad.XID_GIROS = XID_GIROS;
                    o_Actividad.XID_HABILITACIONES = XID_HABILITACIONES;
                    ViewBag.ListaGiro = new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_giro(XID_GIRO);
                    o_Actividad.DESC_ANO = DESC_ANO;
                    //o_Actividad.DESC_GIRO = descr_giro;

                    //int Id_Persona_Juridica = Convert.ToInt32(XID_PERSONA_JURIDICA);
                    string Id_Cood_Tecnica = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
                    //int Id_Giro = Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[1], VariablesWeb.AuthKey));
                    //int Id_Habilitacion = Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[2], VariablesWeb.AuthKey));

                    ViewBag.ListarTipoActividadDS = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_tip_act_x_cord_avsec(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);
                    ViewBag.ListaInspectorIPM_IPO = new List<T_GENM_INSPECTOR>();  //new T_GENM_INSPECTOR_LN().prd_list_insp_resp_air_ope(Id_Persona_Juridica, o_Actividad.XID_ANO, o_Actividad.ID_MES, Id_Cood_Tecnica, Id_Giro, Id_Habilitacion);
                    ViewBag.ListaInspectorRegistra = new T_GENM_INSPECTOR_LN().prd_sel_inspector_cordtec_ds(id_cordinacion_tecnica);
                    o_GENM_INSPECCION.XINSPECTOR_REGISTRA = CShrapEncryption.EncryptString(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR.Trim(), VariablesWeb.AuthKey);

                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS = o_Actividad;
                }
                else
                {
                    T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_det_actividad_ds();
                    o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
                    //o_Actividad.ID_GIRO = ID_GIRO;
                    //o_Actividad.XID_GIRO = CShrapEncryption.EncryptString(ID_GIRO.ToString(), VariablesWeb.AuthKey);
                    o_Actividad.ID_MES = ID_MES;
                    o_Actividad.XID_ANO = XID_ANO;
                    o_Actividad.ID_HABILITACION = ID_HABILITACION;
                    o_Actividad.XID_HABILITACION = CShrapEncryption.EncryptString(ID_HABILITACION.ToString(), VariablesWeb.AuthKey);
                    o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
                    o_Actividad.ID_AERODROMO = 0;
                    o_Actividad.ID_HELIPUERTO = 0;
                    o_Actividad.XID_AERODROMO = "";
                    o_Actividad.XID_HELIPUERTO = "";
                    ViewData["XCOMBO_PERSONA_JUR"] = XID_PERSONA_JURIDICA;
                    ViewData["XID_AERODROMO_JUR"] = XID_AERODROMO;
                    ViewData["XID_HELIPUERTO_JUR"] = XID_HELIPUERTO;
                    o_Actividad.XID_ESTADO_ACTIVIDAD = CShrapEncryption.EncryptString("2", VariablesWeb.AuthKey);
                    ViewBag.ListaPersonaJuridica = new List<T_GENM_PERSONA_JURIDICA>();
                    ViewBag.ListaGiro = new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_giro(XID_GIRO);
                    o_Actividad.DESC_ANO = DESC_ANO;
                    //o_Actividad.DESC_GIRO = descr_giro;
                    o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS = o_Actividad;
                }





            }
            else
            {
                o_GENM_INSPECCION = new T_GENM_INSPECCION();
                o_GENM_INSPECCION.XINSPECCION = IDINSPECCION;
                o_GENM_INSPECCION = new T_GENM_INSPECCION_LN().prd_detalle_Inspeccion(o_GENM_INSPECCION);
                o_GENM_INSPECCION.XID_OFICIO_INSP = new T_GENM_OFICIO_INSPECCION_LN().prd_dato_Id_Oficio(o_GENM_INSPECCION.XINSPECCION);
                    
            }

            LlenarCombos(o_GENM_INSPECCION);

            switch (id_cordinacion_tecnica)
            {
                case ((int)EnumCoordinacionTecnica.Aeronavegavilidad): return PartialView("_ProgramadasAir", o_GENM_INSPECCION);
                case ((int)EnumCoordinacionTecnica.AVSEC): return PartialView("_ProgramadasAvsec", o_GENM_INSPECCION);
                case ((int)EnumCoordinacionTecnica.NavegacionAerea): return PartialView("_NoProgramadaNavegacionAerea", o_GENM_INSPECCION);
                case ((int)EnumCoordinacionTecnica.Aerodromos): return PartialView("_NoProgramadaAerodromos", o_GENM_INSPECCION);
                case ((int)EnumCoordinacionTecnica.Operaciones): return PartialView("_NoProgramadaOperaciones", o_GENM_INSPECCION);
                default: return PartialView("_ProgramadasAvsec", o_GENM_INSPECCION);

            }

        }

        [UserSystem]
        public ActionResult getCantidadAvsecInsp(string XID_PLAN_VIGILANCIA_DS = "", string XID_DIRECCION_COORDINACION = "", string XID_GIRO = "", string XID_PERSONA_JURIDICA = "", string XID_ANO = "", int ID_MES = 0, string XID_HABILITACION = "", string XCIUDAD = "")
        {
            int ID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
            int total = 0;

            total = new T_MAE_TIPO_INSPECCION_LN().prd_tipo_plan_cont_avse_x_insp(XID_PLAN_VIGILANCIA_DS, XID_GIRO, XID_PERSONA_JURIDICA, XID_HABILITACION, XID_ANO, ID_MES, XCIUDAD, ID_INSPECTOR);

            return Json(new { total = total }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult getCantidadAirOpeInsp(string XID_PLAN_VIGILANCIA_DS = "", string XID_DIRECCION_COORDINACION = "", string XID_GIRO = "", string XID_PERSONA_JURIDICA = "", string XID_ANO = "", int ID_MES = 0, string XID_HABILITACION = "")
        {
            int ID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
            int total = 0;

            total = new T_MAE_TIPO_INSPECCION_LN().prd_plan_cont_airope_x_insp(XID_PLAN_VIGILANCIA_DS, XID_GIRO, XID_PERSONA_JURIDICA, XID_HABILITACION, XID_ANO, ID_MES, ID_INSPECTOR);

            return Json(new { total = total }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public JsonResult ComboInspPlanVigiProgramadaAvsecInsp(string XID_PERSONA_JURIDICA = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_ANO = "", int ID_MES = 0, string XCIUDAD = "", int ID_TIPO_ACTIVIDAD = 0)
        {
            bool flag = true;
            string message = "";

            string XIdPersonaJuridica = XID_PERSONA_JURIDICA.Trim().Split('^')[0].ToString();
            string XIdGiro = XID_PERSONA_JURIDICA.Trim().Split('^')[1].ToString();
            string XIdHabilitacion = XID_PERSONA_JURIDICA.Trim().Split('^')[2].ToString();
            string XIdCiudad = XCIUDAD;

            int IdPersonaJuridica = Convert.ToInt32(CShrapEncryption.DecryptString(XIdPersonaJuridica.Trim(), VariablesWeb.AuthKey));
            int IdGiro = Convert.ToInt32(CShrapEncryption.DecryptString(XIdGiro.Trim(), VariablesWeb.AuthKey));
            int IdHabilitacion = Convert.ToInt32(CShrapEncryption.DecryptString(XIdHabilitacion.Trim(), VariablesWeb.AuthKey));

            int ID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);

            if (ID_TIPO_ACTIVIDAD == (int)EnumTipoActividad.Id_Programada)
            {
                List<T_MAE_TIPO_INSPECCION> TiposInsp = new T_MAE_TIPO_INSPECCION_LN().prd_tip_plan_avsec_x_ins(XID_PLAN_VIGILANCIA_DS, XIdGiro, XIdPersonaJuridica, XID_ANO, ID_MES, XIdHabilitacion, XIdCiudad, ID_INSPECTOR);

                return Json(new
                {
                    rpta = flag,
                    message = message,
                    l_MAE_TIPO_INSPECCION = TiposInsp
                }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                var ID_GIRO = Convert.ToInt32(CShrapEncryption.DecryptString(XIdGiro.Trim(), VariablesWeb.AuthKey));

                List<T_MAE_TIPO_INSPECCION> TiposInsp = new T_MAE_TIPO_INSPECCION_LN().prd_lista_tip_ins_cordi(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, "1", ID_GIRO);

                return Json(new
                {
                    rpta = flag,
                    message = message,
                    l_MAE_TIPO_INSPECCION = TiposInsp
                }, JsonRequestBehavior.AllowGet);

            }
        }

        [UserSystemAttribute]
        public JsonResult ComboInspPlanVigiProgramAirOpeInsp(string XID_PERSONA_JURIDICA = "", string XID_GIRO = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_ANO = "", int ID_MES = 0, int ID_TIPO_ACTIVIDAD = 0)
        {
            bool flag = true;
            string message = "";

            string XIdPersonaJuridica = XID_PERSONA_JURIDICA.Trim().Split('^')[0].ToString();
            string XIdGiro = XID_GIRO.Trim().Split('^')[1].ToString();
            string XIdHabilitacion = XID_GIRO.Trim().Split('^')[2].ToString();
            string Id_Cood_Tecnica = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
            
            int IdPersonaJuridica = Convert.ToInt32(CShrapEncryption.DecryptString(XIdPersonaJuridica.Trim(), VariablesWeb.AuthKey));
            int IdGiro = Convert.ToInt32(CShrapEncryption.DecryptString(XIdGiro.Trim(), VariablesWeb.AuthKey));
            int IdHabilitacion = Convert.ToInt32(CShrapEncryption.DecryptString(XIdHabilitacion.Trim(), VariablesWeb.AuthKey));

            int ID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);

            if (ID_TIPO_ACTIVIDAD == (int)EnumTipoActividad.Id_Programada)
            {
                List<T_MAE_TIPO_INSPECCION> TiposInsp = new T_MAE_TIPO_INSPECCION_LN().prd_tip_plan_airope_x_ins(XID_PLAN_VIGILANCIA_DS, XIdGiro, XIdPersonaJuridica, XID_ANO, ID_MES, XIdHabilitacion, ID_INSPECTOR);

                List<T_GENM_INSPECTOR> Inspector = new T_GENM_INSPECTOR_LN().prd_list_insp_resp_air_ope(IdPersonaJuridica, XID_ANO, ID_MES, Id_Cood_Tecnica, IdGiro, IdHabilitacion);

                return Json(new
                {
                    rpta = flag,
                    message = message,
                    l_MAE_TIPO_INSPECCION = TiposInsp,
                    l_GENM_INSPECTOR = Inspector
                }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                var ID_GIRO = Convert.ToInt32(CShrapEncryption.DecryptString(XIdGiro.Trim(), VariablesWeb.AuthKey));

                List<T_MAE_TIPO_INSPECCION> TiposInsp = new T_MAE_TIPO_INSPECCION_LN().prd_lista_tip_ins_cordi(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, "1", ID_GIRO);

                List<T_GENM_INSPECTOR> Inspector = new T_GENM_INSPECTOR_LN().prd_list_insp_resp_air_ope(IdPersonaJuridica, XID_ANO, ID_MES, Id_Cood_Tecnica, IdGiro, IdHabilitacion);

                return Json(new
                {
                    rpta = flag,
                    message = message,
                    l_MAE_TIPO_INSPECCION = TiposInsp,
                    l_GENM_INSPECTOR = Inspector
                }, JsonRequestBehavior.AllowGet);

            }
        }

        [UserSystemAttribute]
        [HttpPost]
        public ActionResult SaveInspeccionTotalAvsec(T_GEND_ACTIVIDAD_DS oActividad, T_GENM_INSPECCION oInspeccion)
        {

            oInspeccion.FEC_ACT = DateTime.Now;
            oInspeccion.FEC_REG = DateTime.Now;

            string r1 = CShrapEncryption.DecryptString(oInspeccion.XACTIVIDAD_DS, VariablesWeb.AuthKey);

            var valido = TryUpdateModel<T_GENM_INSPECCION>(oInspeccion);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultDiscrepancia = new Dictionary<string, object>();
            Dictionary<string, object> resultActividad = new Dictionary<string, object>();
            string id_inspeccion = "";

            try
            {
                int IdCoordinacionTecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                if (oInspeccion.XINSPECCION.Trim().Equals(string.Empty))
                {

                    oActividad.FEC_REG = Variables.FechaHoy;
                    oActividad.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oActividad.ID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);                    
                    oActividad.ID_PERSONA_JURIDICA = Convert.ToInt32(CShrapEncryption.DecryptString(oActividad.XID_PERSONA_JURIDICA.Split('^')[0].Trim(), VariablesWeb.AuthKey));
                    oActividad.ID_GIRO = Convert.ToInt32(CShrapEncryption.DecryptString(oActividad.XID_PERSONA_JURIDICA.Split('^')[1].Trim(), VariablesWeb.AuthKey));
                    oActividad.ID_HABILITACION = Convert.ToInt32(CShrapEncryption.DecryptString(oActividad.XID_PERSONA_JURIDICA.Split('^')[2].Trim(), VariablesWeb.AuthKey));
                    oActividad.ID_AERODROMO = Convert.ToInt32(oActividad.ID_AERODROMO);
                    oActividad.ID_HELIPUERTO = Convert.ToInt32(oActividad.ID_HELIPUERTO);
                    oActividad.XID_CIUDAD = oActividad.XID_CIUDAD.Trim();
                    oActividad.ID_TIPO_ACTIVIDAD_DS = oActividad.ID_TIPO_ACTIVIDAD_DS;
                    


                    if (oActividad.ID_TIPO_ACTIVIDAD_DS == (int)EnumTipoActividad.Id_Programada)
                    {
                        oActividad.XFECHA_INICIO = oInspeccion.FECHA_INICIO.ToString("dd/MM/yyyy");
                        oActividad.XFECHA_FIN = oInspeccion.FECHA_FIN.ToString("dd/MM/yyyy");
                        oActividad.ID_CIUDAD = Convert.ToInt32(CShrapEncryption.DecryptString(oActividad.XID_CIUDAD.Trim(), VariablesWeb.AuthKey));
                        oActividad.ID_TIPO_INSPECCION = Convert.ToInt32(oActividad.XID_TIPO_INSPECCION);

                        resultActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_create_order_insp_avsec(oActividad);
                    }
                    else
                    {
                        resultActividad = new T_GENM_INSPECCION_LN().prd_create_orde_inspec_no_prog_avsec(oActividad);
                    }
                                        
                    
                   

                    if (Convert.ToBoolean(resultActividad["flag"]))
                    {
                        oInspeccion.FEC_REG = Variables.FechaHoy;
                        oInspeccion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oInspeccion.FLG_ESTADO = true;
                        string id_actividad = CShrapEncryption.EncryptString(resultActividad["Out_Id_Actividad"].ToString(), VariablesWeb.AuthKey);

                        //string XGIRO = oInspeccion.XGIRO;
                        string XPERSONAJURIDICA = oInspeccion.XPERSONA_JURIDICA;

                        oActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_detalle_actividas_ds(id_actividad);
                        oInspeccion.XACTIVIDAD_DS = oActividad.XID_ACTIVIDAD_DS;
                        string N1 = CShrapEncryption.DecryptString(oActividad.XID_ACTIVIDAD_DS, VariablesWeb.AuthKey);
                        oInspeccion.XTIPO_ACTIVIDAD_DS = oActividad.XID_TIPO_ACTIVIDAD_DS;
                        string N2 = CShrapEncryption.DecryptString(oActividad.XID_TIPO_ACTIVIDAD_DS, VariablesWeb.AuthKey);
                        oInspeccion.XTIPO_INSPECCION = oActividad.XID_TIPO_INSPECCION;

                        //oInspeccion.XPERSONA_JURIDICA = oActividad.XID_PERSONA_JURIDICA;
                        oInspeccion.XPERSONA_JURIDICA = XPERSONAJURIDICA.Split('^')[0];

                        oInspeccion.XGIRO = XPERSONAJURIDICA.Split('^')[1];
                        oInspeccion.XHABILITACION = XPERSONAJURIDICA.Split('^')[2];
                        oInspeccion.ID_AERODROMO = oActividad.ID_AERODROMO;
                        oInspeccion.ID_HELIPUERTO = oActividad.ID_HELIPUERTO;
                        oInspeccion.XID_CIUDAD = oActividad.XID_CIUDAD;


                        result = new T_GENM_INSPECCION_LN().prd_inserta_Inspeccion(oInspeccion);
                        id_inspeccion = Convert.ToString(result["Id_Inspeccion"]);
                    }
                }
                else
                {

                    oActividad.ID_INSPECTOR_OPS = 0;
                    oActividad.ID_INSPECTOR_AIR = 0;
                    oActividad.FEC_REG = Variables.FechaHoy;
                    oActividad.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oActividad.ID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
                    oActividad.ID_TIPO_ACTIVIDAD_DS = oActividad.ID_TIPO_ACTIVIDAD_DS;
                    oActividad.XID_ACTIVIDAD_DS = oInspeccion.XACTIVIDAD_DS;

                    string XPERSONA_JURIDICA = oActividad.XID_PERSONA_JURIDICA;


                    oActividad.ID_GIRO = Convert.ToInt32(CShrapEncryption.DecryptString(XPERSONA_JURIDICA.Split('^')[1].Trim(), VariablesWeb.AuthKey));
                    oActividad.ID_HABILITACION = Convert.ToInt32(CShrapEncryption.DecryptString(XPERSONA_JURIDICA.Split('^')[2].Trim(), VariablesWeb.AuthKey));
                    oActividad.ID_AERODROMO = Convert.ToInt32(oActividad.ID_AERODROMO);
                    oActividad.ID_HELIPUERTO = Convert.ToInt32(oActividad.ID_HELIPUERTO);
                    oActividad.XID_PERSONA_JURIDICA = CShrapEncryption.DecryptString(XPERSONA_JURIDICA.Split('^')[0].Trim(), VariablesWeb.AuthKey);

                    result = new T_GEND_ACTIVIDAD_DS_LN().prd_actualiza_orden_inspeccion(oActividad);
                    

                    oActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_detalle_actividas_ds(oInspeccion.XACTIVIDAD_DS);

                    string activ = CShrapEncryption.DecryptString(oInspeccion.XACTIVIDAD_DS, VariablesWeb.AuthKey);
                    //string XPERSONA_JURIDICA = oActividad.XID_PERSONA_JURIDICA;
                    string XPERSONA_JURIDICA_INS = oInspeccion.XPERSONA_JURIDICA;

                    oInspeccion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oInspeccion.FEC_ACT = Variables.FechaHoy;
                    oInspeccion.FLG_ESTADO = true;
                    //oInspeccion.XPERSONA_JURIDICA = oInspeccion.XPERSONA_JURIDICA;
                    oInspeccion.XTIPO_INSPECCION = CShrapEncryption.EncryptString(oInspeccion.XTIPO_INSPECCION, VariablesWeb.AuthKey);
                    oInspeccion.XPERSONA_JURIDICA = XPERSONA_JURIDICA_INS.Split('^')[0];
                    oInspeccion.XGIRO = XPERSONA_JURIDICA_INS.Split('^')[1];
                    oInspeccion.XHABILITACION = XPERSONA_JURIDICA_INS.Split('^')[2];
                    oInspeccion.ID_AERODROMO = oActividad.ID_AERODROMO;
                    oInspeccion.ID_HELIPUERTO = oActividad.ID_HELIPUERTO;
                    oInspeccion.XID_CIUDAD = oActividad.XID_CIUDAD.Trim();

                    result = new T_GENM_INSPECCION_LN().prd_actualiza_inspeccion(oInspeccion);
                    id_inspeccion = oInspeccion.XINSPECCION;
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

            return Json(new
            {
                rpta = true,
                inspeccion = id_inspeccion,
                actividad = oActividad.XID_ACTIVIDAD_DS,
                persona_juridica = oActividad.XID_PERSONA_JURIDICA,
                tipo_inspeccion = oActividad.XID_TIPO_ACTIVIDAD_DS,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                isRedirect = false,
                redirectUrl = string.Empty
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public ActionResult SaveInspeccionTotalAirOpe(T_GEND_ACTIVIDAD_DS oActividad, T_GENM_INSPECCION oInspeccion)
        {

            oInspeccion.FEC_ACT = DateTime.Now;
            oInspeccion.FEC_REG = DateTime.Now;

            string r1 = CShrapEncryption.DecryptString(oInspeccion.XACTIVIDAD_DS, VariablesWeb.AuthKey);

            var valido = TryUpdateModel<T_GENM_INSPECCION>(oInspeccion);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultDiscrepancia = new Dictionary<string, object>();
            Dictionary<string, object> resultActividad = new Dictionary<string, object>();
            string id_inspeccion = "";

            try
            {
                int IdCoordinacionTecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                if (oInspeccion.XINSPECCION.Trim().Equals(string.Empty))
                {

                    oActividad.FEC_REG = Variables.FechaHoy;
                    oActividad.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oActividad.ID_INSPECTOR = Convert.ToInt32(CShrapEncryption.DecryptString(oActividad.XINSPECTOR_IPM_IPO.Trim(), VariablesWeb.AuthKey));
                    oActividad.ID_TIPO_ACTIVIDAD_DS = oActividad.ID_TIPO_ACTIVIDAD_DS;
                    oActividad.ID_GIRO = Convert.ToInt32(CShrapEncryption.DecryptString(oInspeccion.XGIRO.Split('^')[1], VariablesWeb.AuthKey));
                    oActividad.ID_HABILITACION = Convert.ToInt32(CShrapEncryption.DecryptString(oInspeccion.XGIRO.Split('^')[2], VariablesWeb.AuthKey));
                    if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Operaciones)
                    {
                        oActividad.ID_AERODROMO = Convert.ToInt32(oActividad.ID_AERODROMO);
                        oActividad.ID_HELIPUERTO = Convert.ToInt32(oActividad.ID_HELIPUERTO);
                    }
                    else
                    {
                        oActividad.ID_AERODROMO = Convert.ToInt32(CShrapEncryption.DecryptString(oActividad.XID_AERODROMO, VariablesWeb.AuthKey));
                        oActividad.ID_HELIPUERTO = Convert.ToInt32(CShrapEncryption.DecryptString(oActividad.XID_HELIPUERTO, VariablesWeb.AuthKey));
                    }
                    oActividad.XID_PERSONA_JURIDICA = CShrapEncryption.DecryptString(oActividad.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);

                    if (Convert.ToInt32(oActividad.XID_TIPO_INSPECCION) == (int)EnumTipoInspeccion.IdInspeccionBase || Convert.ToInt32(oActividad.XID_TIPO_INSPECCION) == (int)EnumTipoInspeccion.IdInspeccionCiac || Convert.ToInt32(oActividad.XID_TIPO_INSPECCION) == (int)EnumTipoInspeccion.IdInspeccionCiac2)
                    {
                        if (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Operaciones) || IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                        {
                            oActividad.ID_INSPECTOR_OPS = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Operaciones)) ? oActividad.ID_INSPECTOR : 0;
                            oActividad.ID_INSPECTOR_AIR = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Aeronavegavilidad)) ? oActividad.ID_INSPECTOR : 0;

                            resultActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_orden_insp_no_programada_base(oActividad);

                            if (Convert.ToBoolean(resultActividad["flag"]))
                            {
                                if (oActividad.XID_INSPECTOR_OTRO != null)
                                {
                                    foreach (int obj in oActividad.XID_INSPECTOR_OTRO)
                                    {
                                        T_GEND_INSPEC_BASE_DET_INSPEC T_Gend_Inspec_Base_Det_Inspec = new T_GEND_INSPEC_BASE_DET_INSPEC();
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECTOR = obj;
                                        T_Gend_Inspec_Base_Det_Inspec.FLG_ESTADO = true;
                                        T_Gend_Inspec_Base_Det_Inspec.FEC_REG = DateTime.Now;
                                        T_Gend_Inspec_Base_Det_Inspec.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE_DETALLE = Convert.ToInt32(resultActividad["Out_Id_Inspec_Base_Detalle"].ToString());
                                        T_Gend_Inspec_Base_Det_Inspec.ID_ACTIVIDAD = Convert.ToInt32(resultActividad["Out_Id_Actividad"].ToString());
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE = Convert.ToInt32(resultActividad["Out_Id_Inspeccion_Base"].ToString());

                                        Dictionary<string, object> resultDetalle = new Dictionary<string, object>();
                                        resultDetalle = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_det_inp_base(T_Gend_Inspec_Base_Det_Inspec);

                                    }
                                }

                            }
                        }
                    }
                    else if (Convert.ToInt32(oActividad.XID_TIPO_INSPECCION) == (int)EnumTipoInspeccion.IdInspeccionOMA || Convert.ToInt32(oActividad.XID_TIPO_INSPECCION) == (int)EnumTipoInspeccion.IdInspeccionOMAE || Convert.ToInt32(oActividad.XID_TIPO_INSPECCION) == (int)EnumTipoInspeccion.IdInspeccionCITM)
                    {
                        if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                        {
                            oActividad.ID_INSPECTOR_AIR = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Aeronavegavilidad)) ? oActividad.ID_INSPECTOR : 0;

                            resultActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_insert_insp_no_prog_base(oActividad);

                            if (Convert.ToBoolean(resultActividad["flag"]))
                            {
                                if (oActividad.XID_INSPECTOR_OTRO != null)
                                {
                                    foreach (int obj in oActividad.XID_INSPECTOR_OTRO)
                                    {
                                        T_GEND_INSPEC_BASE_DET_INSPEC T_Gend_Inspec_Base_Det_Inspec = new T_GEND_INSPEC_BASE_DET_INSPEC();
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECTOR = obj;
                                        T_Gend_Inspec_Base_Det_Inspec.FLG_ESTADO = true;
                                        T_Gend_Inspec_Base_Det_Inspec.FEC_REG = DateTime.Now;
                                        T_Gend_Inspec_Base_Det_Inspec.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE_DETALLE = Convert.ToInt32(resultActividad["Out_Id_Inspec_Base_Detalle"].ToString());
                                        T_Gend_Inspec_Base_Det_Inspec.ID_ACTIVIDAD = Convert.ToInt32(resultActividad["Out_Id_Actividad"].ToString());
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE = Convert.ToInt32(resultActividad["Out_Id_Inspeccion_Base"].ToString());

                                        Dictionary<string, object> resultDetalle = new Dictionary<string, object>();
                                        resultDetalle = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_det_inp_base(T_Gend_Inspec_Base_Det_Inspec);

                                    }
                                }

                            }
                        }
                    }
                    else if (Convert.ToInt32(oActividad.XID_TIPO_INSPECCION) == (int)EnumTipoInspeccion.IdInspeccionCiac1)
                    {
                        if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Operaciones)
                        {
                            oActividad.ID_INSPECTOR_OPS = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Operaciones)) ? oActividad.ID_INSPECTOR : 0;

                            resultActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_insert_no_prog_ops_base(oActividad);

                            if (Convert.ToBoolean(resultActividad["flag"]))
                            {
                                if (oActividad.XID_INSPECTOR_OTRO != null)
                                {
                                    foreach (int obj in oActividad.XID_INSPECTOR_OTRO)
                                    {
                                        T_GEND_INSPEC_BASE_DET_INSPEC T_Gend_Inspec_Base_Det_Inspec = new T_GEND_INSPEC_BASE_DET_INSPEC();
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECTOR = obj;
                                        T_Gend_Inspec_Base_Det_Inspec.FLG_ESTADO = true;
                                        T_Gend_Inspec_Base_Det_Inspec.FEC_REG = DateTime.Now;
                                        T_Gend_Inspec_Base_Det_Inspec.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE_DETALLE = Convert.ToInt32(resultActividad["Out_Id_Inspec_Base_Detalle"].ToString());
                                        T_Gend_Inspec_Base_Det_Inspec.ID_ACTIVIDAD = Convert.ToInt32(resultActividad["Out_Id_Actividad"].ToString());
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE = Convert.ToInt32(resultActividad["Out_Id_Inspeccion_Base"].ToString());

                                        Dictionary<string, object> resultDetalle = new Dictionary<string, object>();
                                        resultDetalle = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_det_inp_base(T_Gend_Inspec_Base_Det_Inspec);

                                    }
                                }

                            }
                        }
                    }
                    else
                    {
                        resultActividad = new T_GENM_INSPECCION_LN().prd_inserta_orden_insp_airope(oActividad);
                    }

                    if (Convert.ToBoolean(resultActividad["flag"]))
                    {
                        oInspeccion.FEC_REG = Variables.FechaHoy;
                        oInspeccion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oInspeccion.FLG_ESTADO = true;
                        string id_actividad = CShrapEncryption.EncryptString(resultActividad["Out_Id_Actividad"].ToString(), VariablesWeb.AuthKey);
                        string XGIRO = oInspeccion.XGIRO;

                        oActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_detalle_actividas_ds(id_actividad);
                        oInspeccion.XACTIVIDAD_DS = oActividad.XID_ACTIVIDAD_DS;
                        string N1 = CShrapEncryption.DecryptString(oActividad.XID_ACTIVIDAD_DS, VariablesWeb.AuthKey);
                        oInspeccion.XTIPO_ACTIVIDAD_DS = oActividad.XID_TIPO_ACTIVIDAD_DS;
                        string N2 = CShrapEncryption.DecryptString(oActividad.XID_TIPO_ACTIVIDAD_DS, VariablesWeb.AuthKey);
                        oInspeccion.XPERSONA_JURIDICA = oActividad.XID_PERSONA_JURIDICA;
                        oInspeccion.XTIPO_INSPECCION = oActividad.XID_TIPO_INSPECCION;
                        oInspeccion.XGIRO = XGIRO.Split('^')[1];
                        oInspeccion.XHABILITACION = XGIRO.Split('^')[2];
                        oInspeccion.ID_AERODROMO = oActividad.ID_AERODROMO;
                        oInspeccion.ID_HELIPUERTO = oActividad.ID_HELIPUERTO;

                        if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Operaciones)
                        {
                            oInspeccion.XINSPECTOR_REGISTRA = oInspeccion.XINSPECTOR_REGISTRA;
                        }
                        else
                        {
                            oInspeccion.XINSPECTOR_REGISTRA = DataUtil.StringReturnCero(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
                        }

                        result = new T_GENM_INSPECCION_LN().prd_inserta_inspeccion_total(oInspeccion);
                        id_inspeccion = Convert.ToString(result["Id_Inspeccion"]);
                    }
                }
                else
                {

                    oActividad.ID_INSPECTOR_OPS = 0;
                    oActividad.ID_INSPECTOR_AIR = 0;
                    oActividad.FEC_REG = Variables.FechaHoy;
                    oActividad.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oActividad.ID_INSPECTOR = Convert.ToInt32(CShrapEncryption.DecryptString(oActividad.XINSPECTOR_IPM_IPO.Trim(), VariablesWeb.AuthKey));
                    oActividad.ID_TIPO_ACTIVIDAD_DS = oActividad.ID_TIPO_ACTIVIDAD_DS;
                    oActividad.ID_GIRO = Convert.ToInt32(CShrapEncryption.DecryptString(oInspeccion.XGIRO.Split('^')[1], VariablesWeb.AuthKey));
                    oActividad.ID_HABILITACION = Convert.ToInt32(CShrapEncryption.DecryptString(oInspeccion.XGIRO.Split('^')[2], VariablesWeb.AuthKey));
                    oActividad.XID_ACTIVIDAD_DS = oInspeccion.XACTIVIDAD_DS;

                    if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Operaciones)
                    {
                        oActividad.ID_AERODROMO = Convert.ToInt32(oActividad.ID_AERODROMO);
                        oActividad.ID_HELIPUERTO = Convert.ToInt32(oActividad.ID_HELIPUERTO);
                    }
                    else
                    {
                        oActividad.ID_AERODROMO = Convert.ToInt32(CShrapEncryption.DecryptString(oActividad.XID_AERODROMO, VariablesWeb.AuthKey));
                        oActividad.ID_HELIPUERTO = Convert.ToInt32(CShrapEncryption.DecryptString(oActividad.XID_HELIPUERTO, VariablesWeb.AuthKey));
                    }
                    oActividad.XID_PERSONA_JURIDICA = CShrapEncryption.DecryptString(oActividad.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);

                    if (Convert.ToInt32(oActividad.XID_TIPO_INSPECCION) == (int)EnumTipoInspeccion.IdInspeccionBase || Convert.ToInt32(oActividad.XID_TIPO_INSPECCION) == (int)EnumTipoInspeccion.IdInspeccionCiac || Convert.ToInt32(oActividad.XID_TIPO_INSPECCION) == (int)EnumTipoInspeccion.IdInspeccionCiac2)
                    {
                        if (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Operaciones) || IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                        {
                            oActividad.ID_INSPECTOR_OPS = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Operaciones)) ? oActividad.ID_INSPECTOR : 0;
                            oActividad.ID_INSPECTOR_AIR = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Aeronavegavilidad)) ? oActividad.ID_INSPECTOR : 0;

                            resultActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_actualiza_orden_insp_no_programada_base(oActividad);

                            if (Convert.ToBoolean(resultActividad["flag"]))
                            {
                                if (oActividad.XID_INSPECTOR_OTRO != null)
                                {
                                    foreach (int obj in oActividad.XID_INSPECTOR_OTRO)
                                    {
                                        T_GEND_INSPEC_BASE_DET_INSPEC T_Gend_Inspec_Base_Det_Inspec = new T_GEND_INSPEC_BASE_DET_INSPEC();
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECTOR = obj;
                                        T_Gend_Inspec_Base_Det_Inspec.FLG_ESTADO = true;
                                        T_Gend_Inspec_Base_Det_Inspec.FEC_REG = DateTime.Now;
                                        T_Gend_Inspec_Base_Det_Inspec.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE_DETALLE = Convert.ToInt32(resultActividad["Out_Id_Inspec_Base_Detalle"].ToString());
                                        T_Gend_Inspec_Base_Det_Inspec.ID_ACTIVIDAD = Convert.ToInt32(resultActividad["Out_Id_Actividad"].ToString());
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE = Convert.ToInt32(resultActividad["Out_Id_Inspeccion_Base"].ToString());

                                        Dictionary<string, object> resultDetalle = new Dictionary<string, object>();
                                        resultDetalle = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_det_inp_base(T_Gend_Inspec_Base_Det_Inspec);

                                    }
                                }
                            }
                        }
                        else
                        {
                            result = new T_GEND_ACTIVIDAD_DS_LN().prd_actualiza_orden_inspeccion(oActividad);
                        }
                    }
                    else if (Convert.ToInt32(oActividad.XID_TIPO_INSPECCION) == (int)EnumTipoInspeccion.IdInspeccionOMA || Convert.ToInt32(oActividad.XID_TIPO_INSPECCION) == (int)EnumTipoInspeccion.IdInspeccionOMAE || Convert.ToInt32(oActividad.XID_TIPO_INSPECCION) == (int)EnumTipoInspeccion.IdInspeccionCITM)
                    {
                        if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                        {
                            oActividad.ID_INSPECTOR_AIR = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Aeronavegavilidad)) ? oActividad.ID_INSPECTOR : 0;

                            resultActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_actua_insp_no_prog_base(oActividad);

                            if (Convert.ToBoolean(resultActividad["flag"]))
                            {
                                if (oActividad.XID_INSPECTOR_OTRO != null)
                                {
                                    foreach (int obj in oActividad.XID_INSPECTOR_OTRO)
                                    {
                                        T_GEND_INSPEC_BASE_DET_INSPEC T_Gend_Inspec_Base_Det_Inspec = new T_GEND_INSPEC_BASE_DET_INSPEC();
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECTOR = obj;
                                        T_Gend_Inspec_Base_Det_Inspec.FLG_ESTADO = true;
                                        T_Gend_Inspec_Base_Det_Inspec.FEC_REG = DateTime.Now;
                                        T_Gend_Inspec_Base_Det_Inspec.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE_DETALLE = Convert.ToInt32(resultActividad["Out_Id_Inspec_Base_Detalle"].ToString());
                                        T_Gend_Inspec_Base_Det_Inspec.ID_ACTIVIDAD = Convert.ToInt32(resultActividad["Out_Id_Actividad"].ToString());
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE = Convert.ToInt32(resultActividad["Out_Id_Inspeccion_Base"].ToString());

                                        Dictionary<string, object> resultDetalle = new Dictionary<string, object>();
                                        resultDetalle = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_det_inp_base(T_Gend_Inspec_Base_Det_Inspec);

                                    }
                                }
                            }
                        }
                        else
                        {
                            result = new T_GEND_ACTIVIDAD_DS_LN().prd_actualiza_orden_inspeccion(oActividad);
                        }
                    }
                    else if (Convert.ToInt32(oActividad.XID_TIPO_INSPECCION) == (int)EnumTipoInspeccion.IdInspeccionCiac1)
                    {
                        if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Operaciones)
                        {
                            oActividad.ID_INSPECTOR_OPS = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Operaciones)) ? oActividad.ID_INSPECTOR : 0;

                            resultActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_actua_no_prog_ope_base(oActividad);

                            if (Convert.ToBoolean(resultActividad["flag"]))
                            {
                                if (oActividad.XID_INSPECTOR_OTRO != null)
                                {
                                    foreach (int obj in oActividad.XID_INSPECTOR_OTRO)
                                    {
                                        T_GEND_INSPEC_BASE_DET_INSPEC T_Gend_Inspec_Base_Det_Inspec = new T_GEND_INSPEC_BASE_DET_INSPEC();
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECTOR = obj;
                                        T_Gend_Inspec_Base_Det_Inspec.FLG_ESTADO = true;
                                        T_Gend_Inspec_Base_Det_Inspec.FEC_REG = DateTime.Now;
                                        T_Gend_Inspec_Base_Det_Inspec.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE_DETALLE = Convert.ToInt32(resultActividad["Out_Id_Inspec_Base_Detalle"].ToString());
                                        T_Gend_Inspec_Base_Det_Inspec.ID_ACTIVIDAD = Convert.ToInt32(resultActividad["Out_Id_Actividad"].ToString());
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE = Convert.ToInt32(resultActividad["Out_Id_Inspeccion_Base"].ToString());

                                        Dictionary<string, object> resultDetalle = new Dictionary<string, object>();
                                        resultDetalle = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_det_inp_base(T_Gend_Inspec_Base_Det_Inspec);

                                    }
                                }
                            }
                        }
                        else
                        {
                            result = new T_GEND_ACTIVIDAD_DS_LN().prd_actualiza_orden_inspeccion(oActividad);
                        }
                    }
                    else
                    {
                        result = new T_GEND_ACTIVIDAD_DS_LN().prd_actualiza_orden_inspeccion(oActividad);
                    }


                    oActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_detalle_actividas_ds(oInspeccion.XACTIVIDAD_DS);

                    string activ = CShrapEncryption.DecryptString(oInspeccion.XACTIVIDAD_DS, VariablesWeb.AuthKey);
                    string XGIRO = oInspeccion.XGIRO;

                    oInspeccion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oInspeccion.FEC_ACT = Variables.FechaHoy;
                    oInspeccion.FLG_ESTADO = true;
                    oInspeccion.XPERSONA_JURIDICA = oInspeccion.XPERSONA_JURIDICA;
                    oInspeccion.XTIPO_INSPECCION = CShrapEncryption.EncryptString(oInspeccion.XTIPO_INSPECCION, VariablesWeb.AuthKey);
                    oInspeccion.XGIRO = XGIRO.Split('^')[1];
                    oInspeccion.XHABILITACION = XGIRO.Split('^')[2];
                    oInspeccion.ID_AERODROMO = oActividad.ID_AERODROMO;
                    oInspeccion.ID_HELIPUERTO = oActividad.ID_HELIPUERTO;

                    if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Operaciones)
                    {
                        oInspeccion.XINSPECTOR_REGISTRA = oInspeccion.XINSPECTOR_REGISTRA;
                    }
                    else
                    {
                        oInspeccion.XINSPECTOR_REGISTRA = DataUtil.StringReturnCero(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
                    }

                    result = new T_GENM_INSPECCION_LN().prd_actualiza_inspeccion_total(oInspeccion);
                    id_inspeccion = oInspeccion.XINSPECCION;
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

            return Json(new
            {
                rpta = true,
                inspeccion = id_inspeccion,
                actividad = oActividad.XID_ACTIVIDAD_DS,
                persona_juridica = oActividad.XID_PERSONA_JURIDICA,
                tipo_inspeccion = oActividad.XID_TIPO_ACTIVIDAD_DS,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                isRedirect = false,
                redirectUrl = string.Empty
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        public ActionResult IndexFinanciera(string Index = "")
        {
            if (String.IsNullOrEmpty(Index)) return HttpNotFound("No se suministro el parámetro correcto.");

            T_GENM_PLAN_VIGILANCIA_DS o_PlanVigilanciaDS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_det_plan_vigilancia_ds(Index);

            ViewBag.ListPersonaJuridica = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_air_ope_coord_tecnica_insp_int(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);
            ViewBag.ListMes = new T_MAE_MES_LN().prd_select_mes();

            var mes_pa = DateTime.Now.Month.ToString();
            o_PlanVigilanciaDS.ID_MES = Convert.ToInt32(mes_pa);

            return View(o_PlanVigilanciaDS);

        }

        [UserSystem]
        public ActionResult CalendarIndexFinanciera(string XID_PLAN_VIGILANCIA_DS = "", string XID_DIRECCION_COORDINACION = "", List<string> XGIRO = null, List<string> ID_PERSONA_JURIDICA = null, string XID_ANO = "", int ID_MES = 0, string DESCRIPCION_ANO = "")
        {
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            string XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
            string XID_PERSONA_JURIDICA = String.Empty;

            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
            /*
            if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones)
            {*/
                List<int> l_Id_Persona_Juridica = new List<int>();
                List<int> l_Id_Aerodromo = new List<int>();
                List<int> l_Id_Helipuerto = new List<int>();

                foreach (string obj in ID_PERSONA_JURIDICA)
                {
                    l_Id_Persona_Juridica.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[0], VariablesWeb.AuthKey)));
                    l_Id_Aerodromo.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[1], VariablesWeb.AuthKey)));
                    l_Id_Helipuerto.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[2], VariablesWeb.AuthKey)));
                }


                List<int> l_Id_Giro = new List<int>();
                List<int> l_Id_Habilitacion = new List<int>();
                foreach (string objg in XGIRO)
                {
                    l_Id_Giro.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objg.Split('^')[1], VariablesWeb.AuthKey)));
                    l_Id_Habilitacion.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objg.Split('^')[2], VariablesWeb.AuthKey)));
                }

                o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
                o_Actividad.XID_GIRO = String.Join(",", XGIRO.ToArray());
                o_Actividad.ID_MES = ID_MES;
                o_Actividad.XID_ANO = XID_ANO;
                o_Actividad.DESC_ANO = DESCRIPCION_ANO;
                o_Actividad.XID_PERSONA_JURIDICA = String.Join(",", l_Id_Persona_Juridica.ToArray());
                o_Actividad.XID_AERODROMO = String.Join(",", l_Id_Aerodromo.ToArray());
                o_Actividad.XID_HELIPUERTO = String.Join(",", l_Id_Helipuerto.ToArray());
                o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
                o_Actividad.FLG_COORDINACION_TECNICA = Id_Coordinacion_Tecnica;
                o_Actividad.XDES_RAZON_SOCIAL = String.Join(",", ID_PERSONA_JURIDICA.ToArray());

                o_Actividad.XID_GIROS = String.Join(",", l_Id_Giro.ToArray());
                o_Actividad.XID_HABILITACIONES = String.Join(",", l_Id_Habilitacion.ToArray());

                ViewBag.ListTipoActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_tipo_actividad_x_coord(XID_COORDINACION_TECNICA);
                ViewBag.ListEstadoActividad = new T_MAE_ESTADO_ACTIVIDAD_DS_LN().prd_select_est_actividad_ds();
            /*}
            else
            {
                List<int> l_Id_Persona_Juridica = new List<int>();
                List<int> l_Id_Aerodromo = new List<int>();
                List<int> l_Id_Helipuerto = new List<int>();

                foreach (string obj in ID_PERSONA_JURIDICA)
                {
                    l_Id_Persona_Juridica.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[0], VariablesWeb.AuthKey)));
                    l_Id_Aerodromo.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[1], VariablesWeb.AuthKey)));
                    l_Id_Helipuerto.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[2], VariablesWeb.AuthKey)));
                }


                o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
                o_Actividad.XID_GIRO = String.Join(",", XGIRO.ToArray());
                o_Actividad.ID_MES = ID_MES;
                o_Actividad.XID_ANO = XID_ANO;
                o_Actividad.DESC_ANO = DESCRIPCION_ANO;
                o_Actividad.XID_PERSONA_JURIDICA = String.Join(",", l_Id_Persona_Juridica.ToArray());
                o_Actividad.XID_AERODROMO = String.Join(",", l_Id_Aerodromo.ToArray());
                o_Actividad.XID_HELIPUERTO = String.Join(",", l_Id_Helipuerto.ToArray());
                o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;

                o_Actividad.FLG_COORDINACION_TECNICA = Id_Coordinacion_Tecnica;
                o_Actividad.XDES_RAZON_SOCIAL = String.Join(",", ID_PERSONA_JURIDICA.ToArray());

                ViewBag.ListTipoActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_tipo_actividad_x_coord(XID_COORDINACION_TECNICA);
                ViewBag.ListEstadoActividad = new T_MAE_ESTADO_ACTIVIDAD_DS_LN().prd_select_est_actividad_ds();
            }*/

            return PartialView(o_Actividad);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ValidarLista(int In_Id_Tipo_Inspeccion = 0, int In_Id_Mes = 0)
        {
            bool flag = true;
            string message = "";
            string resultado = "0";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            int id_cordinacion_tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            try
            {

                if (DataUtil.ObjectToIntTryParse(In_Id_Tipo_Inspeccion) != 0 || DataUtil.ObjectToIntTryParse(In_Id_Mes) != 0)
                {
                    resultado = new T_GENM_INSPECCION_LN().prd_valida_lista(In_Id_Tipo_Inspeccion, In_Id_Mes, id_cordinacion_tecnica);
                }

            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = flag,
                message = message,
                resultado = resultado
            }, JsonRequestBehavior.AllowGet);
        }


    }
}
