using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace PDGAC_Integrado.Controllers
{
    public class RepoFileController : baseController
    {
        //
        // GET: /RepoFile/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            return View();
        }

        [UserSystemAttribute]
        public ActionResult File(string Index)
        {
            int obj = DataUtil.ObjectToIntTryParse(Index);
            T_GENM_REPOSITORIO_FILE o_Repositorio = new T_GENM_REPOSITORIO_FILE();
            o_Repositorio.ID_REPOSITORIO_ORIGEN = obj;
            o_Repositorio = new T_GENM_REPOSITORIO_FILE_LN().prd_get_files(o_Repositorio);
            
            return PartialView("_File", o_Repositorio);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarCarpetas(string Index)
        {

            List<T_GENM_REPOSITORIO_FILE> listaOpcion = new List<T_GENM_REPOSITORIO_FILE>();

            listaOpcion = new T_GENM_REPOSITORIO_FILE_LN().prd_listar_carpetas();

            List<T_GENM_REPOSITORIO_FILE> menu = (from o in listaOpcion where o.ID_REPOSITORIO_ORIGEN == 0 /*orderby o.ORDEN*/ select o).ToList<T_GENM_REPOSITORIO_FILE>();

            var sb = new StringBuilder();
            sb.Append("[");
            string unorderedList = CrearListaCarpetasTotales(menu, listaOpcion, sb);

            unorderedList = unorderedList + "]";
            //return PartialView(o_Genm_Archivo);
            return Json(new { data = unorderedList });


        }
        public string CrearListaCarpetasTotales(List<T_GENM_REPOSITORIO_FILE> menu, List<T_GENM_REPOSITORIO_FILE> listaOpcion, StringBuilder sb)
        {

            if (menu.Any())
            {

                foreach (T_GENM_REPOSITORIO_FILE carpeta in menu)
                {

                    sb.Append("{");
                    string pid = carpeta.ID_REPOSITORIO_FILE.ToString();
                    sb.Append(String.Format(@" ""id"": ""{0}"",", pid));
                    string nombre = carpeta.DESCRIPCION.ToString();
                    sb.Append(String.Format(@" ""name"": ""{0}"",", nombre));

                    string texto = "";

                    texto = "<a href='javascript:void(0)' onclick=registerArchivo('" + carpeta.ID_REPOSITORIO_FILE + "') > " +

                                carpeta.DESCRIPCION.ToString() +
                                "</a> ";
                    //string icono ="";
                    /*
                    if (carpeta.FLG_DIRECTORIO == 1)
                    {

                        texto = "<strong>" + carpeta.NOMBRE.ToString() + "</strong> &nbsp;&nbsp;" +
                                "<a href='javascript:void(0)' onclick=registerArchivo('" + carpeta.ID_CARPETA_DGAC + "') > " +
                            //"<a href='javascript:void(0)'> " +
                            //"<i class='glyphicon glyphicon-pencil'></i>" +
                                "<i class='fa fa-pencil fa-lg text-success' ></i>" +
                                "</a> ";

                        //<a class='btn btn-success btn-xs' data-toggle='tooltip' data-placement='bottom' title='Registrar'><span class='glyphicon glyphicon-pencil'></span></a>
                        //icono = "glyphicon glyphicon-folder-open";

                    }
                    else
                    {

                        texto = "<a href='javascript:void(0)' onclick=abrirArchivo('" + carpeta.XID_CARPETA_DGAC + "') >" +
                                       "<i class='fa fa-file-pdf-o fa-lg'></i>" +
                                       carpeta.NOMBRE + " - " + carpeta.user_load + " - " + carpeta.XFEC_REG + "&nbsp;&nbsp;" +
                                       "<i class='fa fa-download fa-lg' onclick=descargarArchivo('" + carpeta.XID_CARPETA_DGAC + "')></i>" + "&nbsp" +
                                       "<i class='fa fa-close fa-lg text-danger' onclick=eliminarArchivo('" + carpeta.XID_CARPETA_DGAC + "')></i>" +
                                   "</a>";
                    }
                    */
                    sb.Append(String.Format(@" ""text"": ""{0}"",", texto));
                    //sb.Append(String.Format(@" ""icon"": ""{0}"",", icono));
                    //string url = dr["url"].ToString();
                    //sb.Append(String.Format(@" ""href"": ""{1}"",", url));
                    string parentId = carpeta.ID_REPOSITORIO_ORIGEN.ToString();
                    sb.Append(String.Format(@" ""parent_id"": ""{0}""", parentId));

                    //DataRow[] subMenu = table.Select(String.Format("ParentId = '{0}'", pid));
                    List<T_GENM_REPOSITORIO_FILE> submenu = (from o in listaOpcion
                                                            where o.ID_REPOSITORIO_ORIGEN == DataUtil.ObjectToInt32(pid)
                                                            //orderby Convert.ToInt32(o.FLG_DIRECTORIO) ascending
                                                             select o).ToList<T_GENM_REPOSITORIO_FILE>();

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

    }
}
