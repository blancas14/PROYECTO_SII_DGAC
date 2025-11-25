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
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class RptIDEController : baseController
    {
        [UserSystemAttribute]
        public ActionResult Index()
        {
            BEReporteIDE o_Ide = new BEReporteIDE();

            o_Ide = new T_GENM_RPT_IDE_LN().prd_rpt_filtro();

            return View(o_Ide);
        }

        [UserSystemAttribute]
        public ActionResult IndexUser()
        {
            int Id_Usuario = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XUSUARIO, VariablesWeb.AuthKey));

            BEReporteIDE o_Ide = new BEReporteIDE();

            o_Ide = new T_GENM_RPT_IDE_LN().prd_rpt_filtro_ext(Id_Usuario);

            return View(o_Ide);
        }


        [UserSystemAttribute]
        public ActionResult Reporte_1(string Id_Ano = "0", string Id_Mes = "0", string Id_Persona_Juridica = "0", string Id_Persona_Natural = "0", string Id_Tipo_Chequeo = "0", string Id_Tipo_Evaluacion = "0", string Id_Estado = "0", string Id_Modelo_Aeronave = "0", string Id_Instructor = "0")
        {

            BEReporteIDE o_IDE = new BEReporteIDE();

            o_IDE = new T_GENM_RPT_IDE_LN().prd_rpt_dashboard_one(Id_Ano, Id_Mes, Id_Persona_Juridica, Id_Persona_Natural, Id_Tipo_Chequeo, Id_Tipo_Evaluacion, Id_Estado, Id_Modelo_Aeronave, Id_Instructor);

            o_IDE.AGRUPAR_ANIO_CHEQUEO = AgruparAnioChequeo(o_IDE.l_T_Genm_Ide, o_IDE.l_T_Desc_Anio, o_IDE.l_T_Mae_Tipo_Chequeo);


            return PartialView("_Reporte_1", o_IDE);
        }

        public string AgruparAnioChequeo(List<BEReporteIDE> l_T_Genm_Ide, List<string> l_T_Desc_Anio, List<T_MAE_TIPO_CHEQUEO> l_T_Mae_Tipo_Chequeo)
        {
            var sb = new StringBuilder();
            List<int> l_cantidades = new List<int>();

            int index = 0;
            int count = l_T_Desc_Anio.Count;



            foreach (var itemAno in l_T_Desc_Anio)
            {
                bool esUltimo = ++index == count;

                sb.Append("{");
                sb.Append(String.Format(@" ""name"": ""{0}"",", itemAno));

                sb.Append(@" ""data"": [");

                foreach (var itemChequeo in l_T_Mae_Tipo_Chequeo)
                {
                    int cantidad = l_T_Genm_Ide.Where(p => p.DESC_ANO == itemAno
                                                    && p.ID_TIPO_CHEQUEO == itemChequeo.ID_TIPO_CHEQUEO).Count();

                    l_cantidades.Add(cantidad);
                }

                sb.Append(string.Join(",", l_cantidades));
                sb.Append("]");

                var corchete = esUltimo ? "}" : "},";
                sb.Append(corchete);

                l_cantidades.Clear();
            }


            return sb.ToString();
        }

    }
}
