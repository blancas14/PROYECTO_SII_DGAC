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
    public partial class T_GEND_AERONAVE_SUCESO_AEREO : BEPaginacion
    {
        [DataMember]
        public int ID_AERONAVE_SUCESO { get; set; }

        [DataMember]
        public int ID_SUCESO_AEREO { get; set; }

        [DataMember]
        public string MATRICULA { get; set; }

        [DataMember]
        public string FABRICANTE { get; set; }

        [DataMember]
        public string MODELO { get; set; } 

        [DataMember]
        public string NUMERO_SERIE { get; set; }

        [DataMember]
        public string FECHA_FABRICACION { get; set; }

        [DataMember]
        public string PESO_AERONAVE { get; set; }

        [DataMember]
        public string PROPIETARIO_AERONAVE { get; set; }

        [DataMember]
        public string EXPLOTADOR_ARRENDADOR { get; set; }
    }
}
