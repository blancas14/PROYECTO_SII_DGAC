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
    public partial class T_GENM_CALIFICACION_COMLING_PVE : BEPaginacion
    {
   
        [DataMember]
        public string DESC_LENGUAJE_EXAMEN { get; set; }
         

        [DataMember]
        public string COD_EVALUACION_COMLING { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public string FLG_REVISADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public string FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        public int NRO_CALIFICADOR { get; set; }

        
    }
}
