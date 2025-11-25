using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class CertificadoInstructorController : baseController
    {
        public ActionResult Index()
        {
            T_GENM_CERTIFICADO_INSTRUCTOR o_Certificado = new T_GENM_CERTIFICADO_INSTRUCTOR();

            o_Certificado.l_T_MAE_ACRONIMO = new T_MAE_ACRONIMO_LN().prd_select_acronimo();
            o_Certificado.l_T_MATERIA_AVSEC = new T_MAE_MATERIA_AVSEC_LN().prd_lista_materia();

            int dsa = (int)EnumCargoTrabajador.Id_Cargo_DSA;
            int dsa_e = (int)EnumCargoTrabajador.Id_Cargo_DirectorDSA;

            List<int> l_cargo = new List<int>();
            l_cargo.Add(dsa);
            l_cargo.Add(dsa_e);

            o_Certificado.l_T_GENM_CARGO = new T_GENM_CARGO_LN().prd_select_cargo();
            o_Certificado.l_T_GENM_CARGO = o_Certificado.l_T_GENM_CARGO.Where(p => l_cargo.Any(car => car == p.ID_CARGO)).ToList();

            o_Certificado.l_T_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL_LN().prd_lista_director_dsa();

            DateTime date = DateTime.Now;
            ViewBag.fecha1 = new DateTime(date.Year, date.Month, date.Day);
            ViewBag.fecha2 = ViewBag.fecha1.AddYears(3);

            return View(o_Certificado);
        }

        [UserSystemAttribute]
        [HttpGet]
        public JsonResult ListarPersonal(string In_Criterio)
        {
            string message = "";

            //In_Criterio = "%" + In_Criterio + "%";
            List<T_GENM_PERSONA_NATURAL> l_Autocomplete = new List<T_GENM_PERSONA_NATURAL>();

            try
            {
                l_Autocomplete = new T_GENM_PERSONA_NATURAL_LN().prd_lista_persona(In_Criterio);
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }

            return Json(new
            {
                l_Autocomplete = l_Autocomplete
            }, JsonRequestBehavior.AllowGet);

        }

        [HttpPost]
        public JsonResult SaveCertificado(T_GENM_CERTIFICADO_INSTRUCTOR oCertificado)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {


                if (string.IsNullOrEmpty(oCertificado.XID_CERTIFICADO_INSTRUCTOR))
                {
                    oCertificado.ARCHIVO_FOTO = SaveArchivoFoto(oCertificado.FILE_ARCHIVO_FOTO);
                    oCertificado.FEC_REG = Variables.FechaHoy;
                    oCertificado.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_GENM_CERTIFICADO_INSTRUCTOR_LN().prd_insertar_certificado(oCertificado);
                    
                }

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());

                    return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                    string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaFileInstructor"];

                    int Id_Certificado = DataUtil.ObjectToIntTryParse(result["Id_Certificado"]);
                    string numero_generado = DataUtil.ObjectToStringTryParse(result["Numero_Certificado"]);

                    string Ruta_Documento = @"\\" + server
                            + @"\" + carpeta;

                    if (!System.IO.Directory.Exists(Ruta_Documento))
                    {
                        System.IO.Directory.CreateDirectory(Ruta_Documento);
                    }

                    Ruta_Documento = Ruta_Documento + @"\" + numero_generado + ".pdf";

                    byte[] ArrayReporte = ReportArray(Id_Certificado);
                    if (ArrayReporte != null)
                    {
                        System.IO.File.WriteAllBytes(Ruta_Documento, ArrayReporte);

                    }
                }

                return Json(new { Rpta = true, Errors = result["message"] }, JsonRequestBehavior.AllowGet);


            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
            }


        }

        private byte[] ReportArray(int Id_Certificado)
        {
            //bool flag = true;
            string message = "";
            BEReporte beReporte = new BEReporte();
            try
            {
                beReporte.NOMBRE_REPORTE = "Certificado_Instructor/RptCertificadoInstructor.rdl";
                beReporte.RUTA_REPORTE = "";
                string Id_Eval = DataUtil.ObjectToStringTryParse(Id_Certificado);
                //Generamos los parametros
                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_CERTIFICADO", Str_Value = Id_Eval });
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE);

            }
            catch (Exception ex)
            {
                beReporte.REPORTE = null;
                message = "Error al descargar el reporte." + ex.ToString();
            }

            return beReporte.REPORTE;

        }

        private string SaveArchivoFoto(HttpPostedFileBase file, string defaultFilename = "")
        {
            string filename = "";

            try
            {
                if (file != null && file.ContentLength > 0)
                {
                    filename = DateTime.Now.ToString("yyyyMMddhhmmss") + "0" + Path.GetExtension(file.FileName);

                    var server = ConfigurationManager.AppSettings["ServidorArchivos"];
                    var folder = ConfigurationManager.AppSettings["CarpetaFotoInstructor"];

                    string path = @"\\" + server + @"\" + folder;

                    var thumbName = "thumb_" + filename;

                    var pathThumbName = path + @"\" + thumbName;


                    if (!Directory.Exists(path)) Directory.CreateDirectory(path);

                    path = path + @"\" + filename;

                    file.SaveAs(path);

                    Image img = Image.FromFile(path);

                    int imgHeight = 555;
                    int imgWidth = 437;

                    if (img.Width < img.Height)
                    {
                        imgHeight = 555;
                        var imgRatio = (float)imgHeight / (float)img.Height;
                        imgWidth = Convert.ToInt32(img.Height * imgRatio);
                    }
                    else if (img.Height < img.Width)
                    {
                        imgWidth = 437;
                        var imgRatio = (float)imgWidth / (float)img.Width;
                        imgHeight = Convert.ToInt32(img.Height * imgRatio);
                    }

                    Image thumb = img.GetThumbnailImage(imgWidth, imgHeight, () => false, IntPtr.Zero);
                    thumb.Save(pathThumbName);
                }
                else
                {
                    filename = defaultFilename;
                }
            }
            catch (Exception)
            {
                filename = defaultFilename;
            }

            return filename;
        }
    }
}
