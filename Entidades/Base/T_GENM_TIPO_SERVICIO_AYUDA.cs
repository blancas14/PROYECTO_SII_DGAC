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
    public partial class T_GENM_TIPO_SERVICIO_AYUDA : BEPaginacion
    {
        [DataMember]
        public int ID_TIPO_SERVICIO_AYUDA { get; set; }
        [DataMember]
        public int ID_AERODROMO { get; set; }
        [DataMember]
        public string DESCRIPCION { get; set; }
        [DataMember]
        [Display(Name="Vigente?")]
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
        public string TIPO { get; set; }
    }
}
