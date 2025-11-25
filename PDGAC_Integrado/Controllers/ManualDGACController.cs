using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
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
    public class ManualDGACController : baseController
    {
        //
        // GET: /ManualDGAC/

        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public JsonResult ListarManual()
        {
                        
            List<T_GENM_MANUAL_DGAC> listaOpcion = new List<T_GENM_MANUAL_DGAC>();

            listaOpcion = new T_GENM_MANUAL_DGAC_LN().prd_listar_manual();

            List<T_GENM_MANUAL_DGAC> menu = (from o in listaOpcion where o.ID_CARPETA_ORIGEN == 0 orderby o.ORDEN select o).ToList<T_GENM_MANUAL_DGAC>();

            var sb = new StringBuilder();
            sb.Append("[");
            string unorderedList = CrearListaCarpetasTotales(menu, listaOpcion, sb);

            unorderedList = unorderedList + "]";
            //return PartialView(o_Genm_Archivo);
            return Json(new { data = unorderedList });


        }

        public string CrearListaCarpetasTotales(List<T_GENM_MANUAL_DGAC> menu, List<T_GENM_MANUAL_DGAC> listaOpcion, StringBuilder sb)
        {

            if (menu.Any())
            {

                foreach (T_GENM_MANUAL_DGAC carpeta in menu)
                {

                    sb.Append("{");
                    string pid = carpeta.ID_MANUAL_DGAC.ToString();
                    sb.Append(String.Format(@" ""id"": ""{0}"",", pid));
                    string nombre = carpeta.DESCRIPCION.ToString();
                    sb.Append(String.Format(@" ""name"": ""{0}"",", nombre));
                    string texto = "";
                    //string icono ="";
                    if (carpeta.FLG_DIRECTORIO == 1)
                    {
                        texto = "<strong>" + carpeta.DESCRIPCION.ToString() + "</strong>";
                    }
                    else
                    {

                        texto = "<a href='javascript:void(0)' onclick=abrirArchivo('" + carpeta.XID_MANUAL_DGAC + "') >" +
                                       "<i class='fa fa-file-pdf-o fa-lg'></i>" +
                                       carpeta.DESCRIPCION + "&nbsp;&nbsp;" +
                                       "<i class='fa fa-download fa-lg' onclick=descargarArchivo('" + carpeta.XID_MANUAL_DGAC + "')></i>" + "&nbsp" +                                       
                                   "</a>";
                    }

                    sb.Append(String.Format(@" ""text"": ""{0}"",", texto));
                    string parentId = carpeta.ID_CARPETA_ORIGEN.ToString();
                    sb.Append(String.Format(@" ""parent_id"": ""{0}""", parentId));

                    List<T_GENM_MANUAL_DGAC> submenu = (from o in listaOpcion
                                                            where o.ID_CARPETA_ORIGEN == DataUtil.ObjectToInt32(pid)
                                                            orderby o.ORDEN ascending
                                                            select o).ToList<T_GENM_MANUAL_DGAC>();

                    if (submenu.Count() > 0 && !pid.Equals(parentId))
                    {
                        var subMenuBuilder = new StringBuilder();
                        sb.Append(String.Format(@", ""nodes"": ["));
                        sb.Append(CrearListaCarpetasTotales(submenu, listaOpcion, subMenuBuilder));
                        sb.Append("]");
                    }



                    sb.Append("},");


                }

                sb.Remove(sb.Length - 1, 1);
            }

            return sb.ToString();
        }

        public ActionResult ObtenerArchivoFisico(string Index)
        {
            if (!string.IsNullOrWhiteSpace(Index))
            {
                T_GENM_MANUAL_DGAC archivo = new T_GENM_MANUAL_DGAC_LN().prd_get_manual(Index);

                if (archivo != null)
                {
                    string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                    string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaManualTecnico"];
                    string carpetaarchivo = archivo.ARCHIVO.ToString();
                    string extension = Path.GetExtension(archivo.DESCRIPCION);

                    string Ruta_Documento = @"\\"
                                        + server
                                        + @"\"
                                        + carpeta
                                        + @"\"
                                        + carpetaarchivo
                                        + @"\"
                                        + archivo.DESCRIPCION;

                    if (System.IO.File.Exists(Ruta_Documento))
                    {
                        var cd = new System.Net.Mime.ContentDisposition { FileName = archivo.DESCRIPCION, Inline = false };

                        Response.AppendHeader("Content-Disposition", cd.ToString());

                        return File(Ruta_Documento, GetMimeType(extension));
                    }

                }
            }

            return HttpNotFound();
        }

    }
}
