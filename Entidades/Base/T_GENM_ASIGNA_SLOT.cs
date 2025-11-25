using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static Entidades.BEListaAsientos;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_ASIGNA_SLOT : BEPaginacion
    {
        [DataMember]
        public int ID_ASIGNA_SLOT { get; set; }

        [DataMember]
        public int ID_ARCHIVO_SLOT { get; set; }

        [DataMember]
        public string FLIGHT { get; set; }

        [DataMember]
        public string AIRPORT { get; set; }

        [DataMember]
        public string SEASON { get; set; }

        [DataMember]
        public string AD { get; set; }

        [DataMember]
        public string SEATS { get; set; }

        [DataMember]
        public string AIRCRAFT { get; set; }

        [DataMember]
        public string OD { get; set; }

        [DataMember]
        public string VIA { get; set; }

        [DataMember]
        public DateTime S_DATE_UTC { get; set; }

        [DataMember]
        public string S_TIME_UTC { get; set; }

        [DataMember]
        public string R_TIME_UTC { get; set; }

        [DataMember]
        public DateTime S_DATE_LT { get; set; }

        [DataMember]
        public string S_TIME_LT { get; set; }

        [DataMember]
        public string R_TIME_LT { get; set; }

        [DataMember]
        public string RSN { get; set; }

        [DataMember]
        public string SERV { get; set; }

        [DataMember]
        public string TERMINAL { get; set; }

        [DataMember]
        public DateTime FECHA_BAJA { get; set; }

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
