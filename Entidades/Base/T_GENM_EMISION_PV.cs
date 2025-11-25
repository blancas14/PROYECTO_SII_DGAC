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
    public partial class T_GENM_EMISION_PV : BEPaginacion
    {
        [DataMember]
        public int ID_EMISION_PV { get; set; }
        [DataMember]
        public int ID_PERMISO_VUELO { get; set; }
        [DataMember]
        public int CONT_PERMISO { get; set; }
        [DataMember]
        [Display(Name="Numeración del permiso :")]
        [Required(ErrorMessage = "Debe ingresar una numeración")]
        public string NUMERACION { get; set; }
        [DataMember]
        public int ID_ANO { get; set; }
        [DataMember]
        [Display(Name = "Observación :")]
        public string OBS_EMISION { get; set; }
        [DataMember]
        public DateTime FEC_EMISION { get; set; }
        [DataMember]
        public bool FLG_ACTIVO { get; set; }
        [DataMember]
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
