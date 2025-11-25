using Entidades.Helpers;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_GEND_PV_AERONAVE
    {
        public T_GEND_PV_AERONAVE()
        {
            L_GENM_FABRICANTE_PA = new List<T_GENM_FABRICANTE_PA>();
            L_MAE_MODELO_TIPO_AERONAVE_PA = new List<T_MAE_MODELO_TIPO_AERONAVE_PA>();
            O_GEND_PV_PREVALIDAR_FILE_CERTIFICADO_MATRICULA = new T_GEND_PV_PREVALIDAR_FILE();
            O_GEND_PV_PREVALIDAR_FILE_CERTIFICADO_AERONAVEGABILIDAD = new T_GEND_PV_PREVALIDAR_FILE();
            O_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE = new T_GEND_PV_PREVALIDAR_FILE();
        }
        [DataMember]
        [Encryption("ID_PV_AERONAVE")]
        public string XID_PV_AERONAVE { get; set; }
        [DataMember]
        [Encryption("ID_PV_SOLICITUD_PERMISO")]
        public string XID_PV_SOLICITUD_PERMISO { get; set; }
        [DataMember]
        [Encryption("ID_PV_PREVALIDAR_AERONAVE")]
        public string XID_PV_PREVALIDAR_AERONAVE { get; set; }
        [DataMember]
        [Display(Name = "Tipo de Aeronave")]
        [Encryption("ID_MODELO_TIPO_AERONAVE_PA")]
        public string XID_MODELO_TIPO_AERONAVE_PA { get; set; }
        [DataMember]
        [Display(Name = "Tipo de Aeronave")]
        public string TIPO_AERONAVE { get; set; }
        [DataMember]
        public int ID_AERONAVE_PA { get; set; }
        [DataMember]
        [Encryption("ID_AERONAVE_PA")]
        public string XID_AERONAVE_PA { get; set; }               
        [DataMember]
        [Display(Name = "Fabricante")]
        public int ID_FABRICANTE_PA { get; set; }
        [DataMember]
        [Display(Name = "Fabricante")]
        [Encryption("ID_FABRICANTE_PA")]
        public string XID_FABRICANTE_PA { get; set; }
        [DataMember]
        [Display(Name = "Fabricante")]
        public string FABRICANTE { get; set; }     
        [DataMember]
        public List<T_GENM_FABRICANTE_PA> L_GENM_FABRICANTE_PA { get; set; }
        [DataMember]
        public List<T_MAE_MODELO_TIPO_AERONAVE_PA> L_MAE_MODELO_TIPO_AERONAVE_PA { get; set; }
        [DataMember]
        public T_GEND_PV_PREVALIDAR_FILE O_GEND_PV_PREVALIDAR_FILE_CERTIFICADO_MATRICULA { get; set; }
        [DataMember]
        public T_GEND_PV_PREVALIDAR_FILE O_GEND_PV_PREVALIDAR_FILE_CERTIFICADO_AERONAVEGABILIDAD { get; set; }
        [DataMember]
        public T_GEND_PV_PREVALIDAR_FILE O_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE { get; set; }
    }
}