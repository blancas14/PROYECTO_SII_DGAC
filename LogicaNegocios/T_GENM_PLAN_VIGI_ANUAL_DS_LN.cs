using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace LogicaNegocios
{
    public class T_GENM_PLAN_VIGI_ANUAL_DS_LN
    {
        public T_GENM_PLAN_VIGI_ANUAL_DS prd_sel_plan_vigi_anual_det_ds(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_sel_plan_vigi_anual_det_ds(o_T_Genm_Plan_Vigi_Anual_DS);
        }
        public Dictionary<string, object> prd_insert_plan_vigi_anual_ds(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_insert_plan_vigi_anual_ds(o_T_Genm_Plan_Vigi_Anual_DS);
        }
        public Dictionary<string, object> prd_act_plan_vigi_anual_ds(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_act_plan_vigi_anual_ds(o_T_Genm_Plan_Vigi_Anual_DS);
        }
        public Dictionary<string, object> prd_aprueba_plan_vigi_anual_ds(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, int Id_PorAprobar, int Id_Aprobado)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_aprueba_plan_vigi_anual_ds(o_T_Genm_Plan_Vigi_Anual_DS, Id_PorAprobar, Id_Aprobado);
        }
        public StringBuilder prd_sel_plan_vigi_anual_ds(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_sel_plan_vigi_anual_ds(o_T_Genm_Plan_Vigi_Anual_DS);
        }
        public StringBuilder prd_sel_plan_vigi_anual_edit_a(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, string XID_GIRO, string XID_HABILITACION, string XID_PERSONA_JURIDICA, bool flgCoordinador, int Id_Estado_PorAprobar = 0, string PersonaJuridica = "")
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_sel_plan_vigi_anual_edit_a(o_T_Genm_Plan_Vigi_Anual_DS, XID_GIRO, XID_HABILITACION, XID_PERSONA_JURIDICA, flgCoordinador, Id_Estado_PorAprobar, PersonaJuridica);
        }
        public StringBuilder prd_sel_plan_vigi_anual_ds_editable(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, bool flgCoordinador, int Id_Estado_PorAprobar = 0)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_sel_plan_vigi_anual_ds_editable(o_T_Genm_Plan_Vigi_Anual_DS, flgCoordinador, Id_Estado_PorAprobar);
        }
        public StringBuilder prd_sel_plan_vigi_anual_ds_inspec(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_sel_plan_vigi_anual_ds_inspec(o_T_Genm_Plan_Vigi_Anual_DS);
        }
        public List<T_GENM_PLAN_VIGI_ANUAL_DS> prd_lista_plan_anual_mes_aero(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, int NumPag, int CantRegxPag)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_lista_plan_anual_mes_aero(o_T_Genm_Plan_Vigi_Anual_DS, NumPag, CantRegxPag);
        }
        public List<T_GENM_PLAN_VIGI_ANUAL_DS> prd_lista_plan_anual_mes_ds(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, int NumPag, int CantRegxPag)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_lista_plan_anual_mes_ds(o_T_Genm_Plan_Vigi_Anual_DS, NumPag, CantRegxPag);
        }
        public T_GENM_PLAN_VIGI_ANUAL_DS prd_fil_plan_vigi_insp_mes_ds(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_fil_plan_vigi_insp_mes_ds(o_T_Genm_Plan_Vigi_Anual_DS);
        }
        public Dictionary<string, object> prd_act_estado_plan_anual_ds(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_act_estado_plan_anual_ds(o_T_Genm_Plan_Vigi_Anual_DS);
        }
        public List<T_GENM_PLAN_VIGI_ANUAL_DS> prd_sel_reprogra_plan_ds(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_sel_reprogra_plan_ds(o_T_Genm_Plan_Vigi_Anual_DS);
        }
        public List<T_GENM_USUARIO> prd_mail_insp_resp_emp_ds(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_mail_insp_resp_emp_ds(o_T_Genm_Plan_Vigi_Anual_DS);
        }
        public List<T_GENM_USUARIO> prd_sel_ct_coordi_tecni_ds(int In_Id_Coordinacion_Tecnica, int In_Id_Cargo)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_sel_ct_coordi_tecni_ds(In_Id_Coordinacion_Tecnica, In_Id_Cargo);
        }
        public List<T_GENM_USUARIO> prd_mail_insp_res_masi_emp_ds(int In_Id_Coordinacion_Tecnica, string In_Id_Persona_Juridica, string In_Id_Plan_Vigilancia)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_mail_insp_res_masi_emp_ds(In_Id_Coordinacion_Tecnica, In_Id_Persona_Juridica, In_Id_Plan_Vigilancia);
        }
        public StringBuilder prd_mensaje_reprogramacion_inspec(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, string NOMBRE_INSPECTOR, string COORDINACION_TECNICA)
        {
            o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_sel_det_plan_vigi_anual_ds(o_T_Genm_Plan_Vigi_Anual_DS);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Para la empresa :" + o_T_Genm_Plan_Vigi_Anual_DS.OBSERVACION_REPROGRAMADO);
            MailBody.Append(" se ha realizado una re programación con el estado de por aprobar <br><br> ");
            MailBody.Append("<br>- Giro :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_GIRO);
            MailBody.Append("<br>- Tipo de Inspección :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_INSPECCION);
            MailBody.Append("<br>- Mes :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_MES);
            MailBody.Append("<br>- Año :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_ANO);
            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Inspector <br>");
            MailBody.Append(NOMBRE_INSPECTOR + "<br>");
            MailBody.Append(COORDINACION_TECNICA + "<br>");

            return MailBody;
        }
        public StringBuilder prd_mensaje_reprogramacion_avsec_inspec(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, string NOMBRE_INSPECTOR, string COORDINACION_TECNICA, string DES_CIUDAD)
        {
            o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_sel_det_plan_vigi_anual_ds(o_T_Genm_Plan_Vigi_Anual_DS);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Para el Lugar :" + DES_CIUDAD);
            MailBody.Append(" se ha realizado una re programación con el estado de por aprobar <br><br> ");
            MailBody.Append("Para la empresa :" + o_T_Genm_Plan_Vigi_Anual_DS.OBSERVACION_REPROGRAMADO + " Giro : " + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_GIRO);            
            MailBody.Append("<br>- Tipo de Inspección :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_INSPECCION);
            MailBody.Append("<br>- Mes :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_MES);
            MailBody.Append("<br>- Año :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_ANO);
            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Inspector <br>");
            MailBody.Append(NOMBRE_INSPECTOR + "<br>");
            MailBody.Append(COORDINACION_TECNICA + "<br>");

            return MailBody;
        }
        public StringBuilder prd_mensaje_reprogramacion_navaerea_inspec(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, string NOMBRE_INSPECTOR, string COORDINACION_TECNICA)
        {
            o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_sel_per_juri_giro_navega(o_T_Genm_Plan_Vigi_Anual_DS);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Para la empresa :" + o_T_Genm_Plan_Vigi_Anual_DS.OBSERVACION_REPROGRAMADO);
            MailBody.Append(" se ha realizado una re programación con el estado de por aprobar <br><br> ");
            MailBody.Append("<br>- Giro :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_GIRO);
            MailBody.Append("<br>- Tipo de Inspección :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_INSPECCION);
            MailBody.Append("<br>- Mes :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_MES);
            MailBody.Append("<br>- Año :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_ANO);
            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Inspector <br>");
            MailBody.Append(NOMBRE_INSPECTOR + "<br>");
            MailBody.Append(COORDINACION_TECNICA + "<br>");

            return MailBody;
        }
        public StringBuilder prd_mensaje_reprogramacion_aerodromo_inspec(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, string NOMBRE_INSPECTOR, string COORDINACION_TECNICA)
        {
            o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_sel_per_juri_giro_navega(o_T_Genm_Plan_Vigi_Anual_DS);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Para la empresa :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_RAZON_SOCIAL);
            MailBody.Append(" se ha realizado una re programación con el estado de por aprobar <br><br> ");
            MailBody.Append("<br>- Giro :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_GIRO);
            MailBody.Append("<br>- Aerodromo :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_AERODROMO);
            MailBody.Append("<br>- Tipo de Inspección :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_INSPECCION);
            MailBody.Append("<br>- Mes :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_MES);
            MailBody.Append("<br>- Año :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_ANO);
            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Inspector <br>");
            MailBody.Append(NOMBRE_INSPECTOR + "<br>");
            MailBody.Append(COORDINACION_TECNICA + "<br>");

            return MailBody;
        }
        public StringBuilder prd_mensaje_reprogramacion(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, string NOMBRE_COORDINADOR, string COORDINACION_DESCRIPCION = "")
        {
            o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_sel_det_plan_vigi_anual_ds(o_T_Genm_Plan_Vigi_Anual_DS);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Para la empresa :" + o_T_Genm_Plan_Vigi_Anual_DS.OBSERVACION_REPROGRAMADO);
            MailBody.Append(" se ha realizado una re programación con el estado de aprobado <br><br> ");
            MailBody.Append("<br>- Giro :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_GIRO);
            MailBody.Append("<br>- Tipo de Inspección :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_INSPECCION);
            MailBody.Append("<br>- Mes :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_MES);
            MailBody.Append("<br>- Año :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_ANO);
            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Coordinador Técnico <br>");
            MailBody.Append(NOMBRE_COORDINADOR + "<br>");
            MailBody.Append("<br>" + COORDINACION_DESCRIPCION);

            return MailBody;
        }
        public StringBuilder prd_mensaje_reprogramacion_avsec(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, string NOMBRE_COORDINADOR, string COORDINACION_DESCRIPCION = "", string DES_CIUDAD = "")
        {
            o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_sel_det_plan_vigi_anual_ds(o_T_Genm_Plan_Vigi_Anual_DS);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Para el Lugar :" + DES_CIUDAD);            
            MailBody.Append(" se ha realizado una re programación con el estado de aprobado <br><br> ");
            MailBody.Append("Para la empresa :" + o_T_Genm_Plan_Vigi_Anual_DS.OBSERVACION_REPROGRAMADO + " Giro : " + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_GIRO);            
            MailBody.Append("<br>- Tipo de Inspección :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_INSPECCION);
            MailBody.Append("<br>- Mes :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_MES);
            MailBody.Append("<br>- Año :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_ANO);
            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Coordinador Técnico <br>");
            MailBody.Append(NOMBRE_COORDINADOR + "<br>");
            MailBody.Append("<br>" + COORDINACION_DESCRIPCION);

            return MailBody;
        }
        public StringBuilder prd_mensaje_reprogramacion_navaerea(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, string NOMBRE_COORDINADOR, string COORDINACION_DESCRIPCION = "")
        {
            o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_sel_per_juri_giro_navega(o_T_Genm_Plan_Vigi_Anual_DS);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Para la empresa :" + o_T_Genm_Plan_Vigi_Anual_DS.OBSERVACION_REPROGRAMADO);
            MailBody.Append(" se ha realizado una re-programación con el estado de aprobado <br><br> ");
            MailBody.Append("<br>- Giro :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_GIRO);
            MailBody.Append("<br>- Tipo de Inspección :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_INSPECCION);
            MailBody.Append("<br>- Mes :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_MES);
            MailBody.Append("<br>- Año :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_ANO);
            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Coordinador Técnico <br>");
            MailBody.Append(NOMBRE_COORDINADOR + "<br>");
            MailBody.Append("<br>" + COORDINACION_DESCRIPCION);

            return MailBody;
        }
        public StringBuilder prd_mensaje_reprogramacion_aerodromo(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, string NOMBRE_COORDINADOR, string COORDINACION_DESCRIPCION = "")
        {
            o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_sel_per_juri_giro_navega(o_T_Genm_Plan_Vigi_Anual_DS);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Para la empresa :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_RAZON_SOCIAL);
            MailBody.Append(" se ha realizado una re-programación con el estado de aprobado <br><br> ");
            MailBody.Append("<br>- Giro :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_GIRO);
            MailBody.Append("<br>- Aerodromo :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_AERODROMO);
            MailBody.Append("<br>- Tipo de Inspección :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_INSPECCION);
            MailBody.Append("<br>- Mes :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_MES);
            MailBody.Append("<br>- Año :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_ANO);
            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Coordinador Técnico <br>");
            MailBody.Append(NOMBRE_COORDINADOR + "<br>");
            MailBody.Append("<br>" + COORDINACION_DESCRIPCION);

            return MailBody;
        }
        public StringBuilder prd_mensaje_aprobado(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, string NOMBRE_COORDINADOR, string COORDINACION_DESCRIPCION = "")
        {
            o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_sel_det_plan_vigi_anual_ds(o_T_Genm_Plan_Vigi_Anual_DS);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Para la empresa :" + o_T_Genm_Plan_Vigi_Anual_DS.OBSERVACION_REPROGRAMADO);
            MailBody.Append(" se ha aprobado una inspección <br><br> ");
            MailBody.Append("<br>- Giro :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_GIRO);
            MailBody.Append("<br>- Tipo de Inspección :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_INSPECCION);
            MailBody.Append("<br>- Mes :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_MES);
            MailBody.Append("<br>- Año :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_ANO);
            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Coordinador Técnico <br>");
            MailBody.Append(NOMBRE_COORDINADOR + "<br>");
            MailBody.Append("<br>" + COORDINACION_DESCRIPCION);

            return MailBody;
        }
        public StringBuilder prd_mensaje_aprobado_avsec(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, string NOMBRE_COORDINADOR, string COORDINACION_DESCRIPCION = "", string DES_CIUDAD = "")
        {
            o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_sel_det_plan_vigi_anual_ds(o_T_Genm_Plan_Vigi_Anual_DS);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Para el Lugar :" + DES_CIUDAD);             
            MailBody.Append(" se ha aprobado una inspección <br><br> ");
            MailBody.Append("Para la Empresa :" + o_T_Genm_Plan_Vigi_Anual_DS.OBSERVACION_REPROGRAMADO + " Giro : " + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_GIRO);            
            MailBody.Append("<br>- Tipo de Inspección :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_INSPECCION);
            MailBody.Append("<br>- Mes :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_MES);
            MailBody.Append("<br>- Año :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_ANO);
            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Coordinador Técnico <br>");
            MailBody.Append(NOMBRE_COORDINADOR + "<br>");
            MailBody.Append("<br>" + COORDINACION_DESCRIPCION);

            return MailBody;
        }
        public StringBuilder prd_mensaje_aprobado_aerodromo(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, string NOMBRE_COORDINADOR, string COORDINACION_DESCRIPCION = "")
        {
            o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_sel_per_juri_giro_navega(o_T_Genm_Plan_Vigi_Anual_DS);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Para la empresa :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_RAZON_SOCIAL);
            MailBody.Append(" se ha aprobado una inspección <br><br> ");
            MailBody.Append("<br>- Giro :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_GIRO);
            MailBody.Append("<br>- Aerodromo :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_AERODROMO);
            MailBody.Append("<br>- Tipo de Inspección :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_INSPECCION);
            MailBody.Append("<br>- Mes :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_MES);
            MailBody.Append("<br>- Año :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_ANO);
            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Coordinador Técnico <br>");
            MailBody.Append(NOMBRE_COORDINADOR + "<br>");
            MailBody.Append("<br>" + COORDINACION_DESCRIPCION);

            return MailBody;
        }
        public StringBuilder prd_mensaje_aprobado_navaerea(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, string NOMBRE_COORDINADOR, string COORDINACION_DESCRIPCION = "")
        {
            o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_sel_per_juri_giro_navega(o_T_Genm_Plan_Vigi_Anual_DS);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Para la empresa :" + o_T_Genm_Plan_Vigi_Anual_DS.OBSERVACION_REPROGRAMADO);
            MailBody.Append(" se ha aprobado una inspección <br><br> ");
            MailBody.Append("<br>- Giro :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_GIRO);
            MailBody.Append("<br>- Tipo de Inspección :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_INSPECCION);
            MailBody.Append("<br>- Mes :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_MES);
            MailBody.Append("<br>- Año :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_ANO);
            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Coordinador Técnico <br>");
            MailBody.Append(NOMBRE_COORDINADOR + "<br>");
            MailBody.Append("<br>" + COORDINACION_DESCRIPCION);

            return MailBody;
        }
        public StringBuilder prd_mensaje_desaprobado(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, string NOMBRE_COORDINADOR, string COORDINACION_DESCRIPCION = "")
        {
            o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_sel_det_plan_vigi_anual_ds(o_T_Genm_Plan_Vigi_Anual_DS);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Para la empresa :" + o_T_Genm_Plan_Vigi_Anual_DS.OBSERVACION_REPROGRAMADO);
            MailBody.Append(" se ha desaprobado una inspección <br><br> ");
            MailBody.Append("<br>- Giro :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_GIRO);
            MailBody.Append("<br>- Tipo de Inspección :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_INSPECCION);
            MailBody.Append("<br>- Mes :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_MES);
            MailBody.Append("<br>- Año :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_ANO);
            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Coordinador Técnico <br>");
            MailBody.Append(NOMBRE_COORDINADOR + "<br>");
            MailBody.Append("<br>" + COORDINACION_DESCRIPCION);

            return MailBody;
        }
        public StringBuilder prd_mensaje_desaprobado_avsec(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, string NOMBRE_COORDINADOR, string COORDINACION_DESCRIPCION = "", string DES_CIUDAD = "")
        {
            o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_sel_det_plan_vigi_anual_ds(o_T_Genm_Plan_Vigi_Anual_DS);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Para el Lugar :" + DES_CIUDAD);            
            MailBody.Append(" se ha desaprobado una inspección <br><br> ");
            MailBody.Append("Para la Empresa :" + o_T_Genm_Plan_Vigi_Anual_DS.OBSERVACION_REPROGRAMADO + " Giro : " + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_GIRO);
            MailBody.Append("<br>- Tipo de Inspección :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_INSPECCION);
            MailBody.Append("<br>- Mes :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_MES);
            MailBody.Append("<br>- Año :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_ANO);
            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Coordinador Técnico <br>");
            MailBody.Append(NOMBRE_COORDINADOR + "<br>");
            MailBody.Append("<br>" + COORDINACION_DESCRIPCION);

            return MailBody;
        }
        public StringBuilder prd_mensaje_desaprobado_aerodromo(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, string NOMBRE_COORDINADOR, string COORDINACION_DESCRIPCION = "")
        {
            o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_sel_per_juri_giro_navega(o_T_Genm_Plan_Vigi_Anual_DS);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Para la empresa :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_RAZON_SOCIAL);
            MailBody.Append(" se ha desaprobado una inspección <br><br> ");
            MailBody.Append("<br>- Giro :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_GIRO);
            MailBody.Append("<br>- Aerodromo :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_AERODROMO);
            MailBody.Append("<br>- Tipo de Inspección :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_INSPECCION);
            MailBody.Append("<br>- Mes :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_MES);
            MailBody.Append("<br>- Año :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_ANO);
            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Coordinador Técnico <br>");
            MailBody.Append(NOMBRE_COORDINADOR + "<br>");
            MailBody.Append("<br>" + COORDINACION_DESCRIPCION);

            return MailBody;
        }
        public StringBuilder prd_mensaje_desaprobado_navaerea(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, string NOMBRE_COORDINADOR, string COORDINACION_DESCRIPCION = "")
        {
            o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_sel_per_juri_giro_navega(o_T_Genm_Plan_Vigi_Anual_DS);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Para la empresa :" + o_T_Genm_Plan_Vigi_Anual_DS.OBSERVACION_REPROGRAMADO);
            MailBody.Append(" se ha desaprobado una inspección <br><br> ");
            MailBody.Append("<br>- Giro :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_GIRO);
            MailBody.Append("<br>- Tipo de Inspección :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_INSPECCION);
            MailBody.Append("<br>- Mes :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_MES);
            MailBody.Append("<br>- Año :" + o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_ANO);
            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Coordinador Técnico <br>");
            MailBody.Append(NOMBRE_COORDINADOR + "<br>");
            MailBody.Append("<br>" + COORDINACION_DESCRIPCION);

            return MailBody;
        }
        public StringBuilder prd_mensaje_desaprobacion_masivo(string XID_GIRO, string XID_HABILITACION, string XID_PERSONA_JURIDICA, string NOMBRE, string DES_TIPO_INSPECCION)
        {
            Dictionary<string, object> result = new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_sel_plan_giro_emp_ds(XID_GIRO, XID_HABILITACION, XID_PERSONA_JURIDICA);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Se desaprobaron las inspecciones para <br><br> ");
            MailBody.Append("- Giro :" + result["GIRO"]);
            MailBody.Append("<br>- Razón Social :" + result["RAZON_SOCIAL"]);
            MailBody.Append("<br>- Tipo de Inspección :" + DES_TIPO_INSPECCION);
            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Coordinador Técnico <br>");
            MailBody.Append(NOMBRE);

            return MailBody;
        }
        public Dictionary<string, object> prd_reg_plan_anual_cont_base(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, int Cantidad)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_reg_plan_anual_cont_base(o_T_Genm_Plan_Vigi_Anual_DS, Cantidad);
        }

        public Dictionary<string, object> prd_valreg_inspec_avsec_mes(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, string XID_INSPECTOR)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_valreg_inspec_avsec_mes(o_T_Genm_Plan_Vigi_Anual_DS, XID_INSPECTOR);
        }
        

        public Dictionary<string, object> prd_reg_plan_anual_cont_ds(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, int Cantidad)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_reg_plan_anual_cont_ds(o_T_Genm_Plan_Vigi_Anual_DS, Cantidad);
        }

        public Dictionary<string, object> prd_inserta_InpeccionMasivaAvsec(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_inserta_InpeccionMasivaAvsec(o_T_Genm_Plan_Vigi_Anual_DS);
        }

        public Dictionary<string, object> prd_inserta_InpeccionMasivaAvsecCordi(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_inserta_InpeccionMasivaAvsecCordi(o_T_Genm_Plan_Vigi_Anual_DS);
        }

        public Dictionary<string, object> prd_act_plan_anual_des_tot_ds(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, int Id_Estado_Desaprobado)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_act_plan_anual_des_tot_ds(o_T_Genm_Plan_Vigi_Anual_DS, Id_Estado_Desaprobado);
        }

        public StringBuilder prd_sel_plan_giro_emp_ds(string XID_GIRO, string XID_HABILITACION, string XID_PERSONA_JURIDICA, string NOMBRE)
        {
            Dictionary<string, object> result = new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_sel_plan_giro_emp_ds(XID_GIRO, XID_HABILITACION, XID_PERSONA_JURIDICA);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Se solicita la verificación y aprobación  <br><br> ");
            MailBody.Append("- Giro :" + result["GIRO"]);
            MailBody.Append("<br>- Razón Social :" + result["RAZON_SOCIAL"]);
            
            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Inspector <br>");
            MailBody.Append(NOMBRE);

            return MailBody;
        }
        public StringBuilder prd_mensaje_aprovacion_masiva(string XID_GIRO, string XID_HABILITACION, string XID_PERSONA_JURIDICA, string NOMBRE)
        {
            Dictionary<string, object> result = new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_sel_plan_giro_emp_ds(XID_GIRO, XID_HABILITACION, XID_PERSONA_JURIDICA);

            StringBuilder MailBody = new StringBuilder();            
            MailBody.Append("Se aprobaron las inspecciones para <br><br> ");
            MailBody.Append("- Giro :" + result["GIRO"]);
            MailBody.Append("<br>- Razón Social :" + result["RAZON_SOCIAL"]);

            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Coordinador Técnico <br>");
            MailBody.Append(NOMBRE);

            return MailBody;
        }
        public StringBuilder prd_mensaje_aprobado_masivo_aerodromo(string XID_GIRO, string XID_AERODROMO, string XID_PERSONA_JURIDICA, string NOMBRE)
        {
            //Dictionary<string, object> result = new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_aprobar_navaer_masiv_ds(XID_GIRO, XID_AERODROMO, XID_PERSONA_JURIDICA);
            Dictionary<string, object> result = new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_aprobar_aga_masiv_ds(XID_GIRO, XID_AERODROMO, XID_PERSONA_JURIDICA);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Se aprobaron las inspecciones para <br><br> ");
            MailBody.Append("- Giro :" + result["GIRO"]);
            MailBody.Append("<br>- Razón Social :" + result["RAZON_SOCIAL"]);

            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Coordinador Técnico <br>");
            MailBody.Append(NOMBRE);

            return MailBody;
        }
        public StringBuilder prd_mensaje_aprovacion_masiva_avsec(int ID_CIUDAD, string XID_GIRO, string XID_HABILITACION, string XID_PERSONA_JURIDICA, string XID_COORDINACION_TECNICA, string NOMBRE)
        {
            Dictionary<string, object> result = new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_evaluar_avsec_masiv_ds(ID_CIUDAD, XID_GIRO, XID_HABILITACION, XID_PERSONA_JURIDICA, XID_COORDINACION_TECNICA);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Se aprobaron las inspecciones para la <br><br> ");
            MailBody.Append("- Ciudad :" + result["CIUDAD"]);
            MailBody.Append("<br>- Razón Social :" + result["RAZONSOCIAL"]);

            MailBody.Append("<br>");
            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Coordinador Técnico <br>");
            MailBody.Append(NOMBRE);

            return MailBody;
        }
        public StringBuilder prd_mensaje_notificacion_masiva_avsec(int ID_CIUDAD, string XID_GIRO, string XID_HABILITACION, string XID_PERSONA_JURIDICA, string XID_COORDINACION_TECNICA, string NOMBRE)
        {
            Dictionary<string, object> result = new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_evaluar_avsec_masiv_ds(ID_CIUDAD, XID_GIRO, XID_HABILITACION, XID_PERSONA_JURIDICA, XID_COORDINACION_TECNICA);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Se aprobaron las inspecciones para la <br><br> ");
            MailBody.Append("- Ciudad :" + result["CIUDAD"]);
            MailBody.Append("<br>- Razón Social :" + result["RAZONSOCIAL"]);

            MailBody.Append("<br>");
            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Coordinador Técnico <br>");
            MailBody.Append(NOMBRE);

            return MailBody;
        }
        public StringBuilder prd_mensaje_aprovacion_masiva_navaerea(string XID_GIRO, string XID_AERODROMO, string XID_PERSONA_JURIDICA, string NOMBRE)
        {
            Dictionary<string, object> result = new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_aprobar_navaer_masiv_ds(XID_GIRO, XID_AERODROMO, XID_PERSONA_JURIDICA);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Se aprobaron las inspecciones para <br><br> ");
            MailBody.Append("- Giro :" + result["GIRO"]);
            MailBody.Append("<br>- Razón Social :" + result["RAZON_SOCIAL"]);

            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Coordinador Técnico <br>");
            MailBody.Append(NOMBRE);

            return MailBody;
        }
        public StringBuilder prd_mensaje_notificacion_navaerea(string XID_GIRO, string XID_AERODROMO, string XID_PERSONA_JURIDICA, string NOMBRE)
        {
            Dictionary<string, object> result = new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_aprobar_navaer_masiv_ds(XID_GIRO, XID_AERODROMO, XID_PERSONA_JURIDICA);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Se solicita la verificación y aprobación  <br><br> ");
            MailBody.Append("- Giro :" + result["GIRO"]);
            MailBody.Append("<br>- Razón Social :" + result["RAZON_SOCIAL"]);

            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Inspector <br>");
            MailBody.Append(NOMBRE);

            return MailBody;
        }
        public StringBuilder prd_mensaje_desaprovacion_masiva_avsec(int ID_CIUDAD, string XID_GIRO, string XID_HABILITACION, string XID_PERSONA_JURIDICA, string XID_COORDINACION_TECNICA, string NOMBRE, string TIPO_INSPECCION)
        {

            Dictionary<string, object> result = new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_evaluar_avsec_notifi_ds(ID_CIUDAD, XID_GIRO, XID_HABILITACION, XID_PERSONA_JURIDICA, XID_COORDINACION_TECNICA);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Se desaprobaron las inspecciones para la <br><br> ");
            MailBody.Append("- Ciudad :" + result["CIUDAD"]);
            MailBody.Append("<br>- Razón Social :" + result["RAZONSOCIAL"]);
            MailBody.Append("<br>- Tipo de Inspección :" + TIPO_INSPECCION);
            MailBody.Append("<br>");
            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Coordinador Técnico <br>");
            MailBody.Append(NOMBRE);

            return MailBody;
        }
        public StringBuilder prd_mensaje_desaprovacion_masiva_navaerea(string XID_GIRO, string XID_AERODROMO, string XID_PERSONA_JURIDICA, string NOMBRE, string TIPO_INSPECCION)
        {
            Dictionary<string, object> result = new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_aprobar_navaer_masiv_ds(XID_GIRO, XID_AERODROMO, XID_PERSONA_JURIDICA);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Se desaprobaron las inspecciones para <br><br> ");
            MailBody.Append("- Giro :" + result["GIRO"]);
            MailBody.Append("<br>- Razón Social :" + result["RAZON_SOCIAL"]);
            MailBody.Append("<br>- Tipo de Inspección :" + TIPO_INSPECCION);
            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Coordinador Técnico <br>");
            MailBody.Append(NOMBRE);

            return MailBody;
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_emp_giro_por_lugar_avsec_a(string XCIUDAD, string XID_COORDINACION_TECNICA, string In_Id_Persona_Juridica, string In_Id_Giro, string In_Id_Habilitacion)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_emp_giro_por_lugar_avsec_a(XCIUDAD, XID_COORDINACION_TECNICA, In_Id_Persona_Juridica, In_Id_Giro, In_Id_Habilitacion);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_emp_giro_por_lugar_avsec(string XCIUDAD, string XID_COORDINACION_TECNICA)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_emp_giro_por_lugar_avsec(XCIUDAD, XID_COORDINACION_TECNICA);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_emp_giro_por_lugar_avsec_Reporte(string XCIUDAD, string XID_COORDINACION_TECNICA)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_emp_giro_por_lugar_avsec_Reporte(XCIUDAD, XID_COORDINACION_TECNICA);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_empresas_avsec_report(string XID_COORDINACION_TECNICA)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_empresas_avsec_report(XID_COORDINACION_TECNICA);
        }
        public List<T_GENM_INSPECTOR> prd_inpectores_reporte_General(string XID_COORDINACION_TECNICA)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_inpectores_reporte_General(XID_COORDINACION_TECNICA);
        }

        public T_GENM_PLAN_VIGI_ANUAL_DS prd_sel_plan_vig_anu_avse_ds(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_sel_plan_vig_anu_avse_ds(o_T_Genm_Plan_Vigi_Anual_DS);
        }

        public List<T_GEND_PER_JUR_CIUDA_GIRO_AVSE> prd_emp_mes_por_lugar_avsec(string XANIO, string XMES, string XCIUDAD, string XINSPECTOR, string XID_COORDINACION_TECNICA)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_emp_mes_por_lugar_avsec(XANIO, XMES, XCIUDAD, XINSPECTOR, XID_COORDINACION_TECNICA);
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_emp_gir_x_lug_avsec_insp(string XCIUDAD, string XID_COORDINACION_TECNICA, string XID_INSPECTOR, int DESCRIPCION_ANO)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_emp_gir_x_lug_avsec_insp(XCIUDAD, XID_COORDINACION_TECNICA, XID_INSPECTOR, DESCRIPCION_ANO);
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_gir_lug_avsec_insp(string XCIUDAD, string XID_COORDINACION_TECNICA, string XID_INSPECTOR, int DESCRIPCION_ANO, int XIDMES)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_gir_lug_avsec_insp(XCIUDAD, XID_COORDINACION_TECNICA, XID_INSPECTOR, DESCRIPCION_ANO, XIDMES);
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_gir_lug_avsec_insp_plan(string XCIUDAD, string XID_COORDINACION_TECNICA, string XID_INSPECTOR, int DESCRIPCION_ANO)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_gir_lug_avsec_insp_plan(XCIUDAD, XID_COORDINACION_TECNICA, XID_INSPECTOR, DESCRIPCION_ANO);
        }

        public T_GENM_PLAN_VIGI_ANUAL_DS prd_sel_plaviganu_avse_masivo(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_sel_plaviganu_avse_masivo(o_T_Genm_Plan_Vigi_Anual_DS);
        }
        public Dictionary<string, object> prd_aprueba_plan_vig_anu_avsec(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, int Id_PorAprobar, int Id_Aprobado)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_aprueba_plan_vig_anu_avsec(o_T_Genm_Plan_Vigi_Anual_DS, Id_PorAprobar, Id_Aprobado);
        }
        public T_GENM_PLAN_VIGI_ANUAL_DS prd_sel_per_juri_giro_navega(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_sel_per_juri_giro_navega(o_T_Genm_Plan_Vigi_Anual_DS);
        }
        public List<T_GENM_USUARIO> prd_mail_insp_res_masi_avsec(int In_Id_Coordinacion_Tecnica, string XID_PERSONA_JURIDICA)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_mail_insp_res_masi_avsec(In_Id_Coordinacion_Tecnica, XID_PERSONA_JURIDICA);
        }
        public Dictionary<string, object> prd_act_plan_anu_desa_tot_avse(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, int Id_Estado_Desaprobado)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_act_plan_anu_desa_tot_avse(o_T_Genm_Plan_Vigi_Anual_DS, Id_Estado_Desaprobado);
        }
        public StringBuilder prd_sel_notif_cord_aerodromo(string XID_GIRO, string XID_HABILITACION, string XID_PERSONA_JURIDICA, string XID_AERODROMO, string XID_HELIPUERTO, string NOMBRE)
        {
            Dictionary<string, object> result = new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_sel_noti_insp_to_cord_aero(XID_GIRO, XID_HABILITACION, XID_PERSONA_JURIDICA, XID_AERODROMO, XID_HELIPUERTO);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Se solicita la verificación y aprobación  <br><br> ");
            MailBody.Append("- Giro :" + result["GIRO"]);
            MailBody.Append("<br>- Razón Social :" + result["RAZON_SOCIAL"]);
            MailBody.Append("<br>- Aeródromo :" + result["AERODROMO"]);

            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Inspector <br>");
            MailBody.Append(NOMBRE);

            return MailBody;
        }
        public List<T_GENM_USUARIO> prd_sel_usuario_inspector(int In_Id_Coordinacion_Tecnica, int In_Id_Cargo, string XID_PERSONA_JURIDICA)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_sel_usuario_inspector(In_Id_Coordinacion_Tecnica, In_Id_Cargo, XID_PERSONA_JURIDICA);
        }
        public StringBuilder prd_sel_notif_inspector_aerodromo(string XID_GIRO, string XID_HABILITACION, string XID_PERSONA_JURIDICA, string XID_AERODROMO, string XID_HELIPUERTO, string XID_PPLAN_VIGILANCIA_DS, string ANO, string NOMBRE)
        {
            Dictionary<string, object> result = new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_sel_noti_cord_to_insp_aero(XID_GIRO, XID_HABILITACION, XID_PERSONA_JURIDICA, XID_AERODROMO, XID_HELIPUERTO, XID_PPLAN_VIGILANCIA_DS, ANO);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Se aprobaron las inspecciones   <br><br> ");
            MailBody.Append("- Giro :" + result["GIRO"]);
            MailBody.Append("<br>- Razón Social :" + result["RAZON_SOCIAL"]);
            MailBody.Append("<br>- Aeródromo :" + result["AERODROMO"]);
            MailBody.Append("<br>- Mes(es) :" + result["MESES"]);

            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Coordinador <br>");
            MailBody.Append(NOMBRE);

            return MailBody;
        }

        public T_GENM_PLAN_VIGI_ANUAL_DS prd_select_inspeccion_ds(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_select_inspeccion_ds(o_T_Genm_Plan_Vigi_Anual_DS);
        }

        public T_GENM_PLAN_VIGI_ANUAL_DS prd_select_inspeccion_ds_Aerodromo_Nav(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_select_inspeccion_ds_Aerodromo_Nav(o_T_Genm_Plan_Vigi_Anual_DS);
        }
        public T_GENM_PLAN_VIGI_ANUAL_DS prd_select_inspeccion_ds_Aerodromo_Nav_Inspector(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_select_inspeccion_ds_Aerodromo_Nav_Inspector(o_T_Genm_Plan_Vigi_Anual_DS);
        }
        public T_GENM_PLAN_VIGI_ANUAL_DS prd_select_inspeccion_ds_Avsec(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_select_inspeccion_ds_Avsec(o_T_Genm_Plan_Vigi_Anual_DS);
        }

        public T_GENM_PLAN_VIGI_ANUAL_DS prd_select_inspeccion_ds_Avsec_Inspector(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_select_inspeccion_ds_Avsec_Inspector(o_T_Genm_Plan_Vigi_Anual_DS);
        }

        public T_GENM_PLAN_VIGI_ANUAL_DS prd_select_inspeccion_insp_ds(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_select_inspeccion_insp_ds(o_T_Genm_Plan_Vigi_Anual_DS);
        }
        
        public T_GENM_PLAN_VIGI_ANUAL_DS prd_select_inspeccion_Admin(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_select_inspeccion_Admin(o_T_Genm_Plan_Vigi_Anual_DS);
        }

        public Dictionary<string, object> prd_reg_plan_air_cont_base(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, int Cantidad)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_reg_plan_air_cont_base(o_T_Genm_Plan_Vigi_Anual_DS, Cantidad);
        }

        public Dictionary<string, object> prd_reg_plan_ope_cont_base(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, int Cantidad)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_reg_plan_ope_cont_base(o_T_Genm_Plan_Vigi_Anual_DS, Cantidad);
        }

        public int prd_get_tipo_susp_pv(string In_Id_Plan_Vigilancia, string In_Id_Persona_Juridica, string In_Id_Giro, string In_Id_Habilitacion, string In_Id_Mes)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_get_tipo_susp_pv(In_Id_Plan_Vigilancia, In_Id_Persona_Juridica, In_Id_Giro, In_Id_Habilitacion, In_Id_Mes);
        }
        //public T_GENM_PLAN_VIGI_ANUAL_DS prd_select_inspeccion_Admin(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        //{
        //    return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_select_inspeccion_Admin(o_T_Genm_Plan_Vigi_Anual_DS);
        //}

        public List<T_GENM_PLAN_VIGI_ANUAL_DS> prd_list_insp_x_cumplir_ds(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_list_insp_x_cumplir_ds(o_T_Genm_Plan_Vigi_Anual_DS);
        }

        public List<T_GENM_PLAN_VIGI_ANUAL_DS> prd_list_insp_pv_ds(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_list_insp_pv_ds(o_T_Genm_Plan_Vigi_Anual_DS);
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_emp_discrep_avsec(string Id_Plan_Vigilancia, string Id_Ciudad, string Id_Giro)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_emp_discrep_avsec(Id_Plan_Vigilancia, Id_Ciudad, Id_Giro);
        }

        public Dictionary<string, object> prd_aprueba_pv_masiva_ds(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, int Id_PorAprobar, int Id_Aprobado)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_aprueba_pv_masiva_ds(o_T_Genm_Plan_Vigi_Anual_DS, Id_PorAprobar, Id_Aprobado);
        }

        public List<T_GENM_USUARIO> prd_mail_insp_res_masivo(int In_Id_Coordinacion_Tecnica)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_mail_insp_res_masivo(In_Id_Coordinacion_Tecnica);
        }
                
        public T_GENM_PLAN_VIGI_ANUAL_DS prd_mail_inspector_x_ct(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_mail_inspector_x_ct(o_T_Genm_Plan_Vigi_Anual_DS);
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_empresas_avsec_ct( string XID_COORDINACION_TECNICA, string Id_Plan_Vigilancia)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_empresas_avsec_ct(XID_COORDINACION_TECNICA, Id_Plan_Vigilancia);
        }

        public StringBuilder prd_sel_plan_vigi_anual_ds_editable_insp(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, bool flgCoordinador, bool Id_Check_Inspector, int Id_Estado_PorAprobar = 0)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_sel_plan_vigi_anual_ds_editable_insp(o_T_Genm_Plan_Vigi_Anual_DS, flgCoordinador, Id_Check_Inspector, Id_Estado_PorAprobar);
        }

        public Dictionary<string, object> prd_inserta_aprobacion_masiva(XElement xEleInspecciones)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_inserta_aprobacion_masiva(xEleInspecciones);
        }

        public Dictionary<string, object> prd_inserta_desaprueba_masiva(XElement xEleInspecciones)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_inserta_desaprueba_masiva(xEleInspecciones);
        }

        public T_GENM_PLAN_VIGI_ANUAL_DS prd_sel_insp_aerodro_admin(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_sel_insp_aerodro_admin(o_T_Genm_Plan_Vigi_Anual_DS);
        }

        public List<T_GENM_GIRO> prd_emp_giro_discrep_avsec(string Id_Plan_Vigilancia, string Id_Ciudad)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_emp_giro_discrep_avsec(Id_Plan_Vigilancia, Id_Ciudad);
        }
        public Dictionary<string, object> prd_desaprueba_masiva_avs(XElement xEleInspecciones)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_desaprueba_masiva_avs(xEleInspecciones);
        }
        public List<T_GENM_USUARIO> prd_mail_insp_financiera(int In_Id_Coordinacion_Tecnica)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_mail_insp_financiera(In_Id_Coordinacion_Tecnica);
        }
        public T_GENM_PLAN_VIGI_ANUAL_DS prd_get_programacion_base(T_GENM_PLAN_VIGI_ANUAL_DS o_Vigilancia_RBS)
        {
            return new T_GENM_PLAN_VIGI_ANUAL_DS_DA().prd_get_programacion_base(o_Vigilancia_RBS);
        }
    }
}
