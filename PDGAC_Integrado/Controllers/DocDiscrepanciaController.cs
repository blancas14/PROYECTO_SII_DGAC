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
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class DocDiscrepanciaController : baseController
    {
        [UserSystem]
        public ActionResult Index(T_GENM_DOC_DISC_MEDICO o_Datos)
        {
            ViewBag.ListaTipDocDiscrepancia = new T_MAE_TIPO_DOCU_DISCREPANCIA_LN().prd_sel_tip_doc_discrepancia().Where(p => p.ID_TIPO_DOCU_DISCREPANCIA == o_Datos.ID_TIPO_DOCU_DISCREPANCIA);
            ViewBag.ListaTipDocDS = new T_MAE_TIPO_DOCUMENTO_DS_LN().prd_sel_tip_doc_ds();
            
            /*List<int> l_Id_Discrepancia = new List<int>();
            foreach (string objp in o_Datos.XID_DISCREPANCIA_MEDICO.Split(','))
            {
                l_Id_Discrepancia.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objp, VariablesWeb.AuthKey)));
            }
            o_Datos.XID_DISCREPANCIA_MEDICO = String.Join(",", l_Id_Discrepancia.ToArray());*/

            return PartialView("Index", o_Datos);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveDocumentoDiscrepancia(T_GENM_DOC_DISC_MEDICO objDatos)
        {


            Dictionary<string, object> listaError = new Dictionary<string, object>();
            Dictionary<string, object> listaDocumentoDiscrepancia = new Dictionary<string, object>();

            try
            {
                objDatos.FEC_REG = Variables.FechaHoy;
                objDatos.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objDatos.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objDatos.FEC_ACT = Variables.FechaHoy;
                objDatos.FLG_ESTADO = true;

                List<int> l_Id_Discrepancia = new List<int>();
                foreach (string objp in objDatos.XID_DISCREPANCIA_MEDICO.Split(','))
                {
                   l_Id_Discrepancia.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objp, VariablesWeb.AuthKey)));
                }
                objDatos.XID_DISCREPANCIA_MEDICO = String.Join(",", l_Id_Discrepancia.ToArray());


                if (DataUtil.NullString(objDatos.XID_DOC_DISC_MEDICO).Trim().Equals(string.Empty))
                {
                    listaDocumentoDiscrepancia = new T_GENM_DOC_DISC_MEDICO_LN().prd_inserta_doc_discrepancia(objDatos);
                }
                if (!(bool)listaDocumentoDiscrepancia["flag"])
                {
                    listaError.Add("*", listaDocumentoDiscrepancia["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = listaError
                    }, JsonRequestBehavior.AllowGet);
                }
                return Json(new
                {
                    rpta = true
                }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {

                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

        }

    }
}
