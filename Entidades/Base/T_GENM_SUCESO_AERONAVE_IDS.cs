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
    public partial class T_GENM_SUCESO_AERONAVE_IDS
    {
        [DataMember]
        public int ID_SUCESO_AERONAVE_IDS { get; set; }

        [DataMember]
        public int ID_AERONAVE_IDS { get; set; }

        [DataMember]
        [Display(Name = "Causa del Fallo, Defecto o Mal Funcionamiento")]
        public int ID_CAUSA_FALLO_IDS { get; set; }

        [DataMember]
        [Display(Name = "Descripción del Suceso")]
        public string OBS_SUCESO_1 { get; set; }

        [DataMember]
        public string OBS_SUCESO_2 { get; set; }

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
