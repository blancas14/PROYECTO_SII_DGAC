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
    public partial class T_GENM_EXPEDIENTE_LICENCIA : BEPaginacion
    {
        [DataMember]
        public int ID_EXPEDIENTE_LICENCIA { get; set; }

        [DataMember]
        public int ID_PERSONAL_AERONAUTICO { get; set; }
    
        [DataMember]
        public int ID_LEGAJO { get; set; }

        [DataMember]
        public int ID_LICENCIA { get; set; }

        [DataMember]
        [Display(Name = "Tipo Archivo")]
        public int ID_TIPO_EXPEDIENTE_LIC { get; set; }

        [DataMember]
        public string RUTA { get; set; }


        [DataMember]
        public string NOMBRE_ARCHIVO { get; set; }

        [DataMember]
        [Display(Name= "Observación")]
        public string OBSERVACION { get; set; }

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
