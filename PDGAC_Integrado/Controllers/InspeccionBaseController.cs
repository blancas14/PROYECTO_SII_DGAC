using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class InspeccionBaseController : Controller
    {
        //
        // GET: /InspeccionBase/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_GENM_INSPECCION_BASE o_Inspeccion_Base = new T_GENM_INSPECCION_BASE();

            int id_cordinacion_tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            ViewData["XCOORDINACION_TECNICA"] = id_cordinacion_tecnica;

            string anio_actual = DateTime.Now.Year.ToString();
            var mes_pa = DateTime.Now.Month.ToString();
            
            List<T_MAE_ANO> Ano = new T_MAE_ANO_LN().prd_cb_Ano();
            ViewBag.ListAno = Ano;

            List<T_MAE_ANO> l_Anio = new List<T_MAE_ANO>();
            l_Anio = Ano.Where(p => p.DESCRIPCION == anio_actual).ToList();


            List<T_MAE_MES> Meses = new T_MAE_MES_LN().prd_select_mes();
            ViewBag.ListMes = Meses;

            ViewBag.ListaPersonaJuridica = new T_GENM_PERSONA_JURIDICA_LN().prd_sel_emp_base();

            o_Inspeccion_Base.XID_ANO = l_Anio[0].XANO;
            o_Inspeccion_Base.XID_MES = CShrapEncryption.EncryptString(mes_pa.ToString(),VariablesWeb.AuthKey);

            return View(o_Inspeccion_Base);
        }

        [UserSystemAttribute]
        public JsonResult ListarInspeccionBase(string objMes, string objAno, string objPersonaJuridica, int page = 0, int pageSize = 10)
        {
            List<T_GENM_INSPECCION_BASE> l_GENM_INSPECCION_BASE = new T_GENM_INSPECCION_BASE_LN().prd_sel_pag_inspeccion_base(objMes, objAno, objPersonaJuridica, page, pageSize);
            pageSize = l_GENM_INSPECCION_BASE.Count == 0 ? 0 : l_GENM_INSPECCION_BASE[0].TotalVirtual;
            return Json(new { l_GENM_INSPECCION_BASE = l_GENM_INSPECCION_BASE, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public JsonResult ListarInspeccionBaseDetalle(string txtinspeccionBase, int page = 0, int pageSize = 10)
        {
            List<T_GEND_INSPECCION_BASE_DETALLE> l_GEND_INSPECCION_BASE_DETALLE = new T_GEND_INSPECCION_BASE_DETALLE_LN().prd_sel_pag_inspeccion_base(txtinspeccionBase, page, pageSize);
            pageSize = l_GEND_INSPECCION_BASE_DETALLE.Count == 0 ? 0 : l_GEND_INSPECCION_BASE_DETALLE[0].TotalVirtual;
            return Json(new { l_GEND_INSPECCION_BASE_DETALLE = l_GEND_INSPECCION_BASE_DETALLE, pageSize = pageSize });
        }

    }
}
