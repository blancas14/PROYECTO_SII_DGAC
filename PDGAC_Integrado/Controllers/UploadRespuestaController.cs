using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class UploadRespuestaController : baseController
    {
        int persona_juridica_id = DataUtil.NullString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey));

        [UserSystem]
        public ActionResult Index()
        {
            BEReporteVigilancia o_Reporte = new BEReporteVigilancia();
            o_Reporte.ID_PERSONA_JURIDICA = persona_juridica_id;

            o_Reporte.l_T_Mae_Ano = new T_MAE_ANO_LN().prd_cb_Ano();
            o_Reporte.ID_ANO = o_Reporte.l_T_Mae_Ano.Where(p => p.DESCRIPCION == DateTime.Now.Year.ToString()).First().ID_ANO;

            o_Reporte.l_T_Mae_Mes = new T_MAE_MES_LN().prd_select_mes();
            o_Reporte.ID_MES = DataUtil.ObjectToIntTryParse(DateTime.Now.Month.ToString());


            return View(o_Reporte);
        }

        [UserSystem]
        public ActionResult VerInspeccion(T_GENM_PLAN_VIGI_ANUAL_DS o_Datos)
        {
            o_Datos.ID_PLAN_VIGILANCIA_DS = 1403;

            T_GENM_PLAN_VIGILANCIA_DS o_Vigilancia = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_rpt_emp_air_ope_ds(o_Datos.ID_PLAN_VIGILANCIA_DS, persona_juridica_id);

            return PartialView("_VerInspeccion", o_Vigilancia);
        }

    }
}
