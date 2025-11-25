using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_PARTE_AERONAVE_PA
    {
        [DataMember]
        public string XPARTE_AERONAVE_PA { get; set; }
        [DataMember]
        public string XAERONAVE_PA { get; set; }
        [DataMember]
        public string XTIPO_SITUACION { get; set; }
        [DataMember]
        public string XCONTREGISTRO { get; set; }
        [Display(Name = "Matrícula")]
        [DataMember]
        public string MATRICULA { get; set; }
        [Display(Name = "Modelo")]
        [DataMember]
        public string MODELO { get; set; }
        [Display(Name = "Num. Serie")]
        [DataMember]
        public string NUMERO_SERIE { get; set; }
        [DataMember]
        public string SITUACION_AERONAVE { get; set; }

        [DataMember]
        public string XHORA_FECHA_TURM { get; set; }

        [DataMember]
        public string XFECHA_INFORMACION { get; set; }

        [DataMember]
        public string XCICLO_FECHA_TURM { get; set; }


        [DataMember]
        public string HTOTAL_GENERAL_ANT { get; set; }

        [DataMember]
        public string HTOTAL_MES { get; set; }

        [DataMember]
        public string HTOTAL_ACUMULADO { get; set; }
        [DataMember]
        public string HLIMITE_OVERHAUL { get; set; }

        [DataMember]
        public string HULTIMO_LIMITE_OVERHAUL { get; set; }

        [DataMember]
        public string HDISP_OPERACION { get; set; }

        [DataMember]
        public string XANO { get; set; }

        [DataMember]
        public string XDESANO { get; set; }

        [DataMember]
        public int XMES { get; set; }

        [DataMember]
        public string XDESMES { get; set; }


    }
}
