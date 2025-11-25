using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TIPO_ARCHIVO_EXTRANET
    {
        public T_MAE_TIPO_ARCHIVO_EXTRANET()
        {
        }

        [DataMember]
        public string XID_TIPO_ARCHIVO_EXTRANET { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public int ID_USUARIO { get; set; }

        [DataMember]
        public int ID_TIPO_ARCHIVO_ORIGEN { get; set; }

        [DataMember]
        public int ID_ANO { get; set; }

        [DataMember]
        public string DESC_ANIO { get; set; }

        [DataMember]
        public string DESC_ARCHIVO { get; set; }

        [DataMember]
        [Display(Name = "Tipo Carpeta")]
        public List<string> XTIPO_ARCHIVO { get; set; }

        [DataMember]        
        public string XID_TIPO_ARCHIVO { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_ARCHIVO_EXTRANET> T_Mae_Tipo_Archivo { get; set; }
         
    }
}
