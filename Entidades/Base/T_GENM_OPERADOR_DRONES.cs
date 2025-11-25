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
    public partial class T_GENM_OPERADOR_DRONES : BEPaginacion
    {
        [DataMember]
        public int ID_OPERADOR_DRONES { get; set; }
        [DataMember]
        [Display(Name = "Número Documento")]
        public string NUMERO_DOCUMENTO { get; set; }
        [DataMember]
        [Display(Name = "Nombre Operador")]
        public string NOMBRE_OPERADOR { get; set; }
        [DataMember]
        [Display(Name = "Tipo Documento")]
        public string TIPO_DOCUMENTO { get; set; }
        [DataMember]
        [Display(Name = "Número de Acreditacion")]
        public string NUMERO_ACREDITACION { get; set; }
        [DataMember]
        [Display(Name = "Nacionalidad")]
        public string NACIONALIDAD { get; set; }

        [DataMember]
        [Display(Name = "Fecha Apéndice B")]
        public DateTime? FECHA_APENDICE_B { get; set; }

        [DataMember]
        [Display(Name = "Profesión - Ocupación")]
        public string PROFESION_OCUPACION { get; set; }
        [DataMember]
        [Display(Name = "Modelo RPAS")]
        public string MODELORPAS { get; set; }
        [DataMember]
        [Display(Name = "Dirección")]
        public string DIRECCION { get; set; }
        [DataMember]
        [Display(Name = "Fecha Nacimiento")]
        public DateTime? FECHA_NACIMIENTO { get; set; }
        [DataMember]
        [Display(Name = "Departamento")]
        public string DEPARTAMENTO { get; set; }
        [DataMember]
        [Display(Name = "Provincia")]
        public string PROVINCIA { get; set; }
        [DataMember]
        [Display(Name = "Distrito")]
        public string DISTRITO { get; set; }
        [DataMember]
        [Display(Name = "Correo")]
        public string CORREO { get; set; }

        [DataMember]
        [Display(Name = "Teléfono")]
        public string TELEFONO { get; set; }

        [DataMember]
        [Display(Name = "Nombre Instructor")]
        public string INSTRUCTOR_NOMBRE { get; set; }

        [DataMember]
        [Display(Name = "Instructor Acreditación")]
        public string INSTRUCTOR_ACREDITACION { get; set; }

        [DataMember]
        [Display(Name = "Fecha Acreditación")]
        public DateTime? FECHA_INSTRUCTOR_ACRED { get; set; }

        [DataMember]
        [Display(Name = "Nombre Aeroclub")]
        public string AEROCLUB_NOMBRE { get; set; }

        [DataMember]
        [Display(Name = "Departamento")]
        public string AEROCLUB_DEPARTAMENTO { get; set; }

        [DataMember]
        [Display(Name = "Provincia")]
        public string AEROCLUB_PROVINCIA { get; set; }

        [DataMember]
        [Display(Name = "Distrito")]
        public string AEROCLUB_DISTRITO { get; set; }


        [DataMember]
        [Display(Name = "Estado")]
        public bool FLG_ESTADO { get; set; }
        [DataMember]
        public int ID_USUARIO_REG { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }
    }
}
