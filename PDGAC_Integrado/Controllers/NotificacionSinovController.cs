using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PDGAC_Integrado.Controllers
{
    public class NotificacionSinovController : Controller
    {
        //
        // GET: /NotificacionSinov/

        public ActionResult Index(string Index)
        {
            T_GENM_DATOS_SINIOR o_Datos = new T_GENM_DATOS_SINIOR();
            o_Datos = new T_GENM_DATOS_SINIOR_LN().sp_prd_numero_sinov(Index);

            if (o_Datos == null || string.IsNullOrEmpty(o_Datos.CODIGO))
            {
                o_Datos.NUMEROGENERADO = DataUtil.ObjectToStringTryParse(Index);
                ViewBag.ErrorMessage = "El número de notificación: " + Index + " no existe.";
                return View(o_Datos);
            }

            int Id_Codigo = DataUtil.ObjectToIntTryParse(o_Datos.CODIGO);

            o_Datos.l_T_GEND_REGISTRO_SINOV = new T_GEND_REGISTRO_SINOV_LN().prd_get_observacion_sinov(Id_Codigo);

            return View(o_Datos);
        }

    }
}
