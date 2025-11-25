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
    public partial class T_GENM_AERONAVE_EVALUACION
    {
        [DataMember]
        public int ID_AERONAVE_EVALUACION { get; set; }

        [DataMember]
        public int ID_EVALUACION_COMPLEMENTARIA { get; set; }

        [DataMember]
        public int ID_AERONAVE_PA { get; set; }

        [DataMember]
        [Display(Name = "Matricula")]
        public string MATRICULA { get; set; }

        [DataMember]
        [Display(Name = "Nro Serie")]
        public string NRO_SERIE { get; set; }

        [DataMember]
        [Display(Name = "Tipo Aeronave")]
        public string DESC_TIPO_AERONAVE { get; set; }

        [DataMember]
        public int ID_TIPO_AERONAVE_PA { get; set; }

        [DataMember]
        [Display(Name = "Fabricante")]
        public string DESC_FABRICANTE { get; set; }

        [DataMember]
        public int ID_FABRICANTE_PA { get; set; }

        [DataMember]
        [Display(Name = "Modelo")]
        public string DESC_MODELO { get; set; }

        [DataMember]
        public int ID_MODELO_PA { get; set; }

        [DataMember]
        [Display(Name = "Nro Vuelo")]
        public string NRO_VUELO { get; set; }

        [DataMember]
        [Display(Name = "Activo?")]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        public bool FLG_RESULT { get; set; }

        [DataMember]
        public string FLG_VENCIDO_AERONAVE { get; set; }
    }
}
