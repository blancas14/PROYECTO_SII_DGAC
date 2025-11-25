using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_GEND_RUTA_AERODROMO_AUT
    {
        [DataMember]
        public int ID_RUTA_AERODROMO { get; set; }
        [DataMember]
        public int ID_PERMISO_VUELO { get; set; }
        [DataMember]
        [Required(ErrorMessage="Debe tener un orden de Ruta")]
        public int ORDEN { get; set; }
        [DataMember]
        public int ID_ID_AERODROMO_ORIGEN { get; set; }
        [DataMember]
        public int ID_ID_AERODROMO_DESTINO { get; set; }
        [DataMember]
        public int ID_ID_AERODROMO_ORIGEN_2 { get; set; }
        [DataMember]
        public int ID_ID_AERODROMO_DESTINO_2 { get; set; }
        [DataMember]
        public bool FLG_ESTADO { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }

        public int NRO_REGISTRO { get; set; }
        [DataMember]
        [Display(Name = "Descripción de la ruta / Route(s) description")]
        [Required(ErrorMessage = "La ruta debe tener una descripción correcta")]
        public string DESC_RUTA { get; set; }

        [DataMember]
        public string ALTERNO_DESC_RUTA { get; set; }

        [DataMember]
        [MaxLength(10)]
        [Display(Name = "Nro. de Vuelo:")]
        public string NRO_VUELO { get; set; }
    }
}
