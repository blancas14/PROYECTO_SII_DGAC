using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Entidades
{

    public partial class T_GENM_PV_EMISION_PERMIS_VUELO
    {
        public T_GENM_PV_EMISION_PERMIS_VUELO() 
        {
            L_MAE_ANO = new List<T_MAE_ANO>();
            O_GENM_PV_SOLICITUD_PERMISO = new T_GENM_PV_SOLICITUD_PERMISO();
        }
        [DataMember]
        public string XID_PV_EMISION_PERMIS_VUELO { get; set; }
        //[DataMember]
        //public string XID_PV_SOLICITUD_PERMISO { get; set; }
        [DataMember]
        public string XID_PV_SOLICITUD_PERMISO { get; set; }
        [DataMember]
        public string XCONT_SOLICITUD_PERMISO { get; set; }
        [DataMember]
        public string XCONT_PERMISO_GLOBAL { get; set; }
        [DataMember]
        public string XCONT_PERMISO_VUELO_NACIONAL { get; set; }
        [DataMember]
        public string XCONT_PERMISO_VUELO_INTERNACI { get; set; }     
        [DataMember]
        public string XCONT_PERMISO_PVN { get; set; }
        [DataMember]
        public string XCONT_PERMISO_PVI { get; set; }
        [DataMember]
        public string XCONT_PERMISO_PVO { get; set; }
        [DataMember]
        [Display(Name = "Año")]
        public string XID_ANO { get; set; }
        [DataMember]
        [Display(Name = "Año")]
        public string ANO { get; set; }
        [DataMember]
        public string XID_PV_FILE_EMISION_PERMISO { get; set; }
        [DataMember]
        public string COMENTARIOS_ADICIONALES_CORREO { get; set; }    
        [DataMember]
        public string OUT_FLG_RESULT { get; set; }
        [DataMember]
        public string OUT_MESSAGE { get; set; }
        [DataMember]
        public T_GENM_PV_SOLICITUD_PERMISO O_GENM_PV_SOLICITUD_PERMISO { get; set; }
        [DataMember]
        [Display(Name = "Año")]
        public List<T_MAE_ANO> L_MAE_ANO { get; set; }
        //[DataMember]
        //[Display(Name = "Fabricante")]
        //public List<T_GENM_FABRICANTE_PA> L_GENM_FABRICANTE_PA { get; set; }
        //[DataMember]
        //[Display(Name = "Tipo de Aeronave")]
        //public List<T_MAE_MODELO_TIPO_AERONAVE_PA> L_MAE_MODELO_TIPO_AERONAVE_PA { get; set; }
        //[DataMember]
        //[Display(Name = "Año")]
        //public List<T_MAE_ANO> L_MAE_ANO { get; set; }
        [DataMember]
        public string NOMBRE_RAZON_SOCIAL { get; set; }
    }
}
