using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_NOTIFICADOR_NO
    {
        [DataMember]
        public int ID_NOTIFICADOR_NO { get; set; }

        [DataMember]
        public int ID_SUCESO_NO { get; set; }

        [DataMember]
        [Display(Name = "Nombres")]
        public string NOMBRE_NOTIFICADOR_NO { get; set; }

        [DataMember]
        [Display(Name = "Apellido Paterno")]
        public string APELLIDO_PATERNO_NOTIFICADOR_NO { get; set; }

        [DataMember]
        [Display(Name = "Apellido Materno")]
        public string APELLIDO_MATERNO_NOTIFICADOR_NO { get; set; }

        [DataMember]
        [Display(Name = "Cargo")]
        public string DESC_CARGO_NOTIFICADOR_NO { get; set; }

        [DataMember]
        [Display(Name = "Direccíón")]
        public string DIRECCION_NOTIFICADOR_NO { get; set; }

        [DataMember]
        [Display(Name = "DNI")]
        public string NUMERO_DNI_NOTIFICADOR_NO { get; set; }

        [DataMember]        
        public int ID_TIPO_DOCU_NOTIFICADOR_NO { get; set; }

        [DataMember]
        [Display(Name = "Telefono")]
        public string TELEFONO_NOTIFICADOR_NO { get; set; }

        [DataMember]
        [Display(Name = "Email")]
        public string CORREO_NOTIFICADOR_NO { get; set; }

        [DataMember]
        [Display(Name = "Fecha Notificación")]
        public DateTime? FECHA_NOTIFICA { get; set; }

        [DataMember]        
        public bool FLG_NOTIFICA { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }
        
        [DataMember]
        public List<T_MAE_TIPO_DOCUMENTO> T_MAE_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public string DESC_TIPO_LIC_NOT { get; set; }

        [DataMember]
        public string NRO_LIC_NOT { get; set; }

    }
}
