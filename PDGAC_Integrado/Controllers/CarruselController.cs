using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class CarruselController : Controller
    {
        //
        // GET: /Carrusel/
        [UserSystem]
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult ListarCarrusel(T_MAE_CARRUSEL_SERVICIO o_MAE_CARRUSEL_SERVICIO, int page = 0, int pageSize = 10)
        {
            List<T_MAE_CARRUSEL_SERVICIO> l_MAE_CARRUSEL_SERVICIO = new T_MAE_CARRUSEL_SERVICIO_LN().prd_pag_Carrusel(page, pageSize, o_MAE_CARRUSEL_SERVICIO.DESCRIPCION_IMAGEN_ESPANOL);

            pageSize = l_MAE_CARRUSEL_SERVICIO.Count == 0 ? 0 : l_MAE_CARRUSEL_SERVICIO[0].TotalVirtual;

            return Json(new { TOTAL = pageSize, DATA = l_MAE_CARRUSEL_SERVICIO }, JsonRequestBehavior.AllowGet);
        }


        [UserSystemAttribute]
        public ActionResult Carrusel(string Index = "")
        {
            T_MAE_CARRUSEL_SERVICIO o_MAE_CARRUSEL_SERVICIO = null;

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_CARRUSEL_SERVICIO = new T_MAE_CARRUSEL_SERVICIO();
                o_MAE_CARRUSEL_SERVICIO.XID_CARRUSEL_SERVICIO = Index;
                o_MAE_CARRUSEL_SERVICIO.FLG_ESTADO = true;
            }
            else
            {
                o_MAE_CARRUSEL_SERVICIO = new T_MAE_CARRUSEL_SERVICIO();
                o_MAE_CARRUSEL_SERVICIO.XID_CARRUSEL_SERVICIO = Index;
                o_MAE_CARRUSEL_SERVICIO = new T_MAE_CARRUSEL_SERVICIO_LN().prd_det_Carrusel(o_MAE_CARRUSEL_SERVICIO);

            }
            return PartialView("Carrusel", o_MAE_CARRUSEL_SERVICIO);
        }

        [UserSystem]
        public JsonResult SaveCarrusel(T_MAE_CARRUSEL_SERVICIO o_MAE_CARRUSEL_SERVICIO, HttpPostedFileBase Foto_Adjunto)
        {
            var valido = true;
            

            valido = TryUpdateModel<T_MAE_CARRUSEL_SERVICIO>(o_MAE_CARRUSEL_SERVICIO);

            if (Foto_Adjunto == null)
            {
                if (DataUtil.NullString(o_MAE_CARRUSEL_SERVICIO.XID_CARRUSEL_SERVICIO).Trim().Equals(string.Empty))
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
                        if (DataUtil.NullString(o_MAE_CARRUSEL_SERVICIO.XID_CARRUSEL_SERVICIO).Trim().Equals(string.Empty))
                        {
                            o_MAE_CARRUSEL_SERVICIO.FEC_REG = Variables.FechaHoy;
                            o_MAE_CARRUSEL_SERVICIO.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_MAE_CARRUSEL_SERVICIO.NOMBRE_IMAGEN = Nombre_Archivo_Foto;
                            o_MAE_CARRUSEL_SERVICIO.FLG_ESTADO = true;

                            result = new T_MAE_CARRUSEL_SERVICIO_LN().prd_Inserta_Carrusel(o_MAE_CARRUSEL_SERVICIO);
                        }
                        else
                        {
                            o_MAE_CARRUSEL_SERVICIO.FEC_ACT = Variables.FechaHoy;
                            o_MAE_CARRUSEL_SERVICIO.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_MAE_CARRUSEL_SERVICIO.NOMBRE_IMAGEN = Nombre_Archivo_Foto;
                            o_MAE_CARRUSEL_SERVICIO.FLG_ESTADO = o_MAE_CARRUSEL_SERVICIO.FLG_ESTADO;
                            result = new T_MAE_CARRUSEL_SERVICIO_LN().prd_modificar_Carrusel(o_MAE_CARRUSEL_SERVICIO);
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
                string carpeta_fotos = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaImagenPanelCarrusel"];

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

    }
}
