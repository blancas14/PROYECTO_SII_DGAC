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
    public partial class T_GENM_PASAJERO_PERTUBADOR
    {
        [DataMember]
        public int ID_PASAJERO_PERTUBADOR { get; set; }

        [DataMember]
        public int ID_VUELO_PERTUBADOR { get; set; }

        [DataMember]
        [Display(Name = "Nombres")]
        public string NOMBRES { get; set; }

        [DataMember]
        [Display(Name = "Apellido Paterno")]
        public string APELLIDO_PATERNO { get; set; }

        [DataMember]
        [Display(Name = "Apellido Materno")]
        public string APELLIDO_MATERNO { get; set; }

        [DataMember]
        [Display(Name = "Tipo Documento")]
        public int ID_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        [Display(Name = "Nro Documento")]
        public string NUMERO_DOCUMENTO { get; set; }

        [DataMember]
        [Display(Name = "Nacionalidad")]
        public int ID_NACIONALIDAD { get; set; }

        [DataMember]
        [Display(Name = "Sexo")]
        public int ID_TIPO_GENERO { get; set; }

        [DataMember]
        [Display(Name = "Fecha Nacimiento")]
        public DateTime? FECHA_NACIMIENTO { get; set; }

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
        public List<T_MAE_TIPO_DOCUMENTO> l_T_MAE_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public List<T_MAE_NACIONALIDAD> l_T_MAE_NACIONALIDAD { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_GENERO> l_T_MAE_TIPO_GENERO { get; set; }
    }
}
