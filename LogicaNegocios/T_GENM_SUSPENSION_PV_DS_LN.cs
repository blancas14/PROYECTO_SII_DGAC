using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_SUSPENSION_PV_DS_LN
    {
        public Dictionary<string, object> prd_inserta_suspension_pv(T_GENM_SUSPENSION_PV_DS o_TGENM_REGISTRADOR_VUELO)
        {
            return new T_GENM_SUSPENSION_PV_DS_DA().prd_inserta_suspension_pv(o_TGENM_REGISTRADOR_VUELO);
        }
        public Dictionary<string, object> prd_actualiza_suspension_pv(T_GENM_SUSPENSION_PV_DS o_TGENM_REGISTRADOR_VUELO)
        {
            return new T_GENM_SUSPENSION_PV_DS_DA().prd_actualiza_suspension_pv(o_TGENM_REGISTRADOR_VUELO);
        }
        public List<T_GENM_SUSPENSION_PV_DS> prd_sel_insp_susp_pv(string INSPECTOR)
        {
            return new T_GENM_SUSPENSION_PV_DS_DA().prd_sel_insp_susp_pv(INSPECTOR);
        }
        public List<T_GENM_SUSPENSION_PV_DS> prd_sel_det_insp_susp_pv(string INSPECTOR, string PERSONA_JURIDICA)
        {
            return new T_GENM_SUSPENSION_PV_DS_DA().prd_sel_det_insp_susp_pv(INSPECTOR, PERSONA_JURIDICA);
        }
        public T_GENM_SUSPENSION_PV_DS prd_sel_det_susp_pv(T_GENM_SUSPENSION_PV_DS o_T_GENM_SUSPENSION_PV_DS)
        {
            return new T_GENM_SUSPENSION_PV_DS_DA().prd_sel_det_susp_pv(o_T_GENM_SUSPENSION_PV_DS);
        }
        public Dictionary<string, object> prd_actualiza_susp_plan_vigi(T_GENM_SUSPENSION_PV_DS o_TGENM_REGISTRADOR_VUELO)
        {
            return new T_GENM_SUSPENSION_PV_DS_DA().prd_actualiza_susp_plan_vigi(o_TGENM_REGISTRADOR_VUELO);
        }
        public StringBuilder prd_correo_suspension_pv(string Id_Suspension_PV, string nombre_completo, string cargo, string saludo, string area, string title)
        {
            T_GENM_SUSPENSION_PV_DS o_T_Genm_Suspension_PV_DS = new T_GENM_SUSPENSION_PV_DS();
            o_T_Genm_Suspension_PV_DS.XID_SUSPENSION_PV_DS = Id_Suspension_PV;
            o_T_Genm_Suspension_PV_DS = new T_GENM_SUSPENSION_PV_DS_DA().prd_sel_det_susp_pv(o_T_Genm_Suspension_PV_DS);

           

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append(saludo +" se comunica que la siguiente empresa " + title +".<br><br> ");
            MailBody.Append("<table border=1>");
            MailBody.Append("<tr style='background:#8DB3E2'>");
            MailBody.Append("<th><p><b>EMPRESA</b></p></th>");
            MailBody.Append("<th><p><b>GIRO</b></p></th>");
            MailBody.Append("<th><p><b>HABILITACIÓN</b></p></th>");
            MailBody.Append("<th><p><b>FECHA SUSPENSIÓN</b></p></th>");
            MailBody.Append("<th><p><b>TIPO SUSPENSIÓN</b></p></th>");
            MailBody.Append("<th><p><b>MOTIVO</b></p></th>");
            MailBody.Append("</tr>");

            MailBody.Append("<tr>");            
            MailBody.Append("<td><p>" + o_T_Genm_Suspension_PV_DS.XRAZONSOCIAL + "</p></td>");
            MailBody.Append("<td><p>" + o_T_Genm_Suspension_PV_DS.DESCRIPCION_GIRO +"</p></td>");
            MailBody.Append("<td><p><center>" + o_T_Genm_Suspension_PV_DS.DESCRIPCION_HABILITACION + "</center></p></td>");
            MailBody.Append("<td><p><center>" + Convert.ToDateTime(o_T_Genm_Suspension_PV_DS.FECHA_SUSPENSION).ToString("dd'/'MM'/'yyyy") + "</center></p></td>");
            MailBody.Append("<td><p><center>" + o_T_Genm_Suspension_PV_DS.DESCRIPCION_TIPO_DOCUMENTO + "</center></p></td>");
            MailBody.Append("<td><p>" + o_T_Genm_Suspension_PV_DS.MOTIVO + "</p></td>");
            MailBody.Append("</tr>");
            
            MailBody.Append("</table>");

            MailBody.Append("<br><br><img src='http://www.codigopostal.gob.pe/images/mtcLogo.png' /><p align='left'><font size='3px'>" + area + "<br /> " + cargo + "<br />" + nombre_completo + "<br /></font> </p>");
            

            return MailBody;
        }

        public List<T_GENM_USUARIO> prd_sel_email_susp()
        {
            return new T_GENM_SUSPENSION_PV_DS_DA().prd_sel_email_susp();
        }

    }
}
