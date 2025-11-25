using Entidades;
using Entidades.Base;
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
using System.Xml.Linq;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class InfraccionAereoController : Controller
    {
        //
        // GET: /InfraccionAereo/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_GENM_INFRACCION o_T_GENM_INFRACCION = new T_GENM_INFRACCION();

            o_T_GENM_INFRACCION.l_MAE_TIPO_INFRACTOR = new T_MAE_TIPO_INFRACTOR_LN().prd_sel_pag_tipo_infractor("", 1, 100);

            string str_fecha = "01/01/2000";// +DateTime.Now.Year.ToString();

            o_T_GENM_INFRACCION.FEC_HECHO_INI = Convert.ToDateTime(str_fecha);
            o_T_GENM_INFRACCION.FEC_HECHO_FIN = DateTime.Now;

            return View(o_T_GENM_INFRACCION);
        }

        [UserSystemAttribute]
        public ActionResult Infraccion(string Index = "")
        {
            T_GENM_INFRACCION o_GENM_INFRACCION = null;

            if(DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_GENM_INFRACCION = new T_GENM_INFRACCION();
                o_GENM_INFRACCION.XID_INFRACCION = Index;
                o_GENM_INFRACCION = new T_GENM_INFRACCION_LN().prd_nueva_Infraccion();

                ViewBag.ListaProvincia = new List<T_GENM_PROVINCIA>();
                ViewBag.ListaDistrito = new List<T_GENM_DISTRITO>();
                ViewBag.ListarAerodromo = new List<T_MAE_AERODROMO>();

                o_GENM_INFRACCION.FEC_ORIGEN_SOM = DateTime.Now;
                o_GENM_INFRACCION.FEC_HECHO = DateTime.Now;
                o_GENM_INFRACCION.l_T_Mae_Tipo_Infraccion = new T_MAE_TIPO_INFRACCION_LN().prd_sel_pag_tipo_infraccion("", 1, 100);
            }
            else
            {
                o_GENM_INFRACCION = new T_GENM_INFRACCION();
                o_GENM_INFRACCION.XID_INFRACCION = Index;
                o_GENM_INFRACCION = new T_GENM_INFRACCION_LN().prd_select_Infraccion(Index);

                /*INICIO CATEGORIA DEL INFRACTOR*/
                int ID_TIPO_INFRACTOR = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_INFRACCION.XID_TIPO_INFRACTOR.Trim(), VariablesWeb.AuthKey));

                List<BEAutocomplete> l_CATEGORIA = null;

                if (ID_TIPO_INFRACTOR == 1)
                {
                    l_CATEGORIA = new T_GENM_INFRACCION_LN().PRD_LISTA_GIRO_X_PJ(o_GENM_INFRACCION.XID_PERSONA_JURIDICA);
                }
                else if (ID_TIPO_INFRACTOR == 2)
                {
                    l_CATEGORIA = new T_GENM_INFRACCION_LN().PRD_LISTA_LICENCIA_X_PA(o_GENM_INFRACCION.XID_PERSONAL_AERONAUTICO);
                }
                else
                {
                    l_CATEGORIA = new List<BEAutocomplete>();
                }

                /*FIN CATEGORIA DEL INFRACTOR*/

                ViewBag.ListaProvincia = new T_GENM_PROVINCIA_LN().prd_select_provicnia(o_GENM_INFRACCION.XDEPARTAMENTO);
                ViewBag.ListaDistrito = new T_GENM_DISTRITO_LN().prd_select_distrito(o_GENM_INFRACCION.XPROVINCIA);
                ViewBag.ListarAerodromo = new T_GENM_INFRACCION_LN().prd_select_aerodromo(o_GENM_INFRACCION.XDEPARTAMENTO);
                o_GENM_INFRACCION.l_T_Mae_Tipo_Infraccion = new T_MAE_TIPO_INFRACCION_LN().prd_sel_pag_tipo_infraccion("", 1, 100);
                ViewBag.l_CATEGORIA = l_CATEGORIA;
            }
            LlenarMaestras();
            return PartialView("_Infraccion", o_GENM_INFRACCION);
        }

        private void LlenarMaestras()
        {
            List<T_MAE_ANO> l_TMAE_ANO = new T_MAE_ANO_LN().prd_pagina_Ano("");

            ViewBag.ListaTipoDocTramite = new T_MAE_TIPO_DOC_TRAMITE_LN().prd_sel_pag_Tipo_Doc_Tramite("", 1, 100);
            ViewBag.ListaAnoTramite = l_TMAE_ANO.OrderByDescending(p => Convert.ToInt32(p.DESCRIPCION)).ToList();
            ViewBag.ListaTipoInfractor = new T_MAE_TIPO_INFRACTOR_LN().prd_sel_pag_tipo_infractor("", 1, 100);
            ViewBag.ListaDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_pagina_departamento("", 1, 100);
            ViewBag.ListaTipoSolicitante = new T_MAE_TIPO_SOLICITANTE_LN().prd_sel_pag_TIpo_Solicitante("",1,100);
            ViewBag.ListaTipoDocTramiteSom = new T_MAE_TIPO_DOC_TRAMITE_LN().prd_sel_pag_Tipo_Doc_Tramite("", 1, 100);
            ViewBag.ListaAnoDocTramitesom = l_TMAE_ANO.OrderByDescending(p => Convert.ToInt32(p.DESCRIPCION)).ToList();
            ViewBag.ListaTipoTramite = new T_MAE_TIPO_DOC_TRAMITE_LN().prd_select_tipo_tramite();
           
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult ListarProvincia(string XDEPARTAMENTO)
        {
            List<T_GENM_PROVINCIA> l_GENM_PROVINCIA = new T_GENM_PROVINCIA_LN().prd_select_provicnia(XDEPARTAMENTO);

            return Json(l_GENM_PROVINCIA, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult ListarAerodromo(string XDEPARTAMENTO)
        {
            List<T_MAE_AERODROMO> l_MAE_AERODROMO = new T_GENM_INFRACCION_LN().prd_select_aerodromo(XDEPARTAMENTO);

            return Json(l_MAE_AERODROMO, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult ListarDistrito(string XPROVINCIA)
        {
            List<T_GENM_DISTRITO> l_GENM_DISTRITO = new T_GENM_DISTRITO_LN().prd_select_distrito(XPROVINCIA);

            return Json(l_GENM_DISTRITO, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public ActionResult AprobarInfraccion(string Index = "")
        {
            T_GENM_INFRACCION o_GENM_INFRACCION = null;
            if(DataUtil.NullString(Index).Trim().Length>0)
            {
                o_GENM_INFRACCION = new T_GENM_INFRACCION_LN().prd_detalle_infraccion(Index);

                string Categoria = "";

                if (o_GENM_INFRACCION.ID_TIPO_INFRACTOR == 1) //empresa
                {
                    ViewBag.NomRepresentante = new T_GENM_INFRACCION_LN().fn_get_representante_legal(o_GENM_INFRACCION.XID_PERSONA_JURIDICA);
                    Categoria = new T_GENM_INFRACCION_LN().fn_get_categoria_empresa(Index,o_GENM_INFRACCION.XID_PERSONA_JURIDICA);
                    ViewBag.NombreCategoria = DataUtil.NullString(Categoria);
                }
                if (o_GENM_INFRACCION.ID_TIPO_INFRACTOR == 2) //personal Aeronautico
                {
                    ViewBag.NomRepresentante = "";
                    Categoria = new T_GENM_INFRACCION_LN().fn_get_categoria_personal(Index,o_GENM_INFRACCION.XID_PERSONAL_AERONAUTICO);
                    ViewBag.NombreCategoria = DataUtil.NullString(Categoria);
                }
                

                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta_fotos = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaFotosPersonalAeronautico"];

                string file_foto = "";

                //ANALISIS DE FOTO
                if (o_GENM_INFRACCION.ARCHIVO_FOTO.Length > 0)
                {
                    string ruta_foto = @"\\" + server + @"\" + carpeta_fotos + @"\" + o_GENM_INFRACCION.ARCHIVO_FOTO;

                    if (System.IO.File.Exists(ruta_foto))
                    {
                        byte[] bytes_fotos = System.IO.File.ReadAllBytes(ruta_foto);
                        file_foto = "data:image/jpeg;base64," + Convert.ToBase64String(bytes_fotos);
                    }
                    else
                    {
                        file_foto = "../Content/images/default_avatar_male.jpg";
                    }

                }
                else
                {
                    file_foto = "../Content/images/default_avatar_male.jpg";
                }


                o_GENM_INFRACCION.FOTO = file_foto;

            }

            return PartialView("_AprobarInfraccion", o_GENM_INFRACCION);
        }

        [UserSystemAttribute]
        public ActionResult Dictamen(string Index = "")
        {
            T_MAE_COLOR_OJO o_MAE_COLOR_OJO = null;

            

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_COLOR_OJO = new T_MAE_COLOR_OJO();
                o_MAE_COLOR_OJO.XID_COLOR_OJO = Index;
                o_MAE_COLOR_OJO.FLG_ESTADO = true;
                o_MAE_COLOR_OJO.FLG_EDITAR = true;
            }
            else
            {
                o_MAE_COLOR_OJO = new T_MAE_COLOR_OJO();
                o_MAE_COLOR_OJO.XID_COLOR_OJO = Index;
                o_MAE_COLOR_OJO = new T_MAE_COLOR_OJO_LN().prd_det_color_ojo(o_MAE_COLOR_OJO);

            }

            return PartialView("_EstablecerDictamen", o_MAE_COLOR_OJO);
        }

        [UserSystemAttribute]
        public ActionResult GetInfractor(string infractor = "", bool cbx_infractor=true)
        {

            T_MAE_TIPO_INFRACTOR o_MAE_TIPO_INFRACTOR = new T_MAE_TIPO_INFRACTOR_LN().prd_buscar_personal_aeronautico();

            o_MAE_TIPO_INFRACTOR.XID_TIPO_INFRACTOR = infractor;

            string dato = CShrapEncryption.DecryptString(infractor, VariablesWeb.AuthKey);

            var Vista = "";

            if (dato.ToString().Equals("1") && cbx_infractor==false)
            {
                Vista = "_ConsultaEmpresa";
            }
            else if (dato.ToString().Equals("1") && cbx_infractor==true)
            {
                Vista = "_ConsultaEmpresaSunat";
            }

            if (dato.ToString().Equals("2") && cbx_infractor == false)
            {
                Vista = "_ConsultaPersonal";
            }
            else if (dato.ToString().Equals("2") && cbx_infractor == true)
            {
                Vista = "_ConsultaPersonaNatural";
            }

            return PartialView(Vista, o_MAE_TIPO_INFRACTOR);
        }

        [UserSystemAttribute]
        public JsonResult ListarTree()
        {
            List<T_MAE_UNIDAD_ORGANICA> listaOpcion = new T_MAE_UNIDAD_ORGANICA_LN().prd_lista_UnidadOrganica();
            listaOpcion = (from o in listaOpcion where o.FLG_ESTADO == true select o).ToList<T_MAE_UNIDAD_ORGANICA>();
            List<BETreeView> TreeviewNodes = new List<BETreeView>();

            foreach (T_MAE_UNIDAD_ORGANICA menu in
                (from o in listaOpcion where o.ID_UNIDAD_ORIGEN == 0 orderby o.ORDEN select o))
            {
                TreeviewNodes.Add(ConstruirNodos(menu, listaOpcion));
            }

            return Json(TreeviewNodes, JsonRequestBehavior.AllowGet);
        }


        [UserSystemAttribute]
        public BETreeView ConstruirNodos(T_MAE_UNIDAD_ORGANICA nodo, List<T_MAE_UNIDAD_ORGANICA> listaOpcion)
        {
            List<BETreeView> lista = new List<BETreeView>();
            List<T_MAE_UNIDAD_ORGANICA> listaOpciones = (from o in listaOpcion
                                                         where o.ID_UNIDAD_ORIGEN == nodo.ID_UNIDAD_ORGANICA
                                                         orderby Convert.ToInt32(o.ORDEN) ascending
                                                         select o).ToList<T_MAE_UNIDAD_ORGANICA>();

            BETreeView Nodos = new BETreeView();
            Nodos.id = nodo.XID_UNIDAD_ORGANICA.Trim();
            Nodos.expanded = true;
            Nodos.text = nodo.DESCRIPCION;
            Nodos.hasChildren = true;
            Nodos.selected = false;

            foreach (T_MAE_UNIDAD_ORGANICA n in listaOpciones)
            {
                lista.Add(ConstruirNodos(n, listaOpcion));
            }

            Nodos.items = lista;

            return Nodos;
        }

        [UserSystemAttribute]
        public ActionResult GetSolicitante(string solicitante = "")
        {

            T_MAE_TIPO_INFRACTOR o_MAE_TIPO_INFRACTOR = new T_MAE_TIPO_INFRACTOR_LN().prd_buscar_personal_aeronautico();

            o_MAE_TIPO_INFRACTOR.XID_TIPO_SOLICITANTE = solicitante;

            string dato = CShrapEncryption.DecryptString(solicitante, VariablesWeb.AuthKey);

            var Vista = "";

            if (dato.ToString().Equals("1"))
            {
                //Vista = "_ConsultaDependencia";
                Vista = "_ConsultaUnidad";
            }
            if (dato.ToString().Equals("2") )
            {
                Vista = "_ConsultaPersonaNaturalSolicitante";

            }

            if (dato.ToString().Equals("3") )
            {
                Vista = "_ConsultaEmpresaSolicitante";

            }

            /*else if (dato.ToString().Equals("3") && cbx_solicitante == true)
            {
                Vista = "_ConsultaEmpresaSunatSolicitante";
            }*/

            return PartialView(Vista, o_MAE_TIPO_INFRACTOR);
        }

        [UserSystem]
         public ActionResult ListarPersonaJuridica(string objRazonSocial = "", string objRuc = "", int page = 1, int pageSize = 10)
        {
            List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_pagina_persona_juridica(objRazonSocial, objRuc, page, pageSize);
            
            pageSize = l_GENM_PERSONA_JURIDICA.Count == 0 ? 0 : l_GENM_PERSONA_JURIDICA[0].TotalVirtual;
            
            return Json(new { TOTAL = pageSize, DATA = l_GENM_PERSONA_JURIDICA }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult ListarDependencia(string objDescripcion = "", int page = 1, int pageSize = 10)
        {
            List<T_MAE_UNIDAD_ORGANICA> l_MAE_TIPO_SOLICITANTE = new T_MAE_UNIDAD_ORGANICA_LN().prd_sel_pag_dependencia(objDescripcion, page, pageSize);

            pageSize = l_MAE_TIPO_SOLICITANTE.Count == 0 ? 0 : l_MAE_TIPO_SOLICITANTE[0].TotalVirtual;

            return Json(new { TOTAL = pageSize, DATA = l_MAE_TIPO_SOLICITANTE }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarInfraccion(string In_Id_TipoInfractor, string In_Id_Infractor, string In_Id_Categoria, string flg_aprobado, string str_fec_ini, string str_fec_fin, string num_doc_tramite, int page = 0, int pageSize = 10)
        {
            List<T_GENM_INFRACCION> l_GENM_INFRACCION = new T_GENM_INFRACCION_LN().prd_sel_pag_Infraccion(In_Id_TipoInfractor, In_Id_Infractor, In_Id_Categoria, flg_aprobado, str_fec_ini, str_fec_fin, num_doc_tramite , page, pageSize);

            pageSize = l_GENM_INFRACCION.Count == 0 ? 0 : l_GENM_INFRACCION[0].TotalVirtual;

            return Json(new { l_GENM_INFRACCION = l_GENM_INFRACCION, pageSize = pageSize });
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult EvaluaInfractor(string XID_TIPO_INFRACTOR)
        {
            string infractor = CShrapEncryption.DecryptString(XID_TIPO_INFRACTOR, VariablesWeb.AuthKey);

            return Json(infractor, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult EvaluaSolicitante(string XID_TIPO_SOLICITANTE)
        {
            string solicitante = CShrapEncryption.DecryptString(XID_TIPO_SOLICITANTE, VariablesWeb.AuthKey);

            return Json(solicitante, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult EvaluaRepresentante(string XID_INFRACTOR)
        {
            string reprenetante = new T_GENM_INFRACCION_LN().fn_get_representante_legal(XID_INFRACTOR);

            return Json(reprenetante, JsonRequestBehavior.AllowGet);
        }
        /*
        [UserSystem]
        [AjaxOnly]
        public ActionResult EvaluaCategoriaEmpresa(string XID_INFRACTOR)
        {
            string categoria = new T_GENM_INFRACCION_LN().fn_get_categoria_empresa(XID_INFRACTOR);

            return Json(categoria, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult EvaluaCategoriaPersonal(string XID_PERSONAL)
        {
            string categoria = new T_GENM_INFRACCION_LN().fn_get_categoria_personal(XID_PERSONAL);

            return Json(categoria, JsonRequestBehavior.AllowGet);
        }
        */
        [UserSystem]
        [AjaxOnly]
        public ActionResult AprobarRegistro (string xid_infraccion)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            T_GENM_INFRACCION o_TGENM_INFRACCION = new T_GENM_INFRACCION();

            try{

                if (DataUtil.NullString(xid_infraccion).Trim().Length>0)
                {
                    o_TGENM_INFRACCION.XID_INFRACCION = xid_infraccion;
                    o_TGENM_INFRACCION.FEC_APROB = DateTime.Now;
                    o_TGENM_INFRACCION.ID_USUARIO_APROB = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GENM_INFRACCION_LN().prd_aprueba_infraccion(o_TGENM_INFRACCION);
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

        public bool ValidaSaveInfraccion(T_GENM_INFRACCION objinfraccion)
        {
            ModelState.Clear();

            string tipo_infraccion = objinfraccion.XID_TIPO_INFRACCION;

            string t_tramite = objinfraccion.XID_TIPO_DOC_TRAMITE;
            string n_tramite = objinfraccion.NUM_DOC_TRAMITE;
            string anio_tram = objinfraccion.XANO;
            string t_infractor = objinfraccion.XID_TIPO_INFRACTOR;
            bool flg_infractor = objinfraccion.FLG_INFRACTOR;
            string doc_infractor = objinfraccion.DOC_INFRACTOR;
            string id_per_juridica=objinfraccion.XID_PERSONA_JURIDICA;
            string id_per_aeronautico = objinfraccion.XID_PERSONAL_AERONAUTICO;
            string id_per_natural=objinfraccion.XID_PERSONA_NATURAL;
            string desc_infrac=objinfraccion.DESC_INFRACCION;
            string ubigeo=objinfraccion.UBIGEO;
            string aerodromo=objinfraccion.XAERODROMO;
            string fec_hecho=objinfraccion.FEC_HECHO.ToString();
            string id_tipo_sol=objinfraccion.XID_TIPO_SOLICITANTE;
            string id_per_jur_sol=objinfraccion.XID_PERSONAL_JURIDICA_SOL;
            string id_persona_nat_sol=objinfraccion.XID_PERSONAL_NATURAL_SOL;
            string id_unidad_organica=objinfraccion.XID_UNIDAD_ORGANICA;
            string nom_solicitante = objinfraccion.NOMBRE_SOLICITANTE;

            string id_tip_doc_som=objinfraccion.XID_TIPO_DOC_ORIGEN_SOME;
            string n_doc_origen_som=objinfraccion.NUM_DOC_ORIGEN_SOME;
            string anio_doc_som=objinfraccion.XID_ANO_ORIGEN_SOM;
            string segment=objinfraccion.SEGMENT_DOC_OIGEN_SOME;
            string fec_some = objinfraccion.FEC_ORIGEN_SOM.ToString();

            //EVALUAMOS LOS MENSAJES DE SALIDA

            if(t_tramite == null)
            {
                ModelState.AddModelError("XID_TIPO_DOC_TRAMITE", "Debe Seleccionar un tipo de Tramite");
            }
            if (n_tramite == null)
            {
                ModelState.AddModelError("NUMERO_DOCUMENTO","Debe ingresar un numero de tramite");
            }
            if(anio_tram == null)
            {
                ModelState.AddModelError("XANO","Debe seleccionar el año del tramite");
            }
            if(t_infractor == null)
            {
                ModelState.AddModelError("XID_TIPO_INFRACTOR","Debe Seleccionar un tipo de Infractor");
            }
            if (doc_infractor == null)
            {
                ModelState.AddModelError("TXT_DOCUMENTO_INFRACTOR", "Debe Seleccionar un Infractor");
            }

            if (tipo_infraccion == null)
            {
                ModelState.AddModelError("XID_TIPO_INFRACCION_listbox", "Debe Seleccionar un tipo de Infraccion");
            }

            if (desc_infrac == null)
            {
                ModelState.AddModelError("txa_descInfracccion", "Debe Ingresar una descripcion para la infraccion");
            }
            if (ubigeo == null)
            {
                ModelState.AddModelError("XDISTRITO", "Debe seleccionar el lugar del Hecho");
            }
            if (fec_hecho == null)
            {
                ModelState.AddModelError("FEC_HECHO", "Debe Seleccionar la fecha del Hecho");
            }
            if (id_tipo_sol == null)
            {
                ModelState.AddModelError("XID_TIPO_SOLICITANTE", "Debe Seleccionar el tipo de solicitante");
            }
            if (nom_solicitante == null)
            {
                ModelState.AddModelError("TXT_NOMBRE_SOLICITANTE", "Debe ingresar un solicitante");
            }
            if (id_tip_doc_som == null)
            {
                ModelState.AddModelError("XID_DOC_ORIGEN", "Debe Seleccionar el tipo de documento para el Sometimiento");
            }
            if (n_doc_origen_som == null)
            {
                ModelState.AddModelError("TXT_NRO_DOC_SOMETIMIENTO", "Debe ingresar el numero de documento para el Sometimiento");
            }
            if (anio_doc_som == null)
            {
                ModelState.AddModelError("XID_ANO_ORIGEN", "Debe Seleccionar el año de la documentacion del sometimiento");
            }
            if (segment == null)
            {
                ModelState.AddModelError("TXT_SEGMENT_DOCUMENTO", "Debe ingresar la referencia de la Documentacion");
            }
            if (fec_some == null)
            {
                ModelState.AddModelError("FEC_SOMETIMIENTO", "Debe Ingresar la fecha del origen de sometimiento");
            }
            

            return ModelState.IsValid;
        }


        public JsonResult SaveInfraccion(T_GENM_INFRACCION objinfraccion)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

                try
                {

                    if (objinfraccion != null)
                    {
                        objinfraccion.FEC_REG = DateTime.Now;
                        objinfraccion.FEC_ACT = DateTime.Now;

                        objinfraccion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objinfraccion.FEC_ACT = Variables.FechaHoy;
                        result = new T_GENM_INFRACCION_LN().prd_atualiza_infraccion(objinfraccion);


                        if(!Convert.ToBoolean(result["flag"]))
                        {
                            lista.Add("*", result["message"].ToString());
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

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetInfractor(string Id_Tipo_Infractor, string flg_aprobado)
        {
            try
            {
                List<T_MAE_INFRACTOR> l_T_MAE_INFRACTOR = new List<T_MAE_INFRACTOR>();

                return Json(new
                {

                    rpta = true,
                    l_T_MAE_INFRACTOR = new T_MAE_INFRACTOR_LN().prd_select_infractor(Id_Tipo_Infractor, flg_aprobado)
                });
            }
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    data = e.Message,
                }, JsonRequestBehavior.AllowGet);
            }
        }


        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetCategoria(string Id_Tipo_Infractor, string flg_aprobado, string id_Infractor)
        {
            try
            {
                List<T_MAE_TIPO_INFRACCION> l_T_MAE_TIPO_INFRACCION = new List<T_MAE_TIPO_INFRACCION>();

                return Json(new
                {

                    rpta = true,
                    l_T_MAE_TIPO_INFRACCION = new T_MAE_TIPO_INFRACCION_LN().prd_select_infraccion_categoria(Id_Tipo_Infractor, flg_aprobado, id_Infractor)
                });
            }
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    data = e.Message,
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserSystemAttribute]
        public ActionResult InfraccionMultiple(string Index = "")
        {
            T_GENM_INFRACCION o_GENM_INFRACCION = null;

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_GENM_INFRACCION = new T_GENM_INFRACCION();
                o_GENM_INFRACCION.XID_INFRACCION = Index;
                o_GENM_INFRACCION = new T_GENM_INFRACCION_LN().prd_nueva_Infraccion();

                ViewBag.ListaProvincia = new List<T_GENM_PROVINCIA>();
                ViewBag.ListaDistrito = new List<T_GENM_DISTRITO>();
                ViewBag.ListarAerodromo = new List<T_MAE_AERODROMO>();

                o_GENM_INFRACCION.FEC_ORIGEN_SOM = DateTime.Now;
                o_GENM_INFRACCION.FEC_HECHO = DateTime.Now;
                o_GENM_INFRACCION.l_T_Mae_Tipo_Infraccion = new T_MAE_TIPO_INFRACCION_LN().prd_sel_pag_tipo_infraccion("", 1, 100);
            }
            else
            {
                o_GENM_INFRACCION = new T_GENM_INFRACCION();
                o_GENM_INFRACCION.XID_INFRACCION = Index;
                o_GENM_INFRACCION = new T_GENM_INFRACCION_LN().prd_select_Infraccion(Index);
                ViewBag.ListaProvincia = new T_GENM_PROVINCIA_LN().prd_select_provicnia(o_GENM_INFRACCION.XDEPARTAMENTO);
                ViewBag.ListaDistrito = new T_GENM_DISTRITO_LN().prd_select_distrito(o_GENM_INFRACCION.XPROVINCIA);
                ViewBag.ListarAerodromo = new T_GENM_INFRACCION_LN().prd_select_aerodromo(o_GENM_INFRACCION.XDEPARTAMENTO);
                o_GENM_INFRACCION.l_T_Mae_Tipo_Infraccion = new T_MAE_TIPO_INFRACCION_LN().prd_sel_pag_tipo_infraccion("", 1, 100);
            }
            LlenarMaestras();
            return View("InfraccionMultiple", o_GENM_INFRACCION);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult EvaluaDocSometimiento(string XID_DOC_ORIGEN)
        {
            string _tipoDoc = CShrapEncryption.DecryptString(XID_DOC_ORIGEN, VariablesWeb.AuthKey);
            bool rpta;
            if (DataUtil.ObjectToInt32(_tipoDoc) == (int)EnumTipoDocJIAC.Carta  || DataUtil.ObjectToInt32(_tipoDoc) == (int)EnumTipoDocJIAC.CuadernoCargo) rpta = true;
            else rpta = false;

            return Json(rpta, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveInfraccionMuliple(T_GENM_INFRACCION objinfraccion, List<T_GEND_INFRACTOR_JIAC> l_Infractores)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

                try
                {

                    if (objinfraccion != null && l_Infractores != null)
                    {
                        List<T_GEND_INFRACTOR_JIAC> LGEND_INFRACTOR_JIAC = new List<T_GEND_INFRACTOR_JIAC>();

                        objinfraccion.FEC_REG = DateTime.Now;
                        objinfraccion.FEC_ACT = DateTime.Now;

                        if (DataUtil.NullString(objinfraccion.XID_INFRACCION).Trim().Equals(string.Empty))
                        {
                            objinfraccion.FEC_REG = Variables.FechaHoy;
                            objinfraccion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            objinfraccion.FLG_ESTADO = true;

                            foreach (T_GEND_INFRACTOR_JIAC objInfractor in l_Infractores)
                            {
                                T_GEND_INFRACTOR_JIAC objInfractor_Jiac = new T_GEND_INFRACTOR_JIAC();

                                objInfractor_Jiac.ID_TIPO_INFRACTOR = Convert.ToInt32(CShrapEncryption.DecryptString(objInfractor.XID_TIPO_INFRACTOR, VariablesWeb.AuthKey));
                                objInfractor_Jiac.ID_INFRACTOR = Convert.ToInt32(CShrapEncryption.DecryptString(objInfractor.XID_INFRACTOR, VariablesWeb.AuthKey));
                                objInfractor_Jiac.ID_CATEGORIA_INFRACTOR = Convert.ToInt32(CShrapEncryption.DecryptString(objInfractor.XID_CATEGORIA_INFRACTOR, VariablesWeb.AuthKey));
                                LGEND_INFRACTOR_JIAC.Add(objInfractor_Jiac);
                            }

                            var xEleInfractor = new XElement("ROW",
                               from emp in LGEND_INFRACTOR_JIAC
                               select new XElement("T_GEND_INFRACTOR_JIAC",
                                   new XElement("ID_TIPO_INFRACTOR", emp.ID_TIPO_INFRACTOR),
                                   new XElement("ID_INFRACTOR", emp.ID_INFRACTOR),
                                   new XElement("ID_CATEGORIA_INFRACTOR", emp.ID_CATEGORIA_INFRACTOR)
                                 ));

                            result = new T_GENM_INFRACCION_LN().prd_inserta_infraccionMulti(objinfraccion, xEleInfractor);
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
        [AjaxOnly]
        public ActionResult AprobarInfracciones(List<T_GENM_INFRACCION> LBandeja)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                if (LBandeja!=null)
                {
                    List<T_GENM_INFRACCION> L_TGENM_INFRACCION = new List<T_GENM_INFRACCION>();

                    foreach (T_GENM_INFRACCION objReporteInfracion in LBandeja)
                    {
                        T_GENM_INFRACCION objInfraccion = new T_GENM_INFRACCION();
                        objInfraccion.ID_INFRACCION = Convert.ToInt32(CShrapEncryption.DecryptString(objReporteInfracion.XID_INFRACCION, VariablesWeb.AuthKey));
                        L_TGENM_INFRACCION.Add(objInfraccion);
                    }

                    var XEleInfraccion = new XElement("ROW",
                        from emp in L_TGENM_INFRACCION
                        select new XElement("T_GENM_INFRACCION",
                            new XElement("ID_INFRACCION", emp.ID_INFRACCION)
                            ));

                    result = new T_GENM_INFRACCION_LN().prd_aprueba_Linfraccion(XEleInfraccion);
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

        //ELMINAR INFRACCION
        [UserSystem]
        [AjaxOnly]
        public ActionResult DeleteInfraccion(string XID_INFRACCION)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                result = new T_GENM_INFRACCION_LN().prd_Delete_infraccion(XID_INFRACCION);

                if(!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = lista,
                        url = Url.Action("Index")
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message.ToString());
                return Json(new
                {
                    rpta = false,
                    errores = lista,
                    url = Url.Action("Index")
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            },JsonRequestBehavior.AllowGet);
        }


        [UserSystem]
        [AjaxOnly]
        public ActionResult ListarCategoria(string value, string XID_TIPO_INFRACTOR)
        {

            int ID_TIPO_INFRACTOR = Convert.ToInt32(CShrapEncryption.DecryptString(XID_TIPO_INFRACTOR.Trim(), VariablesWeb.AuthKey));
            
            List<BEAutocomplete> l_CATEGORIA = null;

            if (ID_TIPO_INFRACTOR == 1)
            {
                l_CATEGORIA = new T_GENM_INFRACCION_LN().PRD_LISTA_GIRO_X_PJ(value);
            }
            else if (ID_TIPO_INFRACTOR == 2)
            {
                l_CATEGORIA = new T_GENM_INFRACCION_LN().PRD_LISTA_LICENCIA_X_PA(value);
            }
            else
            {
                l_CATEGORIA = new List<BEAutocomplete>();
            }


            return Json(l_CATEGORIA, JsonRequestBehavior.AllowGet);
        }

    }
}


