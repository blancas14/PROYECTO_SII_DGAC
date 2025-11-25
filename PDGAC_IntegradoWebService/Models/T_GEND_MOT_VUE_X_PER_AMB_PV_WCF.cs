using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace PDGAC_IntegradoWebService.Models
{
    [DataContract]
    [Serializable]
    public class T_GEND_MOT_VUE_X_PER_AMB_PV_WCF
    {
        [DataMember]
        public string ID_MOT_VUE_X_PER_AMB_PV { get; set; }
        [DataMember]
        public string ID_PERMISO_AMBITO_AUT { get; set; }
        [DataMember]
        public string ID_MOTIVO_VUELO_PV { get; set; }
        [DataMember]
        public string DESC_ESP { get; set; }
        [DataMember]
        public string DESC_ENG { get; set; }
    }
}