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
    public partial class T_GENM_SOLICITANTE_EVALUACION : BEPaginacion
    {
        [DataMember]
        public int ID_SOLICITANTE_EVALUACION { get; set; }

        [DataMember]
        public int ID_HPERSONA_JURIDICA { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        public int ID_PAIS { get; set; }

        [DataMember]
        public int ID_NACIONALIDAD { get; set; }

        [DataMember]
        public string DIRECCION { get; set; }

        [DataMember]
        [Display(Name = "Personal Aeronautico")]
        public string NOMBRE_SOLICITANTE { get; set; }

        [DataMember]
        public string APELLIDO_PATERNO_SOLI { get; set; }

        [DataMember]
        public string APELLIDO_MATERNO_SOLI { get; set; }

        [DataMember]
        public int ID_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        [Display(Name = "Nº Documento")]
        public string NUM_DOCUMENTO { get; set; }

        [DataMember]
        public string NUM_LICENCIA { get; set; }

        [DataMember]
        public string CORREO { get; set; }

        [DataMember]
        public int ID_PAIS_SOLI { get; set; }

        [DataMember]
        public string NUM_TELEFONO { get; set; }

        [DataMember]
        public DateTime FEC_NACIMIENTO { get; set; }

        [DataMember]
        public bool FLG_PROCEDENCIA { get; set; }

        [DataMember]
        public bool FLG_RUC { get; set; }

        [DataMember]
        public string RUC { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        public bool FLG_EDAD { get; set; }

        [DataMember]
        public int ID_PERSONAL_AERONAUTICO { get; set; }

        [DataMember]
        public bool FLG_PERSONAL { get; set; }

        [DataMember]
        public int ID_TIPO_LICENCIA { get; set; }

        [DataMember]
        public string DIRECCION_SOLI { get; set; }
    }
}
