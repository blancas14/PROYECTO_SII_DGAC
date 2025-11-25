using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_DATOS_BASICO_NAV_NO
    {
        public T_GENM_DATOS_BASICO_NAV_NO() { }

        [DataMember]
        public string XID_DATOS_BASICO_NO { get; set; }

        [DataMember]
        public string XID_SUCESO_NO { get; set; }

        [DataMember]
        public string XID_AERONAVE_PA { get; set; }

        [DataMember]
        public string XID_TIPO_AERONAVE_PA { get; set; }

        [DataMember]
        public string DESC_TIPO_AERONAVE { get; set; }

        [DataMember]
        public string XID_MODELO_PA { get; set; }

        [DataMember]
        public string DESC_MODELO { get; set; }

        [DataMember]
        public string DESC_AERODROMO_ORIGEN { get; set; }

        [DataMember]
        public string DESC_AERODROMO_DESTINO { get; set; }

        [DataMember]
        public string XID_FABRICANTE_PA { get; set; }

        [DataMember]
        public string DESC_FABRICANTE { get; set; }

        [DataMember]
        public int ITEM { get; set; }

        [DataMember]
        public string XID_FASE_VUELO { get; set; }

        [DataMember]
        public string DESC_FASE_VUELO { get; set; }

        [DataMember]
        public string DESC_FASE_MANTENIMIENTO { get; set; }

        [DataMember]
        public string EDTOPS { get; set; }

        [DataMember]
        public string XID_CAUSA_FALLO_IDS { get; set; }

        [DataMember]
        public string HORA_TSN_HORA { get; set; }

        [DataMember]
        public string HORA_TSLMC_HORA { get; set; }

        [DataMember]
        [Display(Name = "Explotador Aereo")]
        public string DESC_EMPRESA { get; set; }

        [DataMember]
        public string XID_FASE_MANTENIMIENTO { get; set; }

        [DataMember]
        public string XID_DATOS_LICENCIA_NO { get; set; }

        [DataMember]
        public string XID_PERSONAL_AERONAUTICO { get; set; }
        
        [DataMember]
        [Display(Name = "Tipo Licencia")]
        public string XID_TIPO_LICENCIA { get; set; }

        [DataMember]
        [Display(Name = "Nombres")]
        public string NOMBRE_COMPLETO { get; set; }

        [DataMember]
        public bool FLG_RESULT { get; set; }

        [DataMember]
        public string FLG_VENCIDO_TRIPULANTE { get; set; }

        [DataMember]
        public string XFECHA_APTO_MEDICO { get; set; }

        [DataMember]
        public string COD_SUCESO { get; set; }

        [DataMember]
        public int FLG_ENVIADO { get; set; }

    }
}
