using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_PARTE_MOTOR_PA
    {
        public T_GENM_PARTE_MOTOR_PA() { }

        [DataMember]
        public string XPARTE_MOTOR_PA { get; set; }

        [DataMember]
        public string XITEM { get; set; }

        [DataMember]
        public string XMOTOR_AERONAVE_PA { get; set; }
                
        [DataMember]
        public string XAERONAVE_PA { get; set; }

        [DataMember]
        public string XTIPO_SITUACION { get; set; }

        [DataMember]
        public string XCONTREGISTRO { get; set; }

      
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
        public int MES { get; set; }

        [DataMember]
        public int ANIO { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string MATRICULA { get; set; }

        [DataMember]
        public string FLG_EDITAR { get; set; }

        [DataMember]
        public string XDESMES { get; set; }

        [DataMember]
        public string XDESANO { get; set; }

        [DataMember]
        public string NUMERO_SERIE { get; set; }

        [DataMember]
        public int ROWN { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        public string DESCRIPCION_FABRICANTE { get; set; }

        [DataMember]
        public string DESCRIPCION_MODELO { get; set; }

        [DataMember]
        public string DESCRIPCION_POSICION { get; set; }

        [DataMember]
        public string ABREV_PROPULSION { get; set; }

    }
}
