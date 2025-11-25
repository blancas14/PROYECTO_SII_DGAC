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
    public partial class T_GENM_HELIPUERTO : BEPaginacion
    {
        
        [DataMember]
        public int ID_HELIPUERTO { get; set; }
        
        [DataMember]
        [Display(Name = "Helipuerto")]
        public string DESCRIPCION { get; set; }
 
        [DataMember]
        public int ID_DEPARTAMENTO { get; set; }
        
        [DataMember]
        public int ID_PROVINCIA { get; set; }
        
        [DataMember]
        public int ID_DISTRITO { get; set; }

        [DataMember]
        public int ID_PAIS { get; set; }

        [DataMember]
        public int ID_CIUDAD { get; set; }

        [DataMember]
        [Display(Name = "Activo?")]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        [Display(Name = "OACI")]
        public string OACI { get; set; }

        [DataMember]
        [Display(Name = "IATA")]
        public string IATA { get; set; }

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
