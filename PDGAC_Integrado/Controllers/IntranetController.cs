using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class IntranetController : baseController
    {
        [UserSystem]
        public ActionResult PersonalAeronauticoIntranet()
        {
            T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_buscar_personal_aeronautico();

            if (VariablesWeb.oT_Genm_Personal != null)
            {
                o_GENM_PERSONAL_AERONAUTICO.APELLIDOS = VariablesWeb.oT_Genm_Personal.APELLIDOS;
                o_GENM_PERSONAL_AERONAUTICO.NOMBRE_COMPLETO = VariablesWeb.oT_Genm_Personal.NOMBRE_COMPLETO;
                o_GENM_PERSONAL_AERONAUTICO.NUMERO_DOCUMENTO = VariablesWeb.oT_Genm_Personal.NUMERO_DOCUMENTO;
                o_GENM_PERSONAL_AERONAUTICO.ID_TIPO_DOCUMENTO = VariablesWeb.oT_Genm_Personal.ID_TIPO_DOCUMENTO;
                o_GENM_PERSONAL_AERONAUTICO.ID_PERSONA_JURIDICA = VariablesWeb.oT_Genm_Personal.ID_PERSONA_JURIDICA;
                o_GENM_PERSONAL_AERONAUTICO.ID_TIPO_FUNCION = VariablesWeb.oT_Genm_Personal.ID_TIPO_FUNCION;
            }

            return View(o_GENM_PERSONAL_AERONAUTICO);
        }

        [UserSystem]
        public ActionResult ListarPersonalAeronautico(T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO, int page = 0, int pageSize = 10)
        {
            Session["oT_Genm_Personal"] = o_GENM_PERSONAL_AERONAUTICO;

            List<T_GENM_PERSONAL_AERONAUTICO> l_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_pagina_personal_aeronautico(o_GENM_PERSONAL_AERONAUTICO, page, pageSize);

            pageSize = l_GENM_PERSONAL_AERONAUTICO.Count == 0 ? 0 : l_GENM_PERSONAL_AERONAUTICO[0].TotalVirtual;

            return Json(new { TOTAL = pageSize, DATA = l_GENM_PERSONAL_AERONAUTICO }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult ConsultaLicenciasHabilitaciones(string XID_PERSONAL_AERONAUTICO, string XNUMERO_DOCUMENTO)
        {
            T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_sel_rpt_licencia_hab(XID_PERSONAL_AERONAUTICO);
            o_GENM_PERSONAL_AERONAUTICO.XID_PERSONAL_AERONAUTICO = XID_PERSONAL_AERONAUTICO;
            o_GENM_PERSONAL_AERONAUTICO.XNUMERO_DOCUMENTO = XNUMERO_DOCUMENTO;

            return View(o_GENM_PERSONAL_AERONAUTICO);
        }

        [UserSystem]
        public ActionResult EmpresaAeronauticaIntranet()
        {

            BEReportePersonaJuridica o_BEPersonaJuridica = new BEReportePersonaJuridica();
            o_BEPersonaJuridica = new T_GENM_PERSONA_JURIDICA_LN().prd_select_prepara_reporte_pj();

            o_BEPersonaJuridica.T_Genm_Giro = new T_GENM_GIRO_LN().prd_sel_giro_cert();


            return View(o_BEPersonaJuridica);
        }


        [UserSystem]
        public ActionResult VerListaEmpresaIntranet()
        {
            return View();
        }

        [UserSystem]
        public ActionResult ListarEmpresaAeronautica(T_GENM_PERSONA_JURIDICA o_GENM_PERSONA_JURIDICA, int page = 0, int pageSize = 10)
        {
            List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_pagina_empresa_aeronautica(o_GENM_PERSONA_JURIDICA, page, pageSize);

            pageSize = l_GENM_PERSONA_JURIDICA.Count == 0 ? 0 : l_GENM_PERSONA_JURIDICA[0].TotalVirtual;

            return Json(new { TOTAL = pageSize, DATA = l_GENM_PERSONA_JURIDICA }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpGet]
        public ActionResult PlanVigilanciaIntranet()
        {

            BEReporteVigilancia o_BEReporteVigilancia = new BEReporteVigilancia();

            T_GENM_PLAN_VIGILANCIA_DS t_Genm_Plan_Vigilancia = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_select_reporte_admin();


            o_BEReporteVigilancia.l_T_Genm_Giro = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_Get_Giro_Emp_Insp();

            List<int> l_coordinaciontecnica = new List<int>();

            l_coordinaciontecnica.Add((int)EnumCoordinacionTecnica.Aeronavegavilidad);
            l_coordinaciontecnica.Add((int)EnumCoordinacionTecnica.Operaciones);

            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = t_Genm_Plan_Vigilancia.l_T_Genm_Coordinacion_Tecnica;

            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica.Where(p => l_coordinaciontecnica.Any(cord => cord == p.ID_COORDINACION_TECNICA)).ToList();

            o_BEReporteVigilancia.l_T_Mae_Estado_Plan_Vigi_Anual = t_Genm_Plan_Vigilancia.l_T_Mae_Estado_Plan_Vigi_Anual;

            o_BEReporteVigilancia.l_T_Mae_Mes = new T_MAE_MES_LN().prd_select_mes();

            o_BEReporteVigilancia.l_T_Mae_Ano = new T_MAE_ANO_LN().prd_cb_Ano();

            string anio_actual = DateTime.Now.Year.ToString();

            List<T_MAE_ANO> l_Anio = new List<T_MAE_ANO>();

            l_Anio = o_BEReporteVigilancia.l_T_Mae_Ano.Where(p => p.DESCRIPCION == anio_actual).ToList();

            o_BEReporteVigilancia.l_T_Mae_Ano_Idx = l_Anio[0].XANO;

            var mes_pa = DateTime.Now.Month.ToString();


            o_BEReporteVigilancia.l_T_Genm_Mes_Id_Inicio = 1;
            o_BEReporteVigilancia.l_T_Genm_Mes_Id_Fin = Convert.ToInt32(mes_pa);


            return View(o_BEReporteVigilancia);
        }

        [UserSystem]
        public ActionResult AeronavesAccidentadasIntranet()
        {
            BEReporteParqueAereo o_BEParqueAereo = new BEReporteParqueAereo();
            o_BEParqueAereo = new T_GENM_BANDEJA_LN().prd_sel_prepara_rpt_pa_admin();

            List<T_MAE_ANO> Lmae_ano = new List<T_MAE_ANO>();
            var mes_pa = DateTime.Now.Month.ToString();
            Lmae_ano = new T_MAE_ANO_LN().prd_pagina_Ano("");

            o_BEParqueAereo.XANO = o_BEParqueAereo.T_Mae_Ano.First().ID_ANO.ToString();
            o_BEParqueAereo.XMES = mes_pa.ToString();


            return View(o_BEParqueAereo);
        }

        [UserSystem]
        [HttpGet]
        public ActionResult IndexAeronavegabilidad()
        {

            BEReporteVigilancia o_BEReporteVigilancia = new BEReporteVigilancia();

            T_GENM_PLAN_VIGILANCIA_DS t_Genm_Plan_Vigilancia = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_select_reporte_admin();


            o_BEReporteVigilancia.l_T_Genm_Giro = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_Get_Giro_Emp_Insp();

            var air = (int)EnumCoordinacionTecnica.Aeronavegavilidad;
            var ope = (int)EnumCoordinacionTecnica.Operaciones;

            ViewData["air"] = CShrapEncryption.EncryptString(air.ToString(), VariablesWeb.AuthKey);
            ViewData["ope"] = CShrapEncryption.EncryptString(ope.ToString(), VariablesWeb.AuthKey);

            string airx = CShrapEncryption.EncryptString(air.ToString(), VariablesWeb.AuthKey);
            string opex = CShrapEncryption.EncryptString(ope.ToString(), VariablesWeb.AuthKey);

            List<string> l_coordinaciontecnica = new List<string>();
            l_coordinaciontecnica.Add(airx);
            l_coordinaciontecnica.Add(opex);

            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = t_Genm_Plan_Vigilancia.l_T_Genm_Coordinacion_Tecnica;

            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica.Where(p => l_coordinaciontecnica.Any(cord => cord == p.XCOORDINACIONTECNICA)).ToList();
            
            o_BEReporteVigilancia.l_T_Mae_Mes = new T_MAE_MES_LN().prd_select_mes();

            o_BEReporteVigilancia.l_T_Mae_Estado_Discrepancia = new T_MAE_ESTADO_DISCREPANCIA_DS_LN().prd_sel_estado_discrep_ds();


            return View(o_BEReporteVigilancia);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult DiscrepanciasPV(string Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, string Id_Coordinacion_Tecnica, string In_Numero_Oficio, int In_Tipo_Reporte, string Id_Tipo_Actividad, string Id_Estado, bool Id_Chk_Estado = true)
        {
            bool rpta = false;
            string message = string.Empty;
            StringBuilder Str = new StringBuilder();
            StringBuilder Strbase = new StringBuilder();
            try
            {
                int coordinacion_tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica.Trim(), VariablesWeb.AuthKey));

                string Id_Chkbox_Estado = Convert.ToInt16(Id_Chk_Estado).ToString();

                if (coordinacion_tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || coordinacion_tecnica == (int)EnumCoordinacionTecnica.Operaciones)
                {

                    if (In_Tipo_Reporte == (int)EnumTipoReporteInspeccionPV.INSPECCION_NORMAL)
                    {
                        rpta = true;
                        Str = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptSeguimientoInspeccion(Id_Plan_Vigilancia_DS, Id_Persona_Juridica, In_Numero_Oficio, Id_Tipo_Actividad, Id_Estado, Id_Chkbox_Estado);
                    }
                    else
                    {
                        rpta = true;
                        Str = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptSeguimientoInspeccionBase(Id_Plan_Vigilancia_DS, Id_Persona_Juridica, In_Numero_Oficio, Id_Tipo_Actividad, Id_Estado, Id_Chkbox_Estado);
                    }
                }
                else if (coordinacion_tecnica == (int)EnumCoordinacionTecnica.NavegacionAerea)
                {

                    List<int> l_Id_Persona_Juridica = new List<int>();
                    List<int> l_Id_Aerodromo = new List<int>();
                    foreach (string obj in Id_Persona_Juridica.Split(','))
                    {
                        var itemValue = CShrapEncryption.DecryptString(obj.Split('^')[0], VariablesWeb.AuthKey);
                        var itemValue2 = CShrapEncryption.DecryptString(obj.Split('^')[1], VariablesWeb.AuthKey);

                        l_Id_Persona_Juridica.Add(Convert.ToInt32(itemValue));
                        l_Id_Aerodromo.Add(Convert.ToInt32(itemValue2));
                    }


                    rpta = true;
                    Str = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptSeguimientoInspeccionNav(Id_Plan_Vigilancia_DS, String.Join(",", l_Id_Persona_Juridica), String.Join(",", l_Id_Aerodromo), In_Numero_Oficio, Id_Estado,Id_Chkbox_Estado,0);
                }
                else if (coordinacion_tecnica == (int)EnumCoordinacionTecnica.AVSEC)
                {
                    rpta = true;
                    Str = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptSeguimientoInspeccionAvsec(Id_Plan_Vigilancia_DS, Id_Persona_Juridica, In_Numero_Oficio, Id_Estado);
                }
                else if (coordinacion_tecnica == (int)EnumCoordinacionTecnica.Aerodromos)
                {
                    List<int> l_Id_Persona_Juridica = new List<int>();
                    List<int> l_Id_Aerodromo = new List<int>();
                    foreach (string obj in Id_Persona_Juridica.Split(','))
                    {
                        var itemValue = CShrapEncryption.DecryptString(obj.Split('^')[0], VariablesWeb.AuthKey);
                        var itemValue2 = CShrapEncryption.DecryptString(obj.Split('^')[1], VariablesWeb.AuthKey);

                        l_Id_Persona_Juridica.Add(Convert.ToInt32(itemValue));
                        l_Id_Aerodromo.Add(Convert.ToInt32(itemValue2));
                    }


                    rpta = true;
                    Str = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptSeguimientoInspeccionNavAerdro(Id_Plan_Vigilancia_DS, String.Join(",", l_Id_Persona_Juridica), String.Join(",", l_Id_Aerodromo), In_Numero_Oficio, Id_Estado, Id_Chkbox_Estado);
                }
                else
                {

                    rpta = true;
                    Str = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptSeguimientoInspeccion(Id_Plan_Vigilancia_DS, Id_Persona_Juridica, In_Numero_Oficio, Id_Tipo_Actividad, Id_Estado, Id_Chkbox_Estado);
                }
            }
            catch (Exception e)
            {
                message = e.Message;
            }
            return Json(new { rpta = rpta, message = message, Str = Str.ToString().Trim() }, JsonRequestBehavior.AllowGet);
        }


    }
}
