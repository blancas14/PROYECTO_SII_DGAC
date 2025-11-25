using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Entidades
{
    public partial class T_GENM_NOTIFICACION_RAI
    {
        public T_GENM_NOTIFICACION_RAI() { }


        [DataMember]
        public string XID_NOTIFICACION_RAI { get; set; }

        [DataMember]
        public string FECHA_NOTI { get; set; }

        [DataMember]
        public string NUM_ANO_NOTI { get; set; }

        [DataMember]
        public T_GENM_SUCESO_NO o_T_GENM_SUCESO_NO { get; set; }

        [DataMember]
        public T_GENM_DATOS_RAI o_T_GENM_DATOS_RAI { get; set; }

        [DataMember]
        public List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica { get; set; }

        [DataMember]
        public List<T_MAE_ANO> l_T_Mae_Ano { get; set; }

        [DataMember]
        public List<T_MAE_SITUACION_FO> l_T_Mae_Situacion_FO { get; set; }

        [DataMember]
        public string CORREO_1 { get; set; }

        [DataMember]
        public string CORREO_3 { get; set; }

        [DataMember]
        public string CORREO_2 { get; set; }

        [DataMember]
        public string MENSAJE { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public int ID_SITUACION_FO { get; set; }

        [DataMember]
        public HttpPostedFileBase[] file_solicitud { get; set; }

        [DataMember]
        public List<T_MAE_TITULO_SUCESO_NO> l_T_Mae_Titulo_Suceso { get; set; }

        [DataMember]
        public string ID_CODIGO_SUCESO_l { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        public string CODIGO_SUCESO { get; set; }

        [DataMember]
        public string DESC_SITUACION { get; set; }

        [DataMember]
        public string NOMBRE_ARCHIVO { get; set; }

        [DataMember]
        public string DESC_TAXONOMIA { get; set; }

        [DataMember]
        public int ID_TIPO_SUCESO_NO { get; set; }

        [DataMember]
        public List<string> l_ID_TAXONOMIA_SUCESO { get; set; }

        [DataMember]
        public List<T_MAE_TAXONOMIA_SUCESO> l_T_MAE_TAXONOMIA_SUCESO { get; set; }

        [DataMember]
        public string ID_CODIGO_RAI_l { get; set; }

        [DataMember]
        public List<T_GENM_DATOS_RAI> l_T_GENM_DATOS_RAI { get; set; }

        [DataMember]
        public List<string> l_CORREO_RAI { get; set; }

        [DataMember]
        public List<T_GENM_NOTIFICACION_RAI> l_T_Genm_Notificacion_Rai { get; set; }

        [DataMember]
        public string FECHA_PLAN_ACCION { get; set; }

        [DataMember]
        public string NUM_PLAN_ACCION { get; set; }

        [DataMember]
        public string NUMERO_EXPEDIENTE { get; set; }

        [DataMember]
        public bool FLG_EXPEDIENTE { get; set; }

        [DataMember]
        public string FLG_EDITAR { get; set; }

        [DataMember]
        public List<T_GENM_ADICIONALES_RAI> l_T_GENM_ADICIONALES_RAI { get; set; }

    }
}
