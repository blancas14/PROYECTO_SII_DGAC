using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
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
    public class ReplicaVigilanciaController : Controller
    {
        //
        // GET: /ReplicaVigilancia/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_GENM_REPLICA_VIGILANCIA o_Replica = new T_GENM_REPLICA_VIGILANCIA();
            o_Replica.l_T_MAE_ANO = new T_MAE_ANO_LN().prd_pagina_Ano("");
            DateTime hoy = DateTime.Now;
            int anio = hoy.Year;

            o_Replica.ID_ANO = o_Replica.l_T_MAE_ANO.Where(p => p.DESCRIPCION == anio.ToString()).FirstOrDefault().ID_ANO;

            return View(o_Replica);
        }

        [UserSystemAttribute]
        public ActionResult IndexAGA()
        {
            T_GENM_REPLICA_VIGILANCIA o_Replica = new T_GENM_REPLICA_VIGILANCIA();
            o_Replica.l_T_MAE_ANO = new T_MAE_ANO_LN().prd_pagina_Ano("");
            DateTime hoy = DateTime.Now;
            int anio = hoy.Year;

            o_Replica.ID_ANO = o_Replica.l_T_MAE_ANO.Where(p => p.DESCRIPCION == anio.ToString()).FirstOrDefault().ID_ANO;

            return View(o_Replica);
        }

        [UserSystemAttribute]
        public ActionResult IndexNavAerea()
        {
            T_GENM_REPLICA_VIGILANCIA o_Replica = new T_GENM_REPLICA_VIGILANCIA();
            o_Replica.l_T_MAE_ANO = new T_MAE_ANO_LN().prd_pagina_Ano("");
            DateTime hoy = DateTime.Now;
            int anio = hoy.Year;

            o_Replica.ID_ANO = o_Replica.l_T_MAE_ANO.Where(p => p.DESCRIPCION == anio.ToString()).FirstOrDefault().ID_ANO;

            return View(o_Replica);
        }
          
        [UserSystemAttribute]
        public ActionResult IndexAeronavegabilidad()
        {
            T_GENM_REPLICA_VIGILANCIA o_Replica = new T_GENM_REPLICA_VIGILANCIA();
            o_Replica.l_T_MAE_ANO = new T_MAE_ANO_LN().prd_pagina_Ano("");
            DateTime hoy = DateTime.Now;
            int anio = hoy.Year;

            o_Replica.ID_ANO = o_Replica.l_T_MAE_ANO.Where(p => p.DESCRIPCION == anio.ToString()).FirstOrDefault().ID_ANO;

            return View(o_Replica);
        }

        [UserSystemAttribute]
        public ActionResult IndexOperaciones()
        {
            T_GENM_REPLICA_VIGILANCIA o_Replica = new T_GENM_REPLICA_VIGILANCIA();
            o_Replica.l_T_MAE_ANO = new T_MAE_ANO_LN().prd_pagina_Ano("");
            DateTime hoy = DateTime.Now;
            int anio = hoy.Year;

            o_Replica.ID_ANO = o_Replica.l_T_MAE_ANO.Where(p => p.DESCRIPCION == anio.ToString()).FirstOrDefault().ID_ANO;

            return View(o_Replica);
        }

        [UserSystemAttribute]
        public ActionResult IndexAerodromo()
        {
            T_GENM_REPLICA_VIGILANCIA o_Replica = new T_GENM_REPLICA_VIGILANCIA();
            o_Replica.l_T_MAE_ANO = new T_MAE_ANO_LN().prd_pagina_Ano("");
            DateTime hoy = DateTime.Now;
            int anio = hoy.Year;

            o_Replica.ID_ANO = o_Replica.l_T_MAE_ANO.Where(p => p.DESCRIPCION == anio.ToString()).FirstOrDefault().ID_ANO;

            return View(o_Replica);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarPV(int objAnio, int page = 0, int pageSize = 10)
        {
            List<T_GENM_REPLICA_VIGILANCIA> l_GENM_REPLICA_VIGILANCIA = new T_GENM_REPLICA_VIGILANCIA_LN().prd_sel_pag_replica_pv(objAnio, page, pageSize);

            pageSize = l_GENM_REPLICA_VIGILANCIA.Count == 0 ? 0 : l_GENM_REPLICA_VIGILANCIA[0].TotalVirtual;

            return Json(new { l_GENM_REPLICA_VIGILANCIA = l_GENM_REPLICA_VIGILANCIA, pageSize = pageSize });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarAGA(int objAnio, int page = 0, int pageSize = 10)
        {
            List<T_GENM_REPLICA_VIGILANCIA> l_GENM_REPLICA_VIGILANCIA = new T_GENM_REPLICA_VIGILANCIA_LN().prd_sel_pag_replica_pv(objAnio, page, pageSize);

            pageSize = l_GENM_REPLICA_VIGILANCIA.Count == 0 ? 0 : l_GENM_REPLICA_VIGILANCIA[0].TotalVirtual;

            return Json(new { l_GENM_REPLICA_VIGILANCIA = l_GENM_REPLICA_VIGILANCIA.Where(x => x.ID_COORDINACION_TECNICA == 48), pageSize = pageSize });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarNavAerea(int objAnio, int page = 0, int pageSize = 10)
        {
            List<T_GENM_REPLICA_VIGILANCIA> l_GENM_REPLICA_VIGILANCIA = new T_GENM_REPLICA_VIGILANCIA_LN().prd_sel_pag_replica_pv(objAnio, page, pageSize);

            pageSize = l_GENM_REPLICA_VIGILANCIA.Count == 0 ? 0 : l_GENM_REPLICA_VIGILANCIA[0].TotalVirtual;

            return Json(new { l_GENM_REPLICA_VIGILANCIA = l_GENM_REPLICA_VIGILANCIA.Where(x => x.ID_COORDINACION_TECNICA == 50), pageSize = pageSize });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarOperaciones(int objAnio, int page = 0, int pageSize = 10)
        {
            List<T_GENM_REPLICA_VIGILANCIA> l_GENM_REPLICA_VIGILANCIA = new T_GENM_REPLICA_VIGILANCIA_LN().prd_sel_pag_replica_pv(objAnio, page, pageSize);

            pageSize = l_GENM_REPLICA_VIGILANCIA.Count == 0 ? 0 : l_GENM_REPLICA_VIGILANCIA[0].TotalVirtual;

            return Json(new { l_GENM_REPLICA_VIGILANCIA = l_GENM_REPLICA_VIGILANCIA.Where(x => x.ID_COORDINACION_TECNICA == 51), pageSize = pageSize });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarAeronavegabilidad(int objAnio, int page = 0, int pageSize = 10)
        {
            List<T_GENM_REPLICA_VIGILANCIA> l_GENM_REPLICA_VIGILANCIA = new T_GENM_REPLICA_VIGILANCIA_LN().prd_sel_pag_replica_pv(objAnio, page, pageSize);

            pageSize = l_GENM_REPLICA_VIGILANCIA.Count == 0 ? 0 : l_GENM_REPLICA_VIGILANCIA[0].TotalVirtual;

            return Json(new { l_GENM_REPLICA_VIGILANCIA = l_GENM_REPLICA_VIGILANCIA.Where(x => x.ID_COORDINACION_TECNICA == 49), pageSize = pageSize });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveReplicaPV(T_GENM_REPLICA_VIGILANCIA oReplica)
        {
            oReplica.FEC_ACT = DateTime.Now;
            oReplica.FEC_REG = DateTime.Now;
            
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            
            try
            {
                DateTime hoy = DateTime.Now;
                int anio = hoy.Year;

                if (anio != DataUtil.ObjectToIntTryParse(oReplica.DESC_ANO))
                {
                    lista.Add("*", "No puede hacer replicas de años anteriores.");
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    oReplica.FEC_REG = Variables.FechaHoy;
                    oReplica.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GENM_REPLICA_VIGILANCIA_LN().prd_inserta_replica_pv(oReplica);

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
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveReplicaAGA(T_GENM_REPLICA_VIGILANCIA oReplica)
        {
            oReplica.FEC_ACT = DateTime.Now;
            oReplica.FEC_REG = DateTime.Now;

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                DateTime hoy = DateTime.Now;
                int anio = hoy.Year;

                if (anio != DataUtil.ObjectToIntTryParse(oReplica.DESC_ANO))
                {
                    lista.Add("*", "No puede hacer replicas de años anteriores.");
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    oReplica.FEC_REG = Variables.FechaHoy;
                    oReplica.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GENM_REPLICA_VIGILANCIA_LN().prd_inserta_replica_pv(oReplica);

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
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("IndexAGA")
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveReplicaNavAerea(T_GENM_REPLICA_VIGILANCIA oReplica)
        {
            oReplica.FEC_ACT = DateTime.Now;
            oReplica.FEC_REG = DateTime.Now;

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                DateTime hoy = DateTime.Now;
                int anio = hoy.Year;

                if (anio != DataUtil.ObjectToIntTryParse(oReplica.DESC_ANO))
                {
                    lista.Add("*", "No puede hacer replicas de años anteriores.");
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    oReplica.FEC_REG = Variables.FechaHoy;
                    oReplica.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GENM_REPLICA_VIGILANCIA_LN().prd_inserta_replica_pv(oReplica);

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
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("IndexNavArea")
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveReplicaAeronavegabilidad(T_GENM_REPLICA_VIGILANCIA oReplica)
        {
            oReplica.FEC_ACT = DateTime.Now;
            oReplica.FEC_REG = DateTime.Now;

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                DateTime hoy = DateTime.Now;
                int anio = hoy.Year;

                if (anio != DataUtil.ObjectToIntTryParse(oReplica.DESC_ANO))
                {
                    lista.Add("*", "No puede hacer replicas de años anteriores.");
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    oReplica.FEC_REG = Variables.FechaHoy;
                    oReplica.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GENM_REPLICA_VIGILANCIA_LN().prd_inserta_replica_pv(oReplica);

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
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("IndexAeronavegabilidad")
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveReplicaOperaciones(T_GENM_REPLICA_VIGILANCIA oReplica)
        {
            oReplica.FEC_ACT = DateTime.Now;
            oReplica.FEC_REG = DateTime.Now;

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                DateTime hoy = DateTime.Now;
                int anio = hoy.Year;

                if (anio != DataUtil.ObjectToIntTryParse(oReplica.DESC_ANO))
                {
                    lista.Add("*", "No puede hacer replicas de años anteriores.");
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    oReplica.FEC_REG = Variables.FechaHoy;
                    oReplica.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GENM_REPLICA_VIGILANCIA_LN().prd_inserta_replica_pv(oReplica);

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
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("IndexOperaciones")
            }, JsonRequestBehavior.AllowGet);

        }
    }
}
