using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class AerodromoController : baseController
    {
        //
        // GET: /Aerodromo/
        public int Id_Pais = (int)UtilFactoria.EnumPaises.Peru;

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_AERODROMO o_T_MAE_AERODROMO = new T_MAE_AERODROMO();

            ViewData["XPERU_"] = CShrapEncryption.EncryptString(Id_Pais.ToString(), VariablesWeb.AuthKey).ToString();

            LlenarCombos();
            ViewBag.ListaProvincia = new List<T_GENM_PROVINCIA>();
            ViewBag.ListaDistrito = new List<T_GENM_DISTRITO>();
            return View(o_T_MAE_AERODROMO);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarAerodromo(string objDescripcion, string objOaci, string objIata, string objDepartamento, string objProvincia, string objDistrito, string objPais, int page = 0, int pageSize = 10)
        {
            List<T_MAE_AERODROMO> l_MAE_AERODROMO = new T_MAE_AERODROMO_LN().prd_sel_pag_aerodromo(objDescripcion, objOaci, objIata, objDepartamento, objProvincia, objDistrito, objPais, page, pageSize);

            pageSize = l_MAE_AERODROMO.Count == 0 ? 0 : l_MAE_AERODROMO[0].TotalVirtual;

            return Json(new { l_MAE_AERODROMO = l_MAE_AERODROMO, pageSize = pageSize });
        }

        private void LlenarCombos()
        {            
            ViewBag.ListaPais = new T_GENM_PAIS_LN().prd_select_pais();
            ViewBag.ListaDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_select_departamento();  
          
            //Tipo de Aerodromo
            List<int> TipoAerodromo = new List<int>();
            TipoAerodromo.Add((int)EnumTIpoAerodromo.AERODROMO);
            TipoAerodromo.Add((int)EnumTIpoAerodromo.AEROPUERTO);
            TipoAerodromo.Add((int)EnumTIpoAerodromo.AEROPUERTO_INT);

            ViewBag.ListaTipoAerodromo = new T_MAE_TIPO_AERODROMO_AUT_LN().PRD_PAG_TIPO_AERODROMO_AUT("", 1, 999).Where(p=>TipoAerodromo.Contains(p.ID_TIPO_AERODROMO));

        }

        [UserSystemAttribute]
        public ActionResult Aerodromo(string Index = "")
        {
            T_MAE_AERODROMO o_MAE_AERODROMO = null;

            LlenarCombos();
            
            ViewData["XPAIS_"] = CShrapEncryption.EncryptString(Id_Pais.ToString(), VariablesWeb.AuthKey).ToString();
            List<T_GENM_CIUDAD> l_T_Genm_Ciudad = new List<T_GENM_CIUDAD>();

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                ViewBag.ListaProvincia = new List<T_GENM_PROVINCIA>();
                ViewBag.ListaDistrito = new List<T_GENM_DISTRITO>();

                o_MAE_AERODROMO = new T_MAE_AERODROMO();
                o_MAE_AERODROMO.XAERODROMO = Index;
            }
            else
            {
                o_MAE_AERODROMO = new T_MAE_AERODROMO();
                o_MAE_AERODROMO.XAERODROMO = Index;
                o_MAE_AERODROMO = new T_MAE_AERODROMO_LN().prd_sel_det_aerodromo(o_MAE_AERODROMO);

                ViewBag.ListaProvincia = new T_GENM_PROVINCIA_LN().prd_select_provicnia(o_MAE_AERODROMO.XDEPARTAMENTO);
                ViewBag.ListaDistrito = new T_GENM_DISTRITO_LN().prd_select_distrito(o_MAE_AERODROMO.XPROVINCIA);
                l_T_Genm_Ciudad = new T_GENM_CIUDAD_LN().prd_select_cb_ciudad(o_MAE_AERODROMO.XPAIS);

            }
            ViewBag.ListaCiudad = l_T_Genm_Ciudad;

            return PartialView("_Aerodromo", o_MAE_AERODROMO);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveAerodromo(T_MAE_AERODROMO objAerodromo)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {


                objAerodromo.FEC_REG = DateTime.Now;
                objAerodromo.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objAerodromo.XAERODROMO).Trim().Equals(string.Empty))
                {
                    objAerodromo.FEC_REG = Variables.FechaHoy;
                    objAerodromo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_MAE_AERODROMO_LN().prd_inserta_aerodromo(objAerodromo);
                }
                else
                {
                    objAerodromo.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objAerodromo.FEC_ACT = Variables.FechaHoy;

                    result = new T_MAE_AERODROMO_LN().prd_actualiza_aerodromo(objAerodromo);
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
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult datoProvincia(string XDEPARTAMENTO)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_PROVINCIA> l_GENM_PROVINCIA = new List<T_GENM_PROVINCIA>();
                        
            try
            {
                l_GENM_PROVINCIA = new T_GENM_PROVINCIA_LN().prd_select_provicnia(XDEPARTAMENTO);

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
                l_GENM_PROVINCIA = l_GENM_PROVINCIA
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult datoDistrito(string XPROVINCIA)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_DISTRITO> l_GENM_DISTRITO = new List<T_GENM_DISTRITO>();

            try
            {
                l_GENM_DISTRITO = new T_GENM_DISTRITO_LN().prd_select_distrito(XPROVINCIA);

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
                l_GENM_DISTRITO = l_GENM_DISTRITO
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult datoCiudad(string XPAIS)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_CIUDAD> l_T_Genm_Ciudad = new List<T_GENM_CIUDAD>();

            try
            {
                l_T_Genm_Ciudad = new T_GENM_CIUDAD_LN().prd_select_cb_ciudad(XPAIS);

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
                l_T_Genm_Ciudad = l_T_Genm_Ciudad
            }, JsonRequestBehavior.AllowGet);

        }


        /************************************/
        //información de Aerodrómos V2.0
        /************************************/

        [UserSystemAttribute]
        public ActionResult IndexAerodromo()
        {
            T_MAE_AERODROMO obj_Aerodromo = new T_MAE_AERODROMO();

            List<T_MAE_TIPO_AERODROMO_AUT> l_Aerodromo = new List<T_MAE_TIPO_AERODROMO_AUT>();

            l_Aerodromo.Add(new T_MAE_TIPO_AERODROMO_AUT(){
                XID_TIPO_AERODROMO = CShrapEncryption.EncryptString(((int)EnumTIpoAerodromo.AERODROMO).ToString(), VariablesWeb.AuthKey),
                DESCRIPCION = "AERÓDROMO"
            });
            //l_Aerodromo.Add(new T_MAE_TIPO_AERODROMO_AUT(){
            //    XID_TIPO_AERODROMO = CShrapEncryption.EncryptString(((int)EnumTIpoAerodromo.HELIPUERTO).ToString(), VariablesWeb.AuthKey),
            //    DESCRIPCION = "HELIPUERTO"
            //});
            l_Aerodromo.Add(new T_MAE_TIPO_AERODROMO_AUT(){
                XID_TIPO_AERODROMO = CShrapEncryption.EncryptString(((int)EnumTIpoAerodromo.AEROPUERTO).ToString(), VariablesWeb.AuthKey),
                DESCRIPCION = "AEROPUERTO INTERNACIONAL"
            });

            ViewBag.ListaTipoAerodromo = l_Aerodromo;

            obj_Aerodromo.FLG_ESTADO = true;

            return View(obj_Aerodromo);
        }

        [UserSystemAttribute]
        public JsonResult ListarAerodromoMapa(T_MAE_AERODROMO T_MAE_AERODROMO , int page = 0, int pageSize = 10)
        {
            List<T_MAE_AERODROMO> l_MAE_AERODROMO = new List<T_MAE_AERODROMO>();

            try
            {
                T_MAE_AERODROMO.XDEPARTAMENTO = DataUtil.NullString(T_MAE_AERODROMO.XDEPARTAMENTO).Length == 0 ? string.Empty : CShrapEncryption.EncryptString(T_MAE_AERODROMO.XDEPARTAMENTO, VariablesWeb.AuthKey);
                T_MAE_AERODROMO.XTIPOAERODROMO = DataUtil.NullString(T_MAE_AERODROMO.XTIPOAERODROMO).Length == 0 ? string.Empty : T_MAE_AERODROMO.XTIPOAERODROMO;

                string XPAIS = CShrapEncryption.EncryptString(Id_Pais.ToString(), VariablesWeb.AuthKey);

                l_MAE_AERODROMO = new T_MAE_AERODROMO_LN().PRD_PAG_AERODROMO_NAC_INT(DataUtil.NullString(T_MAE_AERODROMO.DESCRIPCION), DataUtil.NullString(T_MAE_AERODROMO.OACI), "", T_MAE_AERODROMO.XDEPARTAMENTO, "", "", XPAIS, T_MAE_AERODROMO.XTIPOAERODROMO,T_MAE_AERODROMO.FLG_ESTADO, page, pageSize);

                pageSize = l_MAE_AERODROMO.Count == 0 ? 0 : l_MAE_AERODROMO[0].TotalVirtual;
            }
            catch (Exception)
            {
                l_MAE_AERODROMO = null;
                pageSize = 0;
            }

            return Json(new { TOTAL = pageSize, DATA = l_MAE_AERODROMO }, JsonRequestBehavior.AllowGet);
        }


        [UserSystemAttribute]
        public ActionResult CaracteristicaAerodromo(string Index = "")
        {
            T_MAE_AERODROMO o_MAE_AERODROMO = null;

            LlenarCombos();

            ViewData["XPAIS_"] = CShrapEncryption.EncryptString(Id_Pais.ToString(), VariablesWeb.AuthKey).ToString();
            List<T_GENM_CIUDAD> l_T_Genm_Ciudad = new List<T_GENM_CIUDAD>();

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                ViewBag.ListaProvincia = new List<T_GENM_PROVINCIA>();
                ViewBag.ListaDistrito = new List<T_GENM_DISTRITO>();

                o_MAE_AERODROMO = new T_MAE_AERODROMO();
                o_MAE_AERODROMO.XAERODROMO = Index;
            }
            else
            {
                o_MAE_AERODROMO = new T_MAE_AERODROMO();
                o_MAE_AERODROMO.XAERODROMO = Index;
                o_MAE_AERODROMO = new T_MAE_AERODROMO_LN().PRD_MS_SELECT_AERODROMO(o_MAE_AERODROMO);

                ViewBag.ListaProvincia = new T_GENM_PROVINCIA_LN().prd_select_provicnia(o_MAE_AERODROMO.XDEPARTAMENTO);
                ViewBag.ListaDistrito = new T_GENM_DISTRITO_LN().prd_select_distrito(o_MAE_AERODROMO.XPROVINCIA);
                l_T_Genm_Ciudad = new T_GENM_CIUDAD_LN().prd_select_cb_ciudad(o_MAE_AERODROMO.XPAIS);

            }
            ViewBag.ListaCiudad = l_T_Genm_Ciudad;

            string tipo = "AUTORIZACION";
            ViewBag.listaEstado = new T_MAE_ESTADO_AUTO_CERT_LN().prd_select_estado_autorizacion(tipo);

            ViewBag.ListadoPJ = new T_GENM_PERSONA_JURIDICA_LN().prd_select_razon_social();
            ViewBag.ListaTitularidad = new T_MAE_TITULARIDAD_LN().prd_select_titularidad();
            ViewBag.ListaUso = new T_MAE_USO_LN().prd_select_uso();

            o_MAE_AERODROMO.XPAIS = CShrapEncryption.EncryptString(Id_Pais.ToString(), VariablesWeb.AuthKey);

            return View("Caracteristicas", o_MAE_AERODROMO);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveAerodromoNAC(T_MAE_AERODROMO objAerodromo, List<T_GENM_PISTA_CARACTERISTICA> lpista, List<T_GENM_PISTA_DISTANCIA> ldistancia, List<T_GENM_RADIOAYUDA_NAV> layuda, List<T_GEND_PLATAFORMA_AERODROMO> lPlataforma, List<T_GEND_CALLE_AERODROMO> lRodaje, List<T_GEND_AERODROMO_SECCION> lSeccion)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            string _xaerodromo = string.Empty;

            try
            {

                objAerodromo.FEC_REG = DateTime.Now;
                objAerodromo.FEC_ACT = DateTime.Now;
                objAerodromo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objAerodromo.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                //SERIALIZAMOS LAS LISTAS
                var xElePistas = new XElement("EmptyElement");
                var xEleDistancia = new XElement("EmptyElement");
                var xEleAyuda = new XElement("EmptyElement");
                var xElePlataforma = new XElement("EmptyElement");
                var xEleRodaje = new XElement("EmptyElement");
                var xEleSeccion = new XElement("EmptyElement");

                if (lpista != null)
                {
                    if (lpista.Count() > 0)
                        xElePistas = new XElement("ROW",
                                   from pista in lpista
                                   select new XElement("T_GENM_PISTA_CARACTERISTICA",
                                       new XElement("NR_RWY", DataUtil.NullStringUpper(pista.NR_RWY)),
                                       new XElement("BRG_GEO_MAG", DataUtil.NullStringUpper(pista.BRG_GEO_MAG)),
                                       new XElement("DIMEN_RWY", DataUtil.NullStringUpper(pista.DIMEN_RWY)),
                                       new XElement("RESIS_PCN_SFC", DataUtil.NullStringUpper(pista.RESIS_PCN_SFC)),
                                       new XElement("COORDENADAS", DataUtil.NullStringUpper(pista.COORDENADAS)),
                                       new XElement("ELEVACION", DataUtil.NullStringUpper(pista.ELEVACION))
                                     ));
                }

                if (ldistancia != null )
                {
                    if (ldistancia.Count() > 0)
                        xEleDistancia = new XElement("ROW",
                                   from distancia in ldistancia
                                   select new XElement("T_GENM_PISTA_DISTANCIA",
                                       new XElement("RWY", DataUtil.NullStringUpper(distancia.RWY)),
                                       new XElement("TORA", DataUtil.NullStringUpper(distancia.TORA)),
                                       new XElement("TODA", DataUtil.NullStringUpper(distancia.TODA)),
                                       new XElement("ASDA", DataUtil.NullStringUpper(distancia.ASDA)),
                                       new XElement("LDA", DataUtil.NullStringUpper(distancia.LDA)),
                                       new XElement("OBSERVACIONES", DataUtil.NullStringUpper(distancia.OBSERVACIONES))
                                     ));
                }

                if (layuda != null)
                {
                    if (layuda.Count() > 0)
                        xEleAyuda = new XElement("ROW",
                                   from ayuda in layuda
                                   select new XElement("T_GENM_RADIOAYUDA_NAV",
                                       new XElement("VAR", DataUtil.NullStringUpper(ayuda.VAR)),
                                       new XElement("ID", DataUtil.NullStringUpper(ayuda.ID)),
                                       new XElement("FRECUENCIA", DataUtil.NullStringUpper(ayuda.FRECUENCIA)),
                                       new XElement("HORAS_FUNC", DataUtil.NullStringUpper(ayuda.HORAS_FUNC)),
                                       new XElement("COORDENADAS", DataUtil.NullStringUpper(ayuda.COORDENADAS)),
                                       new XElement("ELEVACION", DataUtil.NullStringUpper(ayuda.ELEVACION)),
                                       new XElement("OBSERVACIONES", DataUtil.NullStringUpper(ayuda.OBSERVACIONES))
                                     ));
                }

                if (lPlataforma != null)
                {
                    if (lPlataforma.Count() > 0)
                        xElePlataforma = new XElement("ROW",
                                   from Plataforma in lPlataforma
                                   select new XElement("T_GEND_PLATAFORMA_AERODROMO",
                                       new XElement("DESC_SUPERFICIE", DataUtil.NullStringUpper(Plataforma.DESC_SUPERFICIE)),
                                       new XElement("DESC_RESISTENCIA", DataUtil.NullStringUpper(Plataforma.DESC_RESISTENCIA))
                                     ));
                }

                if (lRodaje != null)
                {
                    if (lRodaje.Count() > 0)
                        xEleRodaje = new XElement("ROW",
                                   from Rodaje in lRodaje
                                   select new XElement("T_GEND_CALLE_AERODROMO",
                                       new XElement("NR_TWY", DataUtil.NullStringUpper(Rodaje.NR_TWY)),
                                       new XElement("DESC_ANCHURA", DataUtil.NullStringUpper(Rodaje.DESC_ANCHURA)),
                                       new XElement("DESC_SUPERFICIE", DataUtil.NullStringUpper(Rodaje.DESC_SUPERFICIE)),
                                       new XElement("DESC_RESISTENCIA", DataUtil.NullStringUpper(Rodaje.DESC_RESISTENCIA))
                                     ));
                }

                if (lSeccion != null)
                {
                    if (lSeccion.Count() > 0)
                        xEleSeccion = new XElement("ROW",
                                   from seccion in lSeccion
                                   select new XElement("T_GEND_AERODROMO_SECCION",
                                       new XElement("ID_SECCION_AERODROMO", DataUtil.NullStringUpper(seccion.ID_SECCION_AERODROMO)),
                                       new XElement("ID_AERODROMO", DataUtil.NullStringUpper(seccion.ID_AERODROMO)),
                                       new XElement("OBSERVACION", DataUtil.NullStringUpper(seccion.OBSERVACION))
                                     ));
                }

                if (DataUtil.NullString(objAerodromo.XAERODROMO).Trim().Equals(string.Empty))
                {
                    objAerodromo.FEC_REG = Variables.FechaHoy;
                    objAerodromo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_MAE_AERODROMO_LN().PRD_INSERTA_AERODROMO_NAC(objAerodromo, xElePistas, xEleDistancia, xEleAyuda, xElePlataforma, xEleRodaje, xEleSeccion);
                    _xaerodromo = result["XAERODROMO"].ToString();
                }
                else
                {
                    objAerodromo.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objAerodromo.FEC_ACT = Variables.FechaHoy;

                    result = new T_MAE_AERODROMO_LN().PRD_ACTUALIZA_AERODROMO_NAC(objAerodromo, xElePistas, xEleDistancia, xEleAyuda, xElePlataforma, xEleRodaje, xEleSeccion);
                    _xaerodromo = objAerodromo.XAERODROMO;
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
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("CaracteristicaAerodromo", new { Index = _xaerodromo, success = Convert.ToInt16(true).ToString() })
            }, JsonRequestBehavior.AllowGet);
        }


        [UserSystemAttribute]
        public JsonResult ListarAerodromoPista(string XAERODROMO)
        {
            List<T_GENM_PISTA_CARACTERISTICA> l_GENM_PISTA_CARACTERISTICA = new List<T_GENM_PISTA_CARACTERISTICA>();

            try
            {
                l_GENM_PISTA_CARACTERISTICA = new T_MAE_AERODROMO_LN().PRD_SELECT_PISTA_CARAC(XAERODROMO);
            }
            catch (Exception)
            {
                l_GENM_PISTA_CARACTERISTICA = null;
            }

            return Json(new { l_GENM_PISTA_CARACTERISTICA = l_GENM_PISTA_CARACTERISTICA }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public JsonResult ListarAerodromoDistancia(string XAERODROMO)
        {
            List<T_GENM_PISTA_DISTANCIA> l_GENM_PISTA_DISTANCIA = new List<T_GENM_PISTA_DISTANCIA>();

            try
            {
                l_GENM_PISTA_DISTANCIA = new T_MAE_AERODROMO_LN().PRD_SELECT_PISTA_DISTANCIA(XAERODROMO);
            }
            catch (Exception)
            {
                l_GENM_PISTA_DISTANCIA = null;
            }

            return Json(new { l_GENM_PISTA_DISTANCIA = l_GENM_PISTA_DISTANCIA }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public JsonResult ListarAerodromoAyuda(string XAERODROMO)
        {
            List<T_GENM_RADIOAYUDA_NAV> l_GENM_RADIOAYUDA_NAV = new List<T_GENM_RADIOAYUDA_NAV>();

            try
            {
                l_GENM_RADIOAYUDA_NAV = new T_MAE_AERODROMO_LN().PRD_SELECT_AYUDA_AEROD(XAERODROMO);
            }
            catch (Exception)
            {
                l_GENM_RADIOAYUDA_NAV = null;
            }

            return Json(new { l_GENM_RADIOAYUDA_NAV = l_GENM_RADIOAYUDA_NAV }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveServicioAyudaNAC(string XAERODROMO, List<T_GENM_TIPO_SERVICIO_AYUDA> lServicio, string Tipo)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            string _xaerodromo = string.Empty;

            try
            {
                T_MAE_AERODROMO objAerodromo = new T_MAE_AERODROMO();

                objAerodromo.FEC_REG = DateTime.Now;
                objAerodromo.FEC_ACT = DateTime.Now;
                objAerodromo.XAERODROMO = XAERODROMO;
                //SERIALIZAMOS LAS LISTAS
                var xEleServicio = new XElement("EmptyElement");

                if (lServicio != null)
                {
                    if (lServicio.Count() > 0)
                        xEleServicio = new XElement("ROW",
                                   from servicio in lServicio
                                   select new XElement("T_GENM_TIPO_SERVICIO_AYUDA",
                                       new XElement("DESCRIPCION", DataUtil.NullStringUpper(servicio.DESCRIPCION))
                                     ));
                }
                

                    objAerodromo.FEC_REG = Variables.FechaHoy;
                    objAerodromo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_MAE_AERODROMO_LN().PRD_INSERT_SERVICIOS_AYUDA(objAerodromo, xEleServicio, Tipo);
                    _xaerodromo = XAERODROMO;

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
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("CaracteristicaAerodromo", new { Index = _xaerodromo, success = Convert.ToInt16(true).ToString() })
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public JsonResult ListarServicioAyuda(string XAERODROMO, char Tipo)
        {
            List<T_GENM_TIPO_SERVICIO_AYUDA> l_GENM_TIPO_SERVICIO_AYUDA = new List<T_GENM_TIPO_SERVICIO_AYUDA>();

            try
            {
                l_GENM_TIPO_SERVICIO_AYUDA = new T_MAE_AERODROMO_LN().PRD_SELECT_SERVICIO_AYUDA(XAERODROMO, Tipo);
            }
            catch (Exception)
            {
                l_GENM_TIPO_SERVICIO_AYUDA = null;
            }

            return Json(new { l_GENM_TIPO_SERVICIO_AYUDA = l_GENM_TIPO_SERVICIO_AYUDA }, JsonRequestBehavior.AllowGet);
        }


        public bool ValidaSaveOperadorAerodromo(T_GENM_OPERADOR_AERODROMO objOperadorAerodromo)
        {
            ModelState.Clear();

            if (DataUtil.NullString(objOperadorAerodromo.XID_PERSONA_JURIDICA).Length == 0) ModelState.AddModelError("XID_PERSONA_JURIDICA", "Debe Seleccionar una Empresa");
            if (DataUtil.NullString(objOperadorAerodromo.XID_TITULARIDAD).Length == 0) ModelState.AddModelError("XID_TITULARIDAD", "Debe Seleccionar un Titular");
            if (DataUtil.NullString(objOperadorAerodromo.XID_USO).Length == 0) ModelState.AddModelError("XID_USO", "Debe Seleccionar un Uso");
            if (DataUtil.NullString(objOperadorAerodromo.XID_ESTADO_AUTO_CERT).Length == 0) ModelState.AddModelError("XID_ESTADO_AUTO_CERT", "Debe Seleccionar el Estado");
            if (objOperadorAerodromo.FEC_INICIO.Year==1 ||  DataUtil.DateToStrDMY(objOperadorAerodromo.FEC_INICIO).Equals(string.Empty)) ModelState.AddModelError("FEC_INICIO", "Debe Indicar un fecha de Inicio Válida");

            return ModelState.IsValid;
        }

        [UserSystemAttribute]
        public JsonResult SaveOperadorAerodromo(T_GENM_OPERADOR_AERODROMO objOperadorAerodromo, HttpPostedFileBase ARCHIVO_AERODROMO)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            string Nombre_Archivo = "";
            string message = "";
            string Ruta_ = "";

            
            var valido = ValidaSaveOperadorAerodromo(objOperadorAerodromo);

            if (ARCHIVO_AERODROMO != null && !ARCHIVO_AERODROMO.ContentType.Equals("application/pdf"))
            {
                valido = !valido;
                ModelState.AddModelError("ARCHIVO_AERODROMO", "Solo esta habilitado adjuntar archivos con extensión .pdf");
            }

            if(valido)
            {
                try
                {
                    if (SaveArchivoAerodromo(ARCHIVO_AERODROMO, out Nombre_Archivo, out Ruta_, out message))
                    {
                        objOperadorAerodromo.FEC_REG = Variables.FechaHoy;
                        objOperadorAerodromo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objOperadorAerodromo.NOM_FILE = Nombre_Archivo;
                        objOperadorAerodromo.FLG_ESTADO = true;

                        result = new T_GENM_OPERADOR_AERODROMO_LN().PRD_INSERT_SERVICIOS_AYUDA(objOperadorAerodromo);

                        if (!Convert.ToBoolean(result["flag"]))
                        {
                            DeleteArchivoFisico(Ruta_);
                            lista.Add("*", result["message"].ToString());
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
                        }
                    }
                    else
                    {
                        lista.Add("*", message);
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
                url = Url.Action("CaracteristicaAerodromo", new { Index = objOperadorAerodromo.XID_AERODROMO, success = Convert.ToInt16(true).ToString() })
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        public bool SaveArchivoAerodromo(HttpPostedFileBase Foto_Adjunto, out string Nombre_Archivo_Foto, out string Ruta_Foto, out string message)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta_fotos = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaAerodromoRD"];

                if (Foto_Adjunto == null)
                {
                    Nombre_Archivo_Foto = "";
                    Ruta_Foto = "";
                }
                else
                {
                    string Ruta_Documento_Foto = @"\\" + server + @"\" + carpeta_fotos;

                    string extension_Foto = Path.GetExtension(Foto_Adjunto.FileName);
                    string NombreArchivoFoto = DateTime.Now.ToString("yyyyMMddhhmmss") + extension_Foto;

                    if (!System.IO.Directory.Exists(Ruta_Documento_Foto))
                    {
                        System.IO.Directory.CreateDirectory(Ruta_Documento_Foto);
                    }

                    Ruta_Documento_Foto = Ruta_Documento_Foto + @"\" + NombreArchivoFoto;

                    if (!System.IO.File.Exists(Ruta_Documento_Foto))
                    {
                        Foto_Adjunto.SaveAs(Ruta_Documento_Foto);
                    }
                    else
                    {
                        message = "Ya existe Foto con el mismo nombre.";
                        Nombre_Archivo_Foto = "";
                        Ruta_Foto = "";
                        return false;
                    }

                    Ruta_Foto = Ruta_Documento_Foto;
                    Nombre_Archivo_Foto = NombreArchivoFoto;
                }

                message = "Correcto";
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                Nombre_Archivo_Foto = "";
                Ruta_Foto = "";
            }
            return false;
        }

        #region SAVE FILE AERODROMO

        public ActionResult ListarCarrusel(T_GENM_FILE_AERODROMO o_GENM_FILE_AERODROMO, int page = 0, int pageSize = 10)
        {
            o_GENM_FILE_AERODROMO.TIPO_FILE = "1";

            List<T_GENM_FILE_AERODROMO> l_MAE_CARRUSEL_SERVICIO = new T_GENM_FILE_AERODROMO_LN().prd_pag_Carrusel(page, pageSize, o_GENM_FILE_AERODROMO.XID_AERODROMO,o_GENM_FILE_AERODROMO.TIPO_FILE);

            pageSize = l_MAE_CARRUSEL_SERVICIO.Count == 0 ? 0 : l_MAE_CARRUSEL_SERVICIO[0].TotalVirtual;

            return Json(new { TOTAL = pageSize, DATA = l_MAE_CARRUSEL_SERVICIO }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public ActionResult Carrusel(string XID_AERODROMO, string Index = "")
        {
            T_GENM_FILE_AERODROMO o_GENM_FILE_AERODROMO = null;

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_GENM_FILE_AERODROMO = new T_GENM_FILE_AERODROMO();
                o_GENM_FILE_AERODROMO.XID_FILE_AERODROMO = Index;
                o_GENM_FILE_AERODROMO.XID_AERODROMO = XID_AERODROMO;
                o_GENM_FILE_AERODROMO.FLG_ESTADO = true;
            }
            else
            {
                o_GENM_FILE_AERODROMO = new T_GENM_FILE_AERODROMO();
                o_GENM_FILE_AERODROMO.XID_FILE_AERODROMO = Index;
                o_GENM_FILE_AERODROMO.XID_AERODROMO = XID_AERODROMO;
                o_GENM_FILE_AERODROMO = new T_GENM_FILE_AERODROMO_LN().prd_det_Carrusel(o_GENM_FILE_AERODROMO);

            }

            o_GENM_FILE_AERODROMO.TIPO_FILE = "1";

            return PartialView("_Carrusel", o_GENM_FILE_AERODROMO);
        }

        [UserSystem]
        public JsonResult SaveCarrusel(T_GENM_FILE_AERODROMO o_GENM_FILE_AERODROMO, HttpPostedFileBase Foto_Adjunto)
        {
            var valido = true;


            valido = TryUpdateModel<T_GENM_FILE_AERODROMO>(o_GENM_FILE_AERODROMO);

            if (Foto_Adjunto == null)
            {
                if (DataUtil.NullString(o_GENM_FILE_AERODROMO.XID_FILE_AERODROMO).Trim().Equals(string.Empty))
                {
                    valido = false;
                    ModelState.Clear();
                    ModelState.AddModelError("avatar_foto", "Debe Ingresar una Imagen");
                }
            }

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            string Nombre_Archivo_Foto = "";
            string message = "";
            string Ruta_Foto = "";

            if (valido)
            {
                try
                {
                    if (SaveArchivoFisico(Foto_Adjunto, out Nombre_Archivo_Foto, out Ruta_Foto, out message))
                    {
                        if (DataUtil.NullString(o_GENM_FILE_AERODROMO.XID_FILE_AERODROMO).Trim().Equals(string.Empty))
                        {
                            o_GENM_FILE_AERODROMO.FEC_REG = Variables.FechaHoy;
                            o_GENM_FILE_AERODROMO.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_GENM_FILE_AERODROMO.NOM_ARCHIVO = Nombre_Archivo_Foto;
                            o_GENM_FILE_AERODROMO.DESC_FILE = Foto_Adjunto.FileName.ToString();
                            o_GENM_FILE_AERODROMO.FLG_ESTADO = true;

                            result = new T_GENM_FILE_AERODROMO_LN().prd_Inserta_Carrusel(o_GENM_FILE_AERODROMO);
                        }
                        else
                        {
                            o_GENM_FILE_AERODROMO.FEC_REG = Variables.FechaHoy;
                            o_GENM_FILE_AERODROMO.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_GENM_FILE_AERODROMO.NOM_ARCHIVO = Nombre_Archivo_Foto;
                            o_GENM_FILE_AERODROMO.FLG_ESTADO = o_GENM_FILE_AERODROMO.FLG_ESTADO;
                            result = new T_GENM_FILE_AERODROMO_LN().prd_modificar_Carrusel(o_GENM_FILE_AERODROMO);
                        }

                        if (!Convert.ToBoolean(result["flag"]))
                        {
                            DeleteArchivoFisico(Ruta_Foto);
                            lista.Add("*", result["message"].ToString());
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
                        }
                    }
                    else
                    {
                        lista.Add("*", message);
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                }
                catch (Exception ex)
                {
                    DeleteArchivoFisico(Ruta_Foto);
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
        public bool SaveArchivoFisico(HttpPostedFileBase Foto_Adjunto, out string Nombre_Archivo_Foto, out string Ruta_Foto, out string message)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta_fotos = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaAerodromoImage"];

                if (Foto_Adjunto == null)
                {
                    Nombre_Archivo_Foto = "";
                    Ruta_Foto = "";
                }
                else
                {
                    string Ruta_Documento_Foto = @"\\" + server + @"\" + carpeta_fotos;

                    string extension_Foto = Path.GetExtension(Foto_Adjunto.FileName);
                    string NombreArchivoFoto = DateTime.Now.ToString("yyyyMMddhhmmss") + extension_Foto;

                    if (!System.IO.Directory.Exists(Ruta_Documento_Foto))
                    {
                        System.IO.Directory.CreateDirectory(Ruta_Documento_Foto);
                    }

                    Ruta_Documento_Foto = Ruta_Documento_Foto + @"\" + NombreArchivoFoto;

                    if (!System.IO.File.Exists(Ruta_Documento_Foto))
                    {
                        Foto_Adjunto.SaveAs(Ruta_Documento_Foto);
                    }
                    else
                    {
                        message = "Ya existe Foto con el mismo nombre.";
                        Nombre_Archivo_Foto = "";
                        Ruta_Foto = "";
                        return false;
                    }

                    Ruta_Foto = Ruta_Documento_Foto;
                    Nombre_Archivo_Foto = NombreArchivoFoto;
                }

                message = "Correcto";
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                Nombre_Archivo_Foto = "";
                Ruta_Foto = "";
            }
            return false;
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
        public ActionResult IndexMain()
        {
            T_MAE_AERODROMO o_Aerodromo = new T_MAE_AERODROMO();
            return View(o_Aerodromo);
        }


        [UserSystemAttribute]
        public ActionResult IndexInt()
        {
            T_MAE_AERODROMO o_T_MAE_AERODROMO = new T_MAE_AERODROMO();

            ViewData["XPERU_"] = CShrapEncryption.EncryptString(Id_Pais.ToString(), VariablesWeb.AuthKey).ToString();

            ViewBag.ListaPais = new T_GENM_PAIS_LN().prd_select_pais_Sin_Peru();

            //LlenarCombos();
            ViewBag.ListaProvincia = new List<T_GENM_PROVINCIA>();
            ViewBag.ListaDistrito = new List<T_GENM_DISTRITO>();
            return View(o_T_MAE_AERODROMO);
        }

        [UserSystemAttribute]
        public ActionResult AerodromoInt(string Index = "")
        {
            T_MAE_AERODROMO o_MAE_AERODROMO = null;

            //LlenarCombos();

            ViewBag.ListaPais = new T_GENM_PAIS_LN().prd_select_pais_Sin_Peru();
            ViewBag.ListaDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_select_departamento();  

            ViewData["XPAIS_"] = CShrapEncryption.EncryptString(Id_Pais.ToString(), VariablesWeb.AuthKey).ToString();
            List<T_GENM_CIUDAD> l_T_Genm_Ciudad = new List<T_GENM_CIUDAD>();

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                ViewBag.ListaProvincia = new List<T_GENM_PROVINCIA>();
                ViewBag.ListaDistrito = new List<T_GENM_DISTRITO>();

                o_MAE_AERODROMO = new T_MAE_AERODROMO();
                o_MAE_AERODROMO.XAERODROMO = Index;
            }
            else
            {
                o_MAE_AERODROMO = new T_MAE_AERODROMO();
                o_MAE_AERODROMO.XAERODROMO = Index;
                o_MAE_AERODROMO = new T_MAE_AERODROMO_LN().prd_sel_det_aerodromo(o_MAE_AERODROMO);

                ViewBag.ListaProvincia = new T_GENM_PROVINCIA_LN().prd_select_provicnia(o_MAE_AERODROMO.XDEPARTAMENTO);
                ViewBag.ListaDistrito = new T_GENM_DISTRITO_LN().prd_select_distrito(o_MAE_AERODROMO.XPROVINCIA);
                l_T_Genm_Ciudad = new T_GENM_CIUDAD_LN().prd_select_cb_ciudad(o_MAE_AERODROMO.XPAIS);

            }
            ViewBag.ListaCiudad = l_T_Genm_Ciudad;

            return PartialView("_AerodromoInt", o_MAE_AERODROMO);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarAerodromoInt(string objDescripcion, string objOaci, string objIata, string objDepartamento, string objProvincia, string objDistrito, string objPais, int page = 0, int pageSize = 10)
        {
            List<T_MAE_AERODROMO> l_MAE_AERODROMO = new T_MAE_AERODROMO_LN().prd_sel_pag_aerodromoInt(objDescripcion, objOaci, objIata, objDepartamento, objProvincia, objDistrito, objPais, page, pageSize);

            pageSize = l_MAE_AERODROMO.Count == 0 ? 0 : l_MAE_AERODROMO[0].TotalVirtual;

            return Json(new { l_MAE_AERODROMO = l_MAE_AERODROMO, pageSize = pageSize });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveAerodromoInt(T_MAE_AERODROMO objAerodromo)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {


                objAerodromo.FEC_REG = DateTime.Now;
                objAerodromo.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objAerodromo.XAERODROMO).Trim().Equals(string.Empty))
                {
                    objAerodromo.FEC_REG = Variables.FechaHoy;
                    objAerodromo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_MAE_AERODROMO_LN().prd_inserta_aerodromoInt(objAerodromo);
                }
                else
                {
                    objAerodromo.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objAerodromo.FEC_ACT = Variables.FechaHoy;

                    result = new T_MAE_AERODROMO_LN().prd_actualiza_aerodromoInt(objAerodromo);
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
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ListarFileAerodromo(T_GENM_FILE_AERODROMO o_GENM_FILE_AERODROMO, int page = 0, int pageSize = 10)
        {
            o_GENM_FILE_AERODROMO.TIPO_FILE = "2";

            List<T_GENM_FILE_AERODROMO> l_MAE_CARRUSEL_SERVICIO = new T_GENM_FILE_AERODROMO_LN().prd_pag_Carrusel(page, pageSize, o_GENM_FILE_AERODROMO.XID_AERODROMO, o_GENM_FILE_AERODROMO.TIPO_FILE);

            pageSize = l_MAE_CARRUSEL_SERVICIO.Count == 0 ? 0 : l_MAE_CARRUSEL_SERVICIO[0].TotalVirtual;

            return Json(new { TOTAL = pageSize, DATA = l_MAE_CARRUSEL_SERVICIO }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public ActionResult FileAerodromo(string XID_AERODROMO, string Index = "")
        {
            T_GENM_FILE_AERODROMO o_GENM_FILE_AERODROMO = null;

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_GENM_FILE_AERODROMO = new T_GENM_FILE_AERODROMO();
                o_GENM_FILE_AERODROMO.XID_FILE_AERODROMO = Index;
                o_GENM_FILE_AERODROMO.XID_AERODROMO = XID_AERODROMO;
                o_GENM_FILE_AERODROMO.FLG_ESTADO = true;
            }
            else
            {
                o_GENM_FILE_AERODROMO = new T_GENM_FILE_AERODROMO();
                o_GENM_FILE_AERODROMO.XID_FILE_AERODROMO = Index;
                o_GENM_FILE_AERODROMO.XID_AERODROMO = XID_AERODROMO;
                o_GENM_FILE_AERODROMO = new T_GENM_FILE_AERODROMO_LN().prd_det_Carrusel(o_GENM_FILE_AERODROMO);

            }

            o_GENM_FILE_AERODROMO.TIPO_FILE = "2";

            return PartialView("_FileAerodromo", o_GENM_FILE_AERODROMO);
        }

        [UserSystem]
        public JsonResult SaveFileAerodromo(T_GENM_FILE_AERODROMO o_GENM_FILE_AERODROMO, HttpPostedFileBase Foto_Adjunto)
        {
            var valido = true;


            valido = TryUpdateModel<T_GENM_FILE_AERODROMO>(o_GENM_FILE_AERODROMO);

            if (Foto_Adjunto == null)
            {
                if (DataUtil.NullString(o_GENM_FILE_AERODROMO.XID_FILE_AERODROMO).Trim().Equals(string.Empty))
                {
                    valido = false;
                    ModelState.Clear();
                    ModelState.AddModelError("avatar_foto", "Debe Ingresar una Imagen");
                }
            }

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            string Nombre_Archivo_Foto = "";
            string message = "";
            string Ruta_Foto = "";

            if (valido)
            {
                try
                {
                    if (SaveArchivoFisicoFile(Foto_Adjunto, out Nombre_Archivo_Foto, out Ruta_Foto, out message))
                    {
                        if (DataUtil.NullString(o_GENM_FILE_AERODROMO.XID_FILE_AERODROMO).Trim().Equals(string.Empty))
                        {
                            o_GENM_FILE_AERODROMO.FEC_REG = Variables.FechaHoy;
                            o_GENM_FILE_AERODROMO.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_GENM_FILE_AERODROMO.NOM_ARCHIVO = Nombre_Archivo_Foto;
                            o_GENM_FILE_AERODROMO.DESC_FILE = Foto_Adjunto.FileName.ToString();
                            o_GENM_FILE_AERODROMO.FLG_ESTADO = true;

                            result = new T_GENM_FILE_AERODROMO_LN().prd_Inserta_Carrusel(o_GENM_FILE_AERODROMO);
                        }
                        else
                        {
                            o_GENM_FILE_AERODROMO.FEC_REG = Variables.FechaHoy;
                            o_GENM_FILE_AERODROMO.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_GENM_FILE_AERODROMO.NOM_ARCHIVO = Nombre_Archivo_Foto;
                            o_GENM_FILE_AERODROMO.FLG_ESTADO = o_GENM_FILE_AERODROMO.FLG_ESTADO;
                            o_GENM_FILE_AERODROMO.DESC_FILE = Foto_Adjunto == null ? "" : Foto_Adjunto.FileName.ToString();
                            result = new T_GENM_FILE_AERODROMO_LN().prd_modificar_Carrusel(o_GENM_FILE_AERODROMO);
                        }

                        if (!Convert.ToBoolean(result["flag"]))
                        {
                            DeleteArchivoFisico(Ruta_Foto);
                            lista.Add("*", result["message"].ToString());
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
                        }
                    }
                    else
                    {
                        lista.Add("*", message);
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                }
                catch (Exception ex)
                {
                    DeleteArchivoFisico(Ruta_Foto);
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
        public bool SaveArchivoFisicoFile(HttpPostedFileBase Foto_Adjunto, out string Nombre_Archivo_Foto, out string Ruta_Foto, out string message)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta_fotos = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaAerodromoFile"];

                if (Foto_Adjunto == null)
                {
                    Nombre_Archivo_Foto = "";
                    Ruta_Foto = "";
                }
                else
                {
                    string Ruta_Documento_Foto = @"\\" + server + @"\" + carpeta_fotos;

                    string extension_Foto = Path.GetExtension(Foto_Adjunto.FileName);
                    string NombreArchivoFoto = DateTime.Now.ToString("yyyyMMddhhmmss") + extension_Foto;

                    if (!System.IO.Directory.Exists(Ruta_Documento_Foto))
                    {
                        System.IO.Directory.CreateDirectory(Ruta_Documento_Foto);
                    }

                    Ruta_Documento_Foto = Ruta_Documento_Foto + @"\" + NombreArchivoFoto;

                    if (!System.IO.File.Exists(Ruta_Documento_Foto))
                    {
                        Foto_Adjunto.SaveAs(Ruta_Documento_Foto);
                    }
                    else
                    {
                        message = "Ya existe Foto con el mismo nombre.";
                        Nombre_Archivo_Foto = "";
                        Ruta_Foto = "";
                        return false;
                    }

                    Ruta_Foto = Ruta_Documento_Foto;
                    Nombre_Archivo_Foto = NombreArchivoFoto;
                }

                message = "Correcto";
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                Nombre_Archivo_Foto = "";
                Ruta_Foto = "";
            }
            return false;
        }


        [UserSystem]
        public ActionResult _DownloadFile(string XID_FILE_AERODROMO)
        {
            T_GENM_FILE_AERODROMO o_Expediente = new T_GENM_FILE_AERODROMO();
            o_Expediente = new T_GENM_FILE_AERODROMO_LN().prd_detalle_Documento(XID_FILE_AERODROMO);

            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string Expediente = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaAerodromoFile"];

            //string extension = Path.GetExtension(Archivo.FileName).ToLower();

            string Ruta_Documento =
                  @"\\" + server
                + @"\" + Expediente;

            Ruta_Documento = Ruta_Documento + @"\" + o_Expediente.NOM_ARCHIVO;
            string contentType = MimeMapping.GetMimeMapping(o_Expediente.NOM_ARCHIVO);
            return File(Ruta_Documento, contentType, o_Expediente.DESC_FILE);
        }


        [UserSystemAttribute]
        public ActionResult AyudaVisual(string XID_AERODROMO, string XID_TIPO_SERVICIO_AYUDA = "")
        {
            T_GENM_TIPO_SERVICIO_AYUDA o_GENM_TIPO_SERVICIO_AYUDA = null;

            if (DataUtil.NullString(XID_TIPO_SERVICIO_AYUDA).Trim().Equals(string.Empty))
            {
                o_GENM_TIPO_SERVICIO_AYUDA = new T_GENM_TIPO_SERVICIO_AYUDA();
                o_GENM_TIPO_SERVICIO_AYUDA.XID_TIPO_SERVICIO_AYUDA = XID_TIPO_SERVICIO_AYUDA;
                o_GENM_TIPO_SERVICIO_AYUDA.XID_AERODROMO = XID_AERODROMO;
                o_GENM_TIPO_SERVICIO_AYUDA.FLG_ESTADO = true;
            }
            else
            {
                o_GENM_TIPO_SERVICIO_AYUDA = new T_GENM_TIPO_SERVICIO_AYUDA();
                o_GENM_TIPO_SERVICIO_AYUDA.XID_TIPO_SERVICIO_AYUDA = XID_TIPO_SERVICIO_AYUDA;
                o_GENM_TIPO_SERVICIO_AYUDA.XID_AERODROMO = XID_AERODROMO;
                o_GENM_TIPO_SERVICIO_AYUDA = new T_GENM_FILE_AERODROMO_LN().prd_MselectAyudaVisual(o_GENM_TIPO_SERVICIO_AYUDA);
            }

            o_GENM_TIPO_SERVICIO_AYUDA.TIPO = "2";

            return PartialView("_AyudaVisual", o_GENM_TIPO_SERVICIO_AYUDA);
        }


        [UserSystem]
        public JsonResult SaveAyudaVisual(T_GENM_TIPO_SERVICIO_AYUDA o_GENM_TIPO_SERVICIO_AYUDA, HttpPostedFileBase Foto_Adjunto)
        {
            var valido = true;


            valido = TryUpdateModel<T_GENM_TIPO_SERVICIO_AYUDA>(o_GENM_TIPO_SERVICIO_AYUDA);

            if (Foto_Adjunto == null)
            {
                if (DataUtil.NullString(o_GENM_TIPO_SERVICIO_AYUDA.XID_TIPO_SERVICIO_AYUDA).Trim().Equals(string.Empty))
                {
                    valido = false;
                    ModelState.Clear();
                    ModelState.AddModelError("avatar_foto", "Debe Ingresar una Imagen");
                }
            }

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            string Nombre_Archivo_Foto = "";
            string message = "";
            string Ruta_Foto = "";

            if (valido)
            {
                try
                {
                    if (SaveArchivoFisico(Foto_Adjunto, out Nombre_Archivo_Foto, out Ruta_Foto, out message))
                    {
                        if (DataUtil.NullString(o_GENM_TIPO_SERVICIO_AYUDA.XID_TIPO_SERVICIO_AYUDA).Trim().Equals(string.Empty))
                        {
                            o_GENM_TIPO_SERVICIO_AYUDA.FEC_REG = Variables.FechaHoy;
                            o_GENM_TIPO_SERVICIO_AYUDA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_GENM_TIPO_SERVICIO_AYUDA.NOM_ARCHIVO = Nombre_Archivo_Foto;
                            o_GENM_TIPO_SERVICIO_AYUDA.DESC_FILE =  Foto_Adjunto.FileName.ToString();
                            o_GENM_TIPO_SERVICIO_AYUDA.FLG_ESTADO = true;

                            result = new T_GENM_FILE_AERODROMO_LN().prd_InsertAyudaVisual(o_GENM_TIPO_SERVICIO_AYUDA);
                        }
                        else
                        {
                            o_GENM_TIPO_SERVICIO_AYUDA.FEC_REG = Variables.FechaHoy;
                            o_GENM_TIPO_SERVICIO_AYUDA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_GENM_TIPO_SERVICIO_AYUDA.NOM_ARCHIVO = Nombre_Archivo_Foto;
                            o_GENM_TIPO_SERVICIO_AYUDA.DESC_FILE = Foto_Adjunto == null ? "" : Foto_Adjunto.FileName.ToString();
                            o_GENM_TIPO_SERVICIO_AYUDA.FLG_ESTADO = o_GENM_TIPO_SERVICIO_AYUDA.FLG_ESTADO;
                            result = new T_GENM_FILE_AERODROMO_LN().prd_UpdateAyudaVisual(o_GENM_TIPO_SERVICIO_AYUDA);
                        }

                        if (!Convert.ToBoolean(result["flag"]))
                        {
                            DeleteArchivoFisico(Ruta_Foto);
                            lista.Add("*", result["message"].ToString());
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
                        }
                    }
                    else
                    {
                        lista.Add("*", message);
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                }
                catch (Exception ex)
                {
                    DeleteArchivoFisico(Ruta_Foto);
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

        public ActionResult ListarAyudaVisual(T_GENM_TIPO_SERVICIO_AYUDA o_GENM_TIPO_SERVICIO_AYUDA, int page = 0, int pageSize = 10)
        {
            o_GENM_TIPO_SERVICIO_AYUDA.TIPO = "2";

            List<T_GENM_TIPO_SERVICIO_AYUDA> l_MAE_CARRUSEL_SERVICIO = new T_GENM_FILE_AERODROMO_LN().prd_ListaAyudaVisual(page, pageSize, o_GENM_TIPO_SERVICIO_AYUDA.XID_AERODROMO, o_GENM_TIPO_SERVICIO_AYUDA.TIPO.ToString());

            pageSize = l_MAE_CARRUSEL_SERVICIO.Count == 0 ? 0 : l_MAE_CARRUSEL_SERVICIO[0].TotalVirtual;

            return Json(new { TOTAL = pageSize, DATA = l_MAE_CARRUSEL_SERVICIO }, JsonRequestBehavior.AllowGet);
        }


        [UserSystemAttribute]
        public JsonResult ListarAerodromoPlataforma(string XAERODROMO)
        {
            List<T_GEND_PLATAFORMA_AERODROMO> l_GEND_PLATAFORMA_AERODROMO = new List<T_GEND_PLATAFORMA_AERODROMO>();

            try
            {
                l_GEND_PLATAFORMA_AERODROMO = new T_MAE_AERODROMO_LN().PRD_SELECT_PLATAFORMA_AEROD(XAERODROMO);
            }
            catch (Exception)
            {
                l_GEND_PLATAFORMA_AERODROMO = null;
            }

            return Json(new { l_GEND_PLATAFORMA_AERODROMO = l_GEND_PLATAFORMA_AERODROMO }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public JsonResult ListarAerodromoRodaje(string XAERODROMO)
        {
            List<T_GEND_CALLE_AERODROMO> l_GEND_CALLE_AERODROMO = new List<T_GEND_CALLE_AERODROMO>();

            try
            {
                l_GEND_CALLE_AERODROMO = new T_MAE_AERODROMO_LN().PRD_SELECT_RODAJE_AEROD(XAERODROMO);
            }
            catch (Exception)
            {
                l_GEND_CALLE_AERODROMO = null;
            }

            return Json(new { l_GEND_CALLE_AERODROMO = l_GEND_CALLE_AERODROMO }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public JsonResult ListarAerodromoLuz(string XAERODROMO)
        {
            List<T_GEND_LUZ_APROX_AERODROMO> l_GEND_LUZ_APROX_AERODROMO = new List<T_GEND_LUZ_APROX_AERODROMO>();

            try
            {
                l_GEND_LUZ_APROX_AERODROMO = new T_MAE_AERODROMO_LN().PRD_SELECT_LUZ_APROX_AEROD(XAERODROMO);
            }
            catch (Exception)
            {
                l_GEND_LUZ_APROX_AERODROMO = null;
            }

            return Json(new { l_GEND_LUZ_APROX_AERODROMO = l_GEND_LUZ_APROX_AERODROMO }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveLuzAprox(string XAERODROMO, List<T_GEND_LUZ_APROX_AERODROMO> lLuzAprox, string Tipo)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            string _xaerodromo = string.Empty;

            try
            {
                T_MAE_AERODROMO objAerodromo = new T_MAE_AERODROMO();

                objAerodromo.FEC_REG = DateTime.Now;
                objAerodromo.FEC_ACT = DateTime.Now;
                objAerodromo.XAERODROMO = XAERODROMO;
                //SERIALIZAMOS LAS LISTAS
                var xEleLuzAprox = new XElement("EmptyElement");

                if (lLuzAprox != null)
                {
                    if (lLuzAprox.Count() > 0)
                        xEleLuzAprox = new XElement("ROW",
                                   from LuzAprox in lLuzAprox
                                   select new XElement("T_GEND_LUZ_APROX_AERODROMO",
                                       new XElement("DESC_RWY", DataUtil.NullStringUpper(LuzAprox.DESC_RWY)),
                                       new XElement("DESC_TIPO", DataUtil.NullStringUpper(LuzAprox.DESC_TIPO)),
                                       new XElement("DESC_COLOR", DataUtil.NullStringUpper(LuzAprox.DESC_COLOR)),
                                       new XElement("DESC_PAPI", DataUtil.NullStringUpper(LuzAprox.DESC_PAPI)),
                                       new XElement("DESC_LEN_LGT_TDZ", DataUtil.NullStringUpper(LuzAprox.DESC_LEN_LGT_TDZ)),
                                       new XElement("LONG_E_E", DataUtil.NullStringUpper(LuzAprox.LONG_E_E)),
                                       new XElement("LONG_ORDE", DataUtil.NullStringUpper(LuzAprox.LONG_ORDE)),
                                       new XElement("DESC_COLOR_WBAR", DataUtil.NullStringUpper(LuzAprox.DESC_COLOR_WBAR)),
                                       new XElement("DESC_LEN_SWY", DataUtil.NullStringUpper(LuzAprox.DESC_LEN_SWY)),
                                       new XElement("OBSERVACION", DataUtil.NullStringUpper(LuzAprox.OBSERVACION))
                                     ));
                }


                objAerodromo.FEC_REG = Variables.FechaHoy;
                objAerodromo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                result = new T_MAE_AERODROMO_LN().PRD_INSERT_LUZ_APROX_AEROD(objAerodromo, xEleLuzAprox, Tipo);
                _xaerodromo = XAERODROMO;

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
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("CaracteristicaAerodromo", new { Index = _xaerodromo, success = Convert.ToInt16(true).ToString() })
            }, JsonRequestBehavior.AllowGet);
        }

        #endregion

        [HttpPost]
        public JsonResult EliminarArchivo(string Index, string Id)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                T_GENM_OPERADOR_AERODROMO objAerodromo = new T_GENM_OPERADOR_AERODROMO();

                objAerodromo.NOM_FILE = DataUtil.ObjectToStringTryParse(Index);
                objAerodromo.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objAerodromo.FEC_ACT = Variables.FechaHoy;
                result = new T_GENM_OPERADOR_AERODROMO_LN().prd_update_archivo_rd(objAerodromo);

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
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("CaracteristicaAerodromo", new { Index = Id, success = Convert.ToInt16(true).ToString() })
            }, JsonRequestBehavior.AllowGet);
        }

    }
}
