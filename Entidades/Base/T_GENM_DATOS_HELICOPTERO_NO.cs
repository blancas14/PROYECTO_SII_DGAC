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
    public partial class T_GENM_DATOS_HELICOPTERO_NO
    {
        [DataMember]
        public int ID_DATOS_HELICOPTERO_NO { get; set; }

        [DataMember]
        public int ID_DATOS_BASICO_NO { get; set; }

        [DataMember]
        public int ID_SUCESO_NO { get; set; }

        [DataMember]
        public int ID_TIPO_HELICOPTERO_PA { get; set; }

        [DataMember]
        public int ID_MODELO_PA { get; set; }

        [DataMember]
        public int ID_FABRICANTE_PA { get; set; }

        [DataMember]
        [Display(Name = "Número de Serie")]
        public string NUMERO_SERIE { get; set; }

        [DataMember]
        [Display(Name = "TSN HORA")]
        public int TSN_HORA { get; set; }

        [DataMember]
        [Display(Name = "TSN MINUTO")]
        public int TSN_MINUTO { get; set; }

        [DataMember]
        [Display(Name = "TSN CICLOS")]
        public int TSN_CICLOS { get; set; }

        [DataMember]
        [Display(Name = "TSO HORA")]
        public int TSO_HORA { get; set; }

        [DataMember]
        [Display(Name = "TSO MINUTO")]
        public int TSO_MINUTO { get; set; }

        [DataMember]
        [Display(Name = "TSO CICLOS")]
        public int TSO_CICLOS { get; set; }

        [DataMember]
        [Display(Name = "Activo")]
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
