using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;

namespace PDGAC_Integrado.Controllers
{
    public class MigracionAeronaveController : Controller
    {
        //
        // GET: /MigracionAeronave/

        public ActionResult Index()
        {
            T_GENM_AERONAVE_PA o_T_GENM_AERONAVE_PA = new T_GENM_AERONAVE_PA();
            return View(o_T_GENM_AERONAVE_PA);
        }


        public JsonResult Procesa(string matricula = "", string ruc = "", string flg_opcion="")
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

                try
                {
                    //Migramos Opcion 1
                    if (flg_opcion.Trim().Equals("1"))
                    {
                        result = new T_GENM_AERONAVE_PA_LN().prd_MigraAeronave(matricula);
                    }
                    //actualizamos el ==> id_persona_juridica_Old
                    else if (flg_opcion.Trim().Equals("2"))
                    {
                        result = new T_GENM_AERONAVE_PA_LN().prd_actualiza_IdJuridico(matricula, ruc);
                    }


                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                }
                catch (Exception ex)
                {

                    lista.Add("*", ex.Message);
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }

            
            return Json(new
            {
                rpta = true,
                errores = result["message"].ToString(),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }
    }
}
