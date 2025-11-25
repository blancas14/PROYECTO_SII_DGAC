using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_EXPEDIENTE_LICENCIA
    {
        public T_GENM_EXPEDIENTE_LICENCIA() { }

        [DataMember]
        public string XID_EXPEDIENTE_LICENCIA { get; set; }

        [DataMember]
        public string XID_PERSONAL_AERONAUTICO { get; set; }

        [DataMember]
        public string NRO_LEGAJO { get; set; }

        [DataMember]
        public string XID_LICENCIA { get; set; }

        [DataMember]
        public string XID_TIPO_EXPEDIENTE_LIC { get; set; }
        
        [DataMember]
        public string TIPO_LICENCIA { get; set; }

        [DataMember]
        public string XID_TIPO_LICENCIA { get; set; }

        [DataMember]
        public string NOMBRE { get; set; }

        [DataMember]
        public string TIPO_EXPEDIENTE { get; set; }

        [DataMember]
        public byte[] REPORTE_PDF { get; set; }

        [DataMember]
        public string TITULO { get; set; }

        [DataMember]
        public int ID_OLD_PERSONAL { get; set; }

        [DataMember]
        public int ID_OLD_TIPO_LICENCIA { get; set; }

        [DataMember]
        public int ID_OLD_TIPO_EXPEDIENTE { get; set; }

        [DataMember]
        public int ID_OLD_COD_DIGI { get; set; }
        
        [DataMember]
        public string OLD_NOMBRE_ARCHIVO { get; set; }

        [DataMember]
        public string OLD_MIME_TYPE { get; set; }

        [DataMember]
        public string LOGIN { get; set; }
    }
}
