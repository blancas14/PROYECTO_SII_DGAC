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
    public partial class T_MAE_TUPA : BEPaginacion
    {
        [DataMember]
        public int ID_TUPA { get; set; }
        [DataMember]
        [Display(Name = "Código :")]
        public string CODIGO { get; set; }
        [DataMember]
        [Display(Name = "Descripción :")]
        public string DESCRIPCION { get; set; }
        [DataMember]
        [Display(Name = "Duración del tramite en días :")]
        public string DURACION_TRAMITE { get; set; }
        [DataMember]
        [Display(Name = "Pertenece a Certificaciones ? :")]
        public bool MODULO_CERTIF { get; set; }
        [DataMember]
        [Display(Name="Activo ?")]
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
