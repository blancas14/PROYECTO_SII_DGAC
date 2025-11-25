using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_ACTIVIDAD_DS_LN
    {
        public T_GEND_ACTIVIDAD_DS prd_detalle_actividas_ds(string id_actividad)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_detalle_actividas_ds(id_actividad);
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_multiselect_persona_juridica(string XID_PERSONA_JURIDICA)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_multiselect_persona_juridica(XID_PERSONA_JURIDICA);
        }
        public Dictionary<string, object> prd_actualiza_orden_inspeccion(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            return new T_GENM_INSPECCION_DA().prd_actualiza_orden_inspeccion(o_Actividad);
        }
        public Dictionary<string, object> prd_create_otro_servicio(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_create_otro_servicio(o_Actividad);
        }
        public Dictionary<string, object> prd_inserta_otro_servi_avsec(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_inserta_otro_servi_avsec(o_Actividad);
        }
        public List<T_GEND_ACTIVIDAD_DS> prd_select_actividad_ds_aprob(string XID_DIRECCION_COORDINACION, int ID_MES, string XID_ANO, int ID_GIRO, string XID_PERSONA_JURIDICA, string XID_PLAN_VIGILANCIA_DS, int ID_INSPECCION = 0, int ID_TIPO_ACTIVIDAD_DS = 0)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_select_actividad_ds_aprob(XID_DIRECCION_COORDINACION, ID_MES, XID_ANO, ID_GIRO, XID_PERSONA_JURIDICA, XID_PLAN_VIGILANCIA_DS, ID_INSPECCION);
        }
        public List<T_GEND_ACTIVIDAD_DS> prd_select_actividad_ds_aero(string XID_DIRECCION_COORDINACION, int ID_MES, string XID_ANO, string XGIRO, string XID_PERSONA_JURIDICA, string XID_PLAN_VIGILANCIA_DS, int ID_INSPECCION = 0, int ID_TIPO_ACTIVIDAD_DS = 0, string ID_HABILITACION = "", string ID_AERODROMO = "", string ID_HELIPUERTO = "")
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_select_actividad_ds_aero(XID_DIRECCION_COORDINACION, ID_MES, XID_ANO, XGIRO, XID_PERSONA_JURIDICA, XID_PLAN_VIGILANCIA_DS, ID_INSPECCION, ID_HABILITACION, ID_AERODROMO, ID_HELIPUERTO);
        }
        public List<T_GEND_ACTIVIDAD_DS> prd_select_actividad_avsec_ds(string XID_DIRECCION_COORDINACION, int ID_MES, string XID_ANO, string XGIRO, string XID_PERSONA_JURIDICA, string XID_PLAN_VIGILANCIA_DS, int ID_INSPECTOR, string ID_HABILITACION = "", string XCIUDAD = "")
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_select_actividad_avsec_ds(XID_DIRECCION_COORDINACION, ID_MES, XID_ANO, XGIRO, XID_PERSONA_JURIDICA, XID_PLAN_VIGILANCIA_DS, ID_INSPECTOR, ID_HABILITACION, XCIUDAD);
        }
        public List<T_GEND_ACTIVIDAD_DS> prd_select_actividad_ds(string XID_DIRECCION_COORDINACION, int ID_MES, string XID_ANO, string XGIRO, string XID_PERSONA_JURIDICA, string XID_PLAN_VIGILANCIA_DS, int ID_INSPECCION = 0, int ID_TIPO_ACTIVIDAD_DS = 0, string ID_HABILITACION = "", string ID_AERODROMO = "", string ID_HELIPUERTO = "")
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_select_actividad_ds(XID_DIRECCION_COORDINACION, ID_MES, XID_ANO, XGIRO, XID_PERSONA_JURIDICA, XID_PLAN_VIGILANCIA_DS, ID_INSPECCION, ID_HABILITACION, ID_AERODROMO, ID_HELIPUERTO);
        }
        public List<T_GEND_ACTIVIDAD_DS> prd_select_actividad_base_ds(string XID_DIRECCION_COORDINACION, int ID_MES, string XID_ANO, string XGIRO, string XID_PERSONA_JURIDICA, string XID_PLAN_VIGILANCIA_DS, int ID_INSPECTOR, string ID_HABILITACION = "", string XCoodinacionTecnica = "", string IdInspeccionBase = "0", string XID_AERODROMO = "", string XID_HELIPUERTO = "")
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_select_actividad_base_ds(XID_DIRECCION_COORDINACION, ID_MES, XID_ANO, XGIRO, XID_PERSONA_JURIDICA, XID_PLAN_VIGILANCIA_DS, ID_INSPECTOR, ID_HABILITACION, XCoodinacionTecnica, IdInspeccionBase, XID_AERODROMO, XID_HELIPUERTO);
        }
        public Dictionary<string, object> prd_create_orden_inspeccion(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_create_orden_inspeccion(o_Actividad);
        }
        public Dictionary<string, object> prd_create_orden_inspeccion_avsec(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_create_orden_inspeccion_avsec(o_Actividad);
        }

        public Dictionary<string, object> prd_inserta_orden_insp_base(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_inserta_orden_insp_base(o_Actividad);
        }
        public Dictionary<string, object> prd_inserta_orden_insp_no_programada_base(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_inserta_orden_insp_no_programada_base(o_Actividad);
        }
        public Dictionary<string, object> prd_actualiza_orden_insp_no_programada_base(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_actualiza_orden_insp_no_programada_base(o_Actividad);
        }
        public T_GEND_ACTIVIDAD_DS prd_sel_det_actividad_ds()
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_det_actividad_ds();
        }
        public T_GEND_ACTIVIDAD_DS prd_sel_det_activi_avsec_ds()
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_det_activi_avsec_ds();
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_aut_ae_i(List<int> ID_GIRO, string XID_INSPECTOR, int DESCRIPCION_ANO, List<int> ID_HABILITACION, int In_Id_Estado_Vigente, string In_Id_TipoAutorizacion)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_per_cer_giro_aut_ae_i(ID_GIRO, XID_INSPECTOR, DESCRIPCION_ANO, ID_HABILITACION, In_Id_Estado_Vigente, In_Id_TipoAutorizacion);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_insp_auto(List<int> ID_GIRO, string XID_INSPECTOR, int DESCRIPCION_ANO, List<int> ID_HABILITACION, int In_Id_Estado_Vigente, string In_Id_TipoAutorizacion)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_per_cer_giro_insp_auto(ID_GIRO, XID_INSPECTOR, DESCRIPCION_ANO, ID_HABILITACION, In_Id_Estado_Vigente, In_Id_TipoAutorizacion);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_aer_aer_i(List<int> ID_GIRO, string XID_INSPECTOR, int DESCRIPCION_ANO, List<int> ID_HABILITACION)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_per_cer_giro_aer_aer_i(ID_GIRO, XID_INSPECTOR, DESCRIPCION_ANO, ID_HABILITACION);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_insp_ae(List<int> ID_GIRO, string XID_INSPECTOR, int DESCRIPCION_ANO, List<int> ID_HABILITACION)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_per_cer_giro_insp_ae(ID_GIRO, XID_INSPECTOR, DESCRIPCION_ANO, ID_HABILITACION);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_insp_nav(List<int> ID_GIRO, string XID_INSPECTOR, int DESCRIPCION_ANO, List<int> ID_HABILITACION)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_per_cer_giro_insp_nav(ID_GIRO, XID_INSPECTOR, DESCRIPCION_ANO, ID_HABILITACION);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_insp(List<int> ID_GIRO, string XID_INSPECTOR, int DESCRIPCION_ANO, List<int> ID_HABILITACION)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_per_cer_giro_insp(ID_GIRO, XID_INSPECTOR, DESCRIPCION_ANO, ID_HABILITACION);
        }

        public List<T_MAE_TIPO_ACTIVIDAD_DS> prd_sel_otro_servicio_x_coord(string XID_COORDINACION_TECNICA)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_otro_servicio_x_coord(XID_COORDINACION_TECNICA);
        }

        public List<T_MAE_TIPO_ACTIVIDAD_DS> prd_sel_tipo_actividad_x_coord(string XID_COORDINACION_TECNICA)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_tipo_actividad_x_coord(XID_COORDINACION_TECNICA);
        }

        public Dictionary<string, object> prd_aprobar_orden_inspeccion_x_mes(string XID_ACTIVIDAD_DS, DateTime FEC_ACT, int ID_USUARIO_ACT)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_aprobar_orden_inspeccion_x_mes(XID_ACTIVIDAD_DS, FEC_ACT, ID_USUARIO_ACT);
        }

        public Dictionary<string, object> prd_save_actividad_ds(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_save_actividad_ds(o_Actividad);
        }

        public Dictionary<string, object> prd_save_actividad_avsec_ds(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_save_actividad_avsec_ds(o_Actividad);
        }

        public T_GEND_ACTIVIDAD_DS prd_get_actividad_ds(string XID_ACTIVIDAD_DS)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_get_actividad_ds(XID_ACTIVIDAD_DS);
        }

        public dynamic prd_select_coord_x_giro_habil(string XCOORDINACION_TECNICA)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_select_coord_x_giro_habil(XCOORDINACION_TECNICA);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_aero_aero(List<int> ID_GIRO, List<int> ID_HABILITACION)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_per_cer_giro_aero_aero(ID_GIRO, ID_HABILITACION);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_aero(List<int> ID_GIRO, List<int> ID_HABILITACION)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_per_cer_giro_aero(ID_GIRO, ID_HABILITACION);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_auto_ae(List<int> ID_GIRO, List<int> ID_HABILITACION, int In_Id_Estado_Vigente = 0, string In_Id_TipoAutorizacion = "")
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_per_cer_giro_auto_ae(ID_GIRO, ID_HABILITACION, In_Id_Estado_Vigente, In_Id_TipoAutorizacion);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_auto(List<int> ID_GIRO, List<int> ID_HABILITACION, int In_Id_Estado_Vigente = 0, string In_Id_TipoAutorizacion = "")
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_per_cer_giro_auto(ID_GIRO, ID_HABILITACION, In_Id_Estado_Vigente, In_Id_TipoAutorizacion);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_nav(List<int> ID_GIRO, List<int> ID_HABILITACION)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_per_cer_giro_nav(ID_GIRO, ID_HABILITACION);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_nav(int XID_GIRO, string XID_PERSONA_JURIDICA, int ID_HABILITACION, string XID_AERODROMO)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_per_cer_giro_nav(XID_GIRO, XID_PERSONA_JURIDICA, ID_HABILITACION, XID_AERODROMO);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro(List<int> ID_GIRO, List<int> ID_HABILITACION)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_per_cer_giro(ID_GIRO, ID_HABILITACION);
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro(int XID_GIRO, string XID_PERSONA_JURIDICA, int ID_HABILITACION)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_per_cer_giro(XID_GIRO, XID_PERSONA_JURIDICA, ID_HABILITACION);
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_giro_hab_aero(int XID_GIRO, string XID_PERSONA_JURIDICA, int ID_HABILITACION)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_per_giro_hab_aero(XID_GIRO, XID_PERSONA_JURIDICA, ID_HABILITACION);
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro2_ae(int XID_GIRO, string XID_PERSONA_JURIDICA, int ID_HABILITACION, string XID_AERODROMO, string XID_HELIPUERTO)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_per_cer_giro2_ae(XID_GIRO, XID_PERSONA_JURIDICA, ID_HABILITACION, XID_AERODROMO, XID_HELIPUERTO);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_giro_auto_hab_aero(int XID_GIRO, string XID_PERSONA_JURIDICA, int ID_HABILITACION, int In_Id_EstadoAutoCert, int In_Id_TipoAutorizacion)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_per_giro_auto_hab_aero(XID_GIRO, XID_PERSONA_JURIDICA, ID_HABILITACION, In_Id_EstadoAutoCert, In_Id_TipoAutorizacion);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro2_auto(int XID_GIRO, string XID_PERSONA_JURIDICA, int ID_HABILITACION, string XID_AERODROMO, int In_Id_EstadoAutoCert, int In_Id_TipoAutorizacion, string XID_HELIPUERTO)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_per_cer_giro2_auto(XID_GIRO, XID_PERSONA_JURIDICA, ID_HABILITACION, XID_AERODROMO, In_Id_EstadoAutoCert, In_Id_TipoAutorizacion, XID_HELIPUERTO);
        }

        public List<T_GEND_ACTIVIDAD_DS> prd_select_actividad_ds(string XID_DIRECCION_COORDINACION, int ID_MES, string XID_ANO, int ID_GIRO, string XID_PERSONA_JURIDICA, string XID_PLAN_VIGILANCIA_DS, int XID_INSPECTOR)
        {
            throw new NotImplementedException();
        }

        public T_GEND_ACTIVIDAD_DS prd_get_actividad_ds(int ID_ACTIVIDAD_DS)
        {
            throw new NotImplementedException();
        }

        public List<T_GENM_GIRO> prd_multiselect_giro(string XGIRO)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_multiselect_giro(XGIRO);
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_multiselect_empresa(string XID_PERSONA_JURIDICA)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_multiselect_empresa(XID_PERSONA_JURIDICA);
        }

        public List<T_GENM_GIRO> prd_select_giros(string XID_GIRO)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_select_giros(XID_GIRO);
        }

        public StringBuilder prd_correo_desaprobar_ct_ds(string id_actividad, string nombre_completo)
        {
            T_GEND_ACTIVIDAD_DS o_T_Genm_Actividad_DS = new T_GEND_ACTIVIDAD_DS_DA().prd_detalle_actividas_ds(id_actividad);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Se ha desaprobado la inspección <br><br> ");
            MailBody.Append("- Giro :" + o_T_Genm_Actividad_DS.DESC_GIRO);
            MailBody.Append("<br>- Razón Social :" + o_T_Genm_Actividad_DS.RAZON_SOCIAL);
            MailBody.Append("<br>- Tipo Inspección :" + o_T_Genm_Actividad_DS.DESC_TIPO_INSPECCION);
            MailBody.Append("<br>- Fecha Inicio :" + Convert.ToDateTime(o_T_Genm_Actividad_DS.FECHA_INICIO).ToString("dd'/'MM'/'yyyy"));
            MailBody.Append("<br>- Fecha Fin :" + Convert.ToDateTime(o_T_Genm_Actividad_DS.FECHA_FIN).ToString("dd'/'MM'/'yyyy"));
            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Coordinador Tecnico <br>");
            MailBody.Append(nombre_completo);

            return MailBody;
        }

        public StringBuilder prd_correo_desaprobar_avsec_ct_ds(string id_actividad, string nombre_completo)
        {
            T_GEND_ACTIVIDAD_DS o_T_Genm_Actividad_DS = new T_GEND_ACTIVIDAD_DS_DA().prd_detalle_actividas_ds(id_actividad);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Se ha desaprobado la inspección <br><br> ");
            MailBody.Append("- Giro :" + o_T_Genm_Actividad_DS.DESC_GIRO);
            MailBody.Append("<br>- Razón Social :" + o_T_Genm_Actividad_DS.RAZON_SOCIAL);
            MailBody.Append("<br>- Tipo Inspección :" + o_T_Genm_Actividad_DS.DESC_TIPO_INSPECCION);
            MailBody.Append("<br>- Fecha Inicio :" + Convert.ToDateTime(o_T_Genm_Actividad_DS.FECHA_INICIO).ToString("dd'/'MM'/'yyyy"));
            MailBody.Append("<br>- Fecha Fin :" + Convert.ToDateTime(o_T_Genm_Actividad_DS.FECHA_FIN).ToString("dd'/'MM'/'yyyy"));
            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Coordinador Tecnico <br>");
            MailBody.Append(nombre_completo);

            return MailBody;
        }

        public StringBuilder prd_correo_aprobar_ct_ds(string id_actividad, string nombre_completo)
        {
            T_GEND_ACTIVIDAD_DS o_T_Genm_Actividad_DS = new T_GEND_ACTIVIDAD_DS_DA().prd_detalle_actividas_ds(id_actividad);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Se ha aprobado la inspección <br><br> ");
            MailBody.Append("- Giro :" + o_T_Genm_Actividad_DS.DESC_GIRO);
            MailBody.Append("<br>- Razón Social :" + o_T_Genm_Actividad_DS.RAZON_SOCIAL);
            MailBody.Append("<br>- Tipo Inspección :" + o_T_Genm_Actividad_DS.DESC_TIPO_INSPECCION);
            MailBody.Append("<br>- Fecha Inicio :" + Convert.ToDateTime(o_T_Genm_Actividad_DS.FECHA_INICIO).ToString("dd'/'MM'/'yyyy"));
            MailBody.Append("<br>- Fecha Fin :" + Convert.ToDateTime(o_T_Genm_Actividad_DS.FECHA_FIN).ToString("dd'/'MM'/'yyyy"));
            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Coordinador Tecnico <br>");
            MailBody.Append(nombre_completo);

            return MailBody;
        }

        public StringBuilder prd_correo_aprobar_avsec_ct_ds(string id_actividad, string nombre_completo)
        {
            T_GEND_ACTIVIDAD_DS o_T_Genm_Actividad_DS = new T_GEND_ACTIVIDAD_DS_DA().prd_detalle_actividas_ds(id_actividad);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Se ha aprobado la inspección <br><br> ");
            MailBody.Append("Para el Lugar :" + o_T_Genm_Actividad_DS.DESC_CIUDAD);
            MailBody.Append("- Razón Social :" + o_T_Genm_Actividad_DS.RAZON_SOCIAL_AVSEC);
            MailBody.Append("<br>- Tipo Inspección :" + o_T_Genm_Actividad_DS.DESC_TIPO_INSPECCION);
            MailBody.Append("<br>- Fecha Inicio :" + Convert.ToDateTime(o_T_Genm_Actividad_DS.FECHA_INICIO).ToString("dd'/'MM'/'yyyy"));
            MailBody.Append("<br>- Fecha Fin :" + Convert.ToDateTime(o_T_Genm_Actividad_DS.FECHA_FIN).ToString("dd'/'MM'/'yyyy"));
            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Coordinador Tecnico <br>");
            MailBody.Append(nombre_completo);

            return MailBody;
        }

        public StringBuilder prd_correo_reprogramar_ct_ds(string id_actividad, string nombre_completo)
        {
            T_GEND_ACTIVIDAD_DS o_T_Genm_Actividad_DS = new T_GEND_ACTIVIDAD_DS_DA().prd_detalle_actividas_ds(id_actividad);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Se ha reprogramado la inspección <br><br> ");
            MailBody.Append("- Giro :" + o_T_Genm_Actividad_DS.DESC_GIRO);
            MailBody.Append("<br>- Razón Social :" + o_T_Genm_Actividad_DS.RAZON_SOCIAL);
            MailBody.Append("<br>- Tipo Inspección :" + o_T_Genm_Actividad_DS.DESC_TIPO_INSPECCION);
            MailBody.Append("<br>- Fecha Inicio :" + Convert.ToDateTime(o_T_Genm_Actividad_DS.FECHA_INICIO).ToString("dd'/'MM'/'yyyy"));
            MailBody.Append("<br>- Fecha Fin :" + Convert.ToDateTime(o_T_Genm_Actividad_DS.FECHA_FIN).ToString("dd'/'MM'/'yyyy"));
            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Coordinador Tecnico <br>");
            MailBody.Append(nombre_completo);

            return MailBody;
        }

        public StringBuilder prd_correo_reprogramar_avsec_ct_ds(string id_actividad, string nombre_completo)
        {
            T_GEND_ACTIVIDAD_DS o_T_Genm_Actividad_DS = new T_GEND_ACTIVIDAD_DS_DA().prd_detalle_actividas_ds(id_actividad);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Se ha reprogramado la inspección <br><br> ");
            MailBody.Append("Para el Lugar :" + o_T_Genm_Actividad_DS.DESC_CIUDAD);
            MailBody.Append("- Razón Social :" + o_T_Genm_Actividad_DS.RAZON_SOCIAL_AVSEC);            
            MailBody.Append("<br>- Tipo Inspección :" + o_T_Genm_Actividad_DS.DESC_TIPO_INSPECCION);
            MailBody.Append("<br>- Fecha Inicio :" + Convert.ToDateTime(o_T_Genm_Actividad_DS.FECHA_INICIO).ToString("dd'/'MM'/'yyyy"));
            MailBody.Append("<br>- Fecha Fin :" + Convert.ToDateTime(o_T_Genm_Actividad_DS.FECHA_FIN).ToString("dd'/'MM'/'yyyy"));
            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Coordinador Tecnico <br>");
            MailBody.Append(nombre_completo);

            return MailBody;
        }

        public StringBuilder prd_correo_desaprobar_insp_ds(string id_actividad, string nombre_completo)
        {
            T_GEND_ACTIVIDAD_DS o_T_Genm_Actividad_DS = new T_GEND_ACTIVIDAD_DS_DA().prd_detalle_actividas_ds(id_actividad);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Se ha desaprobado la inspección <br><br> ");
            MailBody.Append("- Giro :" + o_T_Genm_Actividad_DS.DESC_GIRO);
            MailBody.Append("<br>- Razón Social :" + o_T_Genm_Actividad_DS.RAZON_SOCIAL);
            MailBody.Append("<br>- Tipo Inspección :" + o_T_Genm_Actividad_DS.DESC_TIPO_INSPECCION);
            MailBody.Append("<br>- Fecha Inicio :" + Convert.ToDateTime(o_T_Genm_Actividad_DS.FECHA_INICIO).ToString("dd'/'MM'/'yyyy"));
            MailBody.Append("<br>- Fecha Fin :" + Convert.ToDateTime(o_T_Genm_Actividad_DS.FECHA_FIN).ToString("dd'/'MM'/'yyyy"));
            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Inspector <br>");
            MailBody.Append(nombre_completo);

            return MailBody;
        }

        public StringBuilder prd_correo_desaprobar_avsec_insp_ds(string id_actividad, string nombre_completo)
        {
            T_GEND_ACTIVIDAD_DS o_T_Genm_Actividad_DS = new T_GEND_ACTIVIDAD_DS_DA().prd_detalle_actividas_ds(id_actividad);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Se ha desaprobado la inspección <br><br> ");
            MailBody.Append("Para el Lugar :" + o_T_Genm_Actividad_DS.DESC_CIUDAD);
            MailBody.Append("- Razón Social :" + o_T_Genm_Actividad_DS.RAZON_SOCIAL_AVSEC);
            MailBody.Append("<br>- Tipo Inspección :" + o_T_Genm_Actividad_DS.DESC_TIPO_INSPECCION);
            MailBody.Append("<br>- Fecha Inicio :" + Convert.ToDateTime(o_T_Genm_Actividad_DS.FECHA_INICIO).ToString("dd'/'MM'/'yyyy"));
            MailBody.Append("<br>- Fecha Fin :" + Convert.ToDateTime(o_T_Genm_Actividad_DS.FECHA_FIN).ToString("dd'/'MM'/'yyyy"));
            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Inspector <br>");
            MailBody.Append(nombre_completo);

            return MailBody;
        }

        public StringBuilder prd_correo_aprobar_insp_ds(string id_actividad, string nombre_completo)
        {
            T_GEND_ACTIVIDAD_DS o_T_Genm_Actividad_DS = new T_GEND_ACTIVIDAD_DS_DA().prd_detalle_actividas_ds(id_actividad);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Se ha aprobado la inspección <br><br> ");
            MailBody.Append("- Giro :" + o_T_Genm_Actividad_DS.DESC_GIRO);
            MailBody.Append("<br>- Razón Social :" + o_T_Genm_Actividad_DS.RAZON_SOCIAL);
            MailBody.Append("<br>- Tipo Inspección :" + o_T_Genm_Actividad_DS.DESC_TIPO_INSPECCION);
            MailBody.Append("<br>- Fecha Inicio :" + Convert.ToDateTime(o_T_Genm_Actividad_DS.FECHA_INICIO).ToString("dd'/'MM'/'yyyy"));
            MailBody.Append("<br>- Fecha Fin :" + Convert.ToDateTime(o_T_Genm_Actividad_DS.FECHA_FIN).ToString("dd'/'MM'/'yyyy"));
            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Inspector <br>");
            MailBody.Append(nombre_completo);

            return MailBody;
        }

        public StringBuilder prd_correo_aprobar_avsec_insp_ds(string id_actividad, string nombre_completo)
        {
            T_GEND_ACTIVIDAD_DS o_T_Genm_Actividad_DS = new T_GEND_ACTIVIDAD_DS_DA().prd_detalle_actividas_ds(id_actividad);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Se ha aprobado la inspección <br><br> ");
            MailBody.Append("Para el Lugar :" + o_T_Genm_Actividad_DS.DESC_CIUDAD);
            MailBody.Append("- Razón Social :" + o_T_Genm_Actividad_DS.RAZON_SOCIAL_AVSEC);
            MailBody.Append("<br>- Tipo Inspección :" + o_T_Genm_Actividad_DS.DESC_TIPO_INSPECCION);
            MailBody.Append("<br>- Fecha Inicio :" + Convert.ToDateTime(o_T_Genm_Actividad_DS.FECHA_INICIO).ToString("dd'/'MM'/'yyyy"));
            MailBody.Append("<br>- Fecha Fin :" + Convert.ToDateTime(o_T_Genm_Actividad_DS.FECHA_FIN).ToString("dd'/'MM'/'yyyy"));
            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Inspector <br>");
            MailBody.Append(nombre_completo);

            return MailBody;
        }

        public StringBuilder prd_correo_reprogramar_insp_ds(string id_actividad, string nombre_completo)
        {
            T_GEND_ACTIVIDAD_DS o_T_Genm_Actividad_DS = new T_GEND_ACTIVIDAD_DS_DA().prd_detalle_actividas_ds(id_actividad);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Se ha reprogramado la inspección <br><br> ");
            MailBody.Append("- Giro :" + o_T_Genm_Actividad_DS.DESC_GIRO);
            MailBody.Append("<br>- Razón Social :" + o_T_Genm_Actividad_DS.RAZON_SOCIAL);
            MailBody.Append("<br>- Tipo Inspección :" + o_T_Genm_Actividad_DS.DESC_TIPO_INSPECCION);
            MailBody.Append("<br>- Fecha Inicio :" + Convert.ToDateTime(o_T_Genm_Actividad_DS.FECHA_INICIO).ToString("dd'/'MM'/'yyyy"));
            MailBody.Append("<br>- Fecha Fin :" + Convert.ToDateTime(o_T_Genm_Actividad_DS.FECHA_FIN).ToString("dd'/'MM'/'yyyy"));
            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Inspector <br>");
            MailBody.Append(nombre_completo);

            return MailBody;
        }

        public StringBuilder prd_correo_reprogramar_avsec_insp_ds(string id_actividad, string nombre_completo)
        {
            T_GEND_ACTIVIDAD_DS o_T_Genm_Actividad_DS = new T_GEND_ACTIVIDAD_DS_DA().prd_detalle_actividas_ds(id_actividad);

            StringBuilder MailBody = new StringBuilder();
            MailBody.Append("Se ha reprogramado la inspección <br><br> ");
            MailBody.Append("- Para la Ciudad :" + o_T_Genm_Actividad_DS.DESC_CIUDAD);
            MailBody.Append("<br>- Razón Social :" + o_T_Genm_Actividad_DS.RAZON_SOCIAL_AVSEC);
            MailBody.Append("<br>- Tipo Inspección :" + o_T_Genm_Actividad_DS.DESC_TIPO_INSPECCION);
            MailBody.Append("<br>- Fecha Inicio :" + Convert.ToDateTime(o_T_Genm_Actividad_DS.FECHA_INICIO).ToString("dd'/'MM'/'yyyy"));
            MailBody.Append("<br>- Fecha Fin :" + Convert.ToDateTime(o_T_Genm_Actividad_DS.FECHA_FIN).ToString("dd'/'MM'/'yyyy"));
            MailBody.Append("<br>");
            MailBody.Append("Atte. <br>");
            MailBody.Append("Inspector <br>");
            MailBody.Append(nombre_completo);

            return MailBody;
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro2_SE(int XID_GIRO, string XID_PERSONA_JURIDICA)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_per_cer_giro2_SE(XID_GIRO, XID_PERSONA_JURIDICA);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro2_SE_ae(int XID_GIRO, string XID_PERSONA_JURIDICA, string ID_AERODROMO)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_per_cer_giro2_SE_ae(XID_GIRO, XID_PERSONA_JURIDICA, ID_AERODROMO);
        }
        public Dictionary<string, object> prd_act_inp_base_responsable(int Id_Actividad, int Id_Inspector, int Id_Usuario)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_act_inp_base_responsable(Id_Actividad, Id_Inspector, Id_Usuario);
        }
        public List<T_GENM_INSPECTOR> prd_inspector_x_base(int Id_Coordinacion_Tecnica, string XTipo_Actividad, string XActividad)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_inspector_x_base(Id_Coordinacion_Tecnica, XTipo_Actividad, XActividad);
        }
        public List<int> prd_inspectores_x_base(int Id_Coordinacion_Tecnica, string XTipo_Actividad, string XActividad)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_inspectores_x_base(Id_Coordinacion_Tecnica, XTipo_Actividad, XActividad);
        }
        public Dictionary<string, object> prd_inserta_det_inp_base(T_GEND_INSPEC_BASE_DET_INSPEC T_Gend_Inspec_Base_Det_Inspec)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_inserta_det_inp_base(T_Gend_Inspec_Base_Det_Inspec);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_emp_gir_x_lug_avsec_insp(string XCIUDAD, string XID_COORDINACION_TECNICA, string XID_INSPECTOR, int DESCRIPCION_ANO)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_emp_gir_x_lug_avsec_insp(XCIUDAD, XID_COORDINACION_TECNICA, XID_INSPECTOR, DESCRIPCION_ANO);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_air_ope_coord_tecnica(string XCOORDINACION_TECNICA)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_air_ope_coord_tecnica(XCOORDINACION_TECNICA);
        }
        public List<T_GENM_GIRO> prd_sel_list_giro_habi_per_j(int ID_COORDINACION_TECNICA, List<int> ID_PERSONA_JURIDICA)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_list_giro_habi_per_j(ID_COORDINACION_TECNICA, ID_PERSONA_JURIDICA);
        }
        public List<T_GENM_GIRO> prd_sel_list_giro_habi_x_perj(int Id_Coordinacion_Tecnica, int ID_PERSONA_JURIDICA, string XID_GIRO)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_list_giro_habi_x_perj(Id_Coordinacion_Tecnica, ID_PERSONA_JURIDICA, XID_GIRO);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_air_ope_cord_tec_x_insp(int In_Coordinacion_Tecnica, string In_Id_Inspector, string In_Ano)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_air_ope_cord_tec_x_insp(In_Coordinacion_Tecnica, In_Id_Inspector, In_Ano);
        }
        public List<T_GENM_GIRO> prd_sel_gir_hab_perj_x_insp(List<int> ID_PERSONA_JURIDICA, int Id_Coordinacion_Tecnica, string In_Id_Inspector, int In_Ano)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_gir_hab_perj_x_insp(ID_PERSONA_JURIDICA, Id_Coordinacion_Tecnica, In_Id_Inspector, In_Ano);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_air_ope_coord_tecnica_insp(string XCOORDINACION_TECNICA)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_air_ope_coord_tecnica_insp(XCOORDINACION_TECNICA);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_multiselect_empresa_insp(string XID_PERSONA_JURIDICA)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_multiselect_empresa_insp(XID_PERSONA_JURIDICA);
        }
        public List<T_GENM_GIRO> prd_sel_list_giro_habi(int Id_Coordinacion_Tecnica, string XID_GIRO, string XHABILITACION)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_list_giro_habi(Id_Coordinacion_Tecnica, XID_GIRO, XHABILITACION);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_select_emp_x_baja(string XID_COORDINACION_TECNICA, string XID_INSPECTOR)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_select_emp_x_baja(XID_COORDINACION_TECNICA, XID_INSPECTOR);
        }
        public List<T_GENM_GIRO> prd_select_gir_hab_x_baja(int ID_COORDINACION_TECNICA, string XID_INSPECTOR, List<int> ID_PERSONA_JURIDICA)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_select_gir_hab_x_baja(ID_COORDINACION_TECNICA, XID_INSPECTOR, ID_PERSONA_JURIDICA);
        }
        public List<T_GEND_ACTIVIDAD_DS> prd_select_bandeja_insp_baja(string XID_COORDINACION_TECNICA, string XID_INSPECTOR, string XID_GIRO, string XID_HABILITACION, string XID_PERSONA_JURIDICA)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_select_bandeja_insp_baja(XID_COORDINACION_TECNICA, XID_INSPECTOR, XID_GIRO, XID_HABILITACION, XID_PERSONA_JURIDICA);
        }
        public List<T_GENM_GIRO> prd_sel_giro_habi_x_perj(int Id_Coordinacion_Tecnica, int ID_PERSONA_JURIDICA, string XID_GIRO, string XID_HABILITACIONES)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_giro_habi_x_perj(Id_Coordinacion_Tecnica, ID_PERSONA_JURIDICA, XID_GIRO, XID_HABILITACIONES);
        }
        public Dictionary<string, object> prd_aprobar_reprogramacion(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_aprobar_reprogramacion(o_Actividad);
        }
        public string prd_sel_actividad_reprog(int ID_ACTIVIDAD_DS)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_actividad_reprog(ID_ACTIVIDAD_DS);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_air_ope_cord_tec_inter(string XCOORDINACION_TECNICA)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_air_ope_cord_tec_inter(XCOORDINACION_TECNICA);
        }
        public List<T_GENM_GIRO> prd_sel_list_gir_hab_pj_int(int ID_COORDINACION_TECNICA, List<int> ID_PERSONA_JURIDICA)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_list_gir_hab_pj_int(ID_COORDINACION_TECNICA, ID_PERSONA_JURIDICA);
        }
        public List<T_GENM_GIRO> prd_sel_giro_hab_pj_int(int Id_Coordinacion_Tecnica, int ID_PERSONA_JURIDICA, string XID_GIRO, string XID_HABILITACIONES)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_giro_hab_pj_int(Id_Coordinacion_Tecnica, ID_PERSONA_JURIDICA, XID_GIRO, XID_HABILITACIONES);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_air_ope_insp_int(int In_Coordinacion_Tecnica, string In_Id_Inspector, string In_Ano)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_air_ope_insp_int(In_Coordinacion_Tecnica, In_Id_Inspector, In_Ano);
        }
        public List<T_GENM_GIRO> prd_sel_giha_pj_ins_int(List<int> ID_PERSONA_JURIDICA, int Id_Coordinacion_Tecnica, string In_Id_Inspector, int In_Ano)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_giha_pj_ins_int(ID_PERSONA_JURIDICA, Id_Coordinacion_Tecnica, In_Id_Inspector, In_Ano);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_air_ope_coord_tecnica_insp_int(string XCOORDINACION_TECNICA)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_air_ope_coord_tecnica_insp_int(XCOORDINACION_TECNICA);
        }
        public List<T_GENM_GIRO> prd_sel_giha_x_pj_int(int Id_Coordinacion_Tecnica, int ID_PERSONA_JURIDICA, string XID_GIRO, string XID_HABILITACIONES)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_giha_x_pj_int(Id_Coordinacion_Tecnica, ID_PERSONA_JURIDICA, XID_GIRO, XID_HABILITACIONES);
        }
        public Dictionary<string, object> prd_inserta_orden_avsec_pv(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_inserta_orden_avsec_pv(o_Actividad);
        }
        public Dictionary<string, object> prd_inserta_ord_air_insp_base(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_inserta_ord_air_insp_base(o_Actividad);
        }
        public Dictionary<string, object> prd_insert_insp_no_prog_base(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_insert_insp_no_prog_base(o_Actividad);
        }
        public Dictionary<string, object> prd_actua_insp_no_prog_base(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_actua_insp_no_prog_base(o_Actividad);
        }
        public List<T_GEND_ACTIVIDAD_DS> prd_rpt_activi_inspec_ds(string XID_PLAN_VIGILANCIA_DS, int ID_MES, string XID_INSPECTOR)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_rpt_activi_inspec_ds(XID_PLAN_VIGILANCIA_DS, ID_MES, XID_INSPECTOR);
        }
        public List<T_GEND_ACTIVIDAD_DS> prd_sel_actividad_base_pv_ds(string XID_DIRECCION_COORDINACION, int ID_MES, string XID_ANO, string XGIRO, string XID_PERSONA_JURIDICA, string XID_PLAN_VIGILANCIA_DS, int ID_INSPECCION = 0, int ID_TIPO_ACTIVIDAD_DS = 0, string ID_HABILITACION = "", string ID_AERODROMO = "", string ID_HELIPUERTO = "", string Id_Tipo_Inspeccion_Base = "")
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_actividad_base_pv_ds(XID_DIRECCION_COORDINACION, ID_MES, XID_ANO, XGIRO, XID_PERSONA_JURIDICA, XID_PLAN_VIGILANCIA_DS, ID_INSPECCION, ID_HABILITACION, ID_AERODROMO, ID_HELIPUERTO, Id_Tipo_Inspeccion_Base);
        }
        public Dictionary<string, object> prd_inserta_ord_ope_insp_base(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_inserta_ord_ope_insp_base(o_Actividad);
        }
        public Dictionary<string, object> prd_insert_no_prog_ops_base(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_insert_no_prog_ops_base(o_Actividad);
        }
        public Dictionary<string, object> prd_actua_no_prog_ope_base(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_actua_no_prog_ope_base(o_Actividad);
        }

        public Dictionary<string, object> prd_create_order_insp_avsec(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_create_order_insp_avsec(o_Actividad);
        }

        public List<T_MAE_TIPO_ACTIVIDAD_DS> prd_sel_tip_act_x_cord_avsec(string XID_COORDINACION_TECNICA)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_sel_tip_act_x_cord_avsec(XID_COORDINACION_TECNICA);
        }

        public Dictionary<string, object> prd_inserta_orden_insp_air_ops(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            return new T_GEND_ACTIVIDAD_DS_DA().prd_inserta_orden_insp_air_ops(o_Actividad);
        }

    }
}
