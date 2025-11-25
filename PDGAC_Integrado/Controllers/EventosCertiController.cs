using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class EventosCertiController : Controller
    {
        //
        // GET: /EventosCerti/


        /*AGREGADO*/
        [UserSystem]
        public ActionResult Index(string XID_PLAN_VIGILANCIA_DS = "")
        {


            int In_Coordinacion_Tecnica = 49;// Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));


            T_GENM_PLAN_VIGILANCIA_DS o_PlanVigilanciaDS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_det_plan_vigilancia_ds(XID_PLAN_VIGILANCIA_DS);

            int xid_usuario=370;
            int anio = 2016;
            ViewBag.ListPersonaJuridica = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_air_ope_insp_int(In_Coordinacion_Tecnica, xid_usuario.ToString(), anio.ToString());
            ViewBag.ListMes = new T_MAE_MES_LN().prd_select_mes();

            return View(o_PlanVigilanciaDS);

        }

    }
}
