using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using Microsoft.SqlServer.Server;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystemAttribute]
    public class PasajeroPdfController : baseController
    {
        //
        // GET: /PasajeroPdf/

        
        public ActionResult Index()
        {
            T_GENM_VUELO_PERTUBADOR o_Pasajero = new T_GENM_VUELO_PERTUBADOR();

            var o_Empresa = new T_GENM_PERSONA_JURIDICA();
            o_Empresa.ID_PERSONA_JURIDICA = 0;
            o_Empresa.RAZON_SOCIAL = "TODOS";

            List<T_GENM_PERSONA_JURIDICA> lista_Empresa = new T_GENM_PERSONA_JURIDICA_LN().prd_listar_empresa_vuelo();
            lista_Empresa.Insert(0, o_Empresa);

            o_Pasajero.l_T_GENM_PERSONA_JURIDICA = lista_Empresa;
            
            o_Pasajero.l_T_MAE_MES = new T_MAE_MES_LN().prd_select_mes();
            o_Pasajero.l_T_MAE_ANO = new T_MAE_ANO_LN().prd_cb_Ano();

            o_Pasajero.ID_ANO_ID = DataUtil.ObjectToIntTryParse(o_Pasajero.l_T_MAE_ANO.Where(P => P.DESCRIPCION == DateTime.Now.Year.ToString()).FirstOrDefault().DESCRIPCION);

            o_Pasajero.ID_MES_INICIO = 1;
            o_Pasajero.ID_MES_FIN = Convert.ToInt32(DateTime.Now.Month.ToString());


            return View(o_Pasajero);
        }

        public ActionResult ViewPdf(string Id_Persona_Juridica, int Id_Ano, int Id_Mes_Inicio, int Id_Mes_Fin)
        {
            List< T_GENM_VUELO_PERTUBADOR> l_Pasajero = new List<T_GENM_VUELO_PERTUBADOR>();
            l_Pasajero = new T_GENM_VUELO_PERTUBADOR_LN().prd_get_pdf_vuelo(Id_Persona_Juridica, Id_Ano, Id_Mes_Inicio, Id_Mes_Fin);

            return PartialView("ViewPdf", l_Pasajero);
        }

        public ActionResult DesccargarPDF(int Id_Ano, string Index)
        {
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaPasajero"];
            
            string nombrePDF = Index + ".pdf";
            
            string rutaInicial = @"\\" + server
                                + @"\" + carpeta
                                + @"\" + Id_Ano
                                + @"\" + nombrePDF;

            try
            {
                
                return File(rutaInicial, "application/pdf", nombrePDF);

            }
            catch (Exception)
            {
                return HttpNotFound();
            }
        }

        public ActionResult DownloadPDF(string Id_Persona_Juridica, int Id_Ano, int Id_Mes_Inicio, int Id_Mes_Fin, string Id_Vuelos_Perturbadores)
        {
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaPasajero"];

            string rutaInicial = @"\\" + server
                                + @"\" + carpeta
                                + @"\" + Id_Ano;

            try
            {
                string[] idVuelosArray = Id_Vuelos_Perturbadores.Split(',');

                List<string> idVuelosDecrypted = new List<string>();
                foreach (var id in idVuelosArray)
                {
                    idVuelosDecrypted.Add(CShrapEncryption.DecryptString(id, VariablesWeb.AuthKey));
                }

                List<T_GENM_VUELO_PERTUBADOR> l_Pasajero = new List<T_GENM_VUELO_PERTUBADOR>();
                l_Pasajero = new T_GENM_VUELO_PERTUBADOR_LN().prd_get_pdf_vuelo(Id_Persona_Juridica, Id_Ano, Id_Mes_Inicio, Id_Mes_Fin);

                foreach (var pasajero in l_Pasajero)
                {
                    pasajero.XID_VUELO_PERTUBADOR = CShrapEncryption.DecryptString(pasajero.XID_VUELO_PERTUBADOR, VariablesWeb.AuthKey);
                }

                List<T_GENM_VUELO_PERTUBADOR> l_PasajeroFiltrada = l_Pasajero.Where(p => idVuelosDecrypted.Contains(p.XID_VUELO_PERTUBADOR)).ToList();

                List<string> archivos = l_PasajeroFiltrada.Select(p => p.NUMERO_GEN + ".pdf").ToList();

                DateTime now = DateTime.Now;
                string nombreArchivoFinal = $"ArchivoUnido_{now:yyyyMMdd_HHmmss}.pdf";


                string rutaArchivoFinal = UnirPDF.UnirArchivosPDF(rutaInicial, archivos, nombreArchivoFinal);


                return File(rutaArchivoFinal, "application/pdf", nombreArchivoFinal);


            }
            catch (Exception)
            {
                return HttpNotFound();
            }
        }

    }
}
