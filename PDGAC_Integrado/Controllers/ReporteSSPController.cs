using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PDGAC_Integrado.Controllers
{
    public class ReporteSSPController : baseController
    {
        //
        // GET: /ReporteSSP/

        [UserSystem]
        public ActionResult Index()
        {
            BEReporteSSP o_SSP = new BEReporteSSP();

            o_SSP.o_T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
            o_SSP.o_T_GENM_AERONAVE_PA = new T_GENM_AERONAVE_PA();

            o_SSP.o_T_GENM_PERSONA_JURIDICA.T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA_LN().prd_get_pj_ssp();
            o_SSP.o_T_GENM_AERONAVE_PA.listTipoServicio = new T_MAE_TIPO_SERVICIO_PA_LN().prd_select_tipo_servicio_pa();

            return View(o_SSP);
        }

        [UserSystem]
        public ActionResult DatosEmpresa(int Index)
        {
            BEReporteSSP o_Reporte = new BEReporteSSP();

            o_Reporte = new T_GENM_PERSONA_JURIDICA_LN().prd_rpt_persona_juridica(Index); 

            return PartialView("DatosEmpresa", o_Reporte);
        }

        [UserSystem]
        public ActionResult DatosTipoServicio(int Index)
        {
            BEReporteSSP o_Reporte = new BEReporteSSP();

            o_Reporte = new T_MAE_TIPO_SERVICIO_PA_LN().prd_rpt_tipo_servicio(Index);

            return PartialView("DatosTipoServicio", o_Reporte);
        }

    }
}
