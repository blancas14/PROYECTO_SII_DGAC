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
    public partial class T_GENM_DATOS_AERODROMO_NO
    {
        [DataMember]
        public int ID_DATOS_AERODROMO_NO { get; set; }

        [DataMember]
        public int ID_SUCESO_NO { get; set; }

        [DataMember]
        [Display(Name = "Aeródromo donde ocurrió el impacto")]
        public int ID_AERODROMO { get; set; }

        [DataMember]
        [Display(Name = "Ciudad")]
        public int ID_CIUDAD { get; set; }

        [DataMember]
        [Display(Name = "Nombre Explotador")]
        public string NOMBRE_EXPLOTADOR { get; set; }

        [DataMember]
        [Display(Name = "Dependencia")]
        public int ID_DEPENDENCIA_ATS { get; set; }

        [DataMember]
        [Display(Name = "Codigo Dependencia")]
        public string CODIGO_DEPENDENCIA { get; set; }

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
