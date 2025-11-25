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
    public partial class T_GEND_FIRMA_INSPECCIONADO
    {
        [DataMember]
        public int ID_FIRMA_INSPECCIONADO { get; set; }

        [DataMember]
        public int ID_INSPECCION_LISTA_DSA { get; set; }

        [DataMember]
        public int ID_TIPO_DOCUMENTO { get; set; }
        
        [DataMember]
        public string NUMERO_DOCUMENTO { get; set; }

        [DataMember]
        public string NOMBRE_INSP { get; set; }

        [DataMember]
        public string APELLIDO_PATERNO_INSP { get; set; }

        [DataMember]
        public string APELLIDO_MATERNO_INSP { get; set; }

        [DataMember]
        public string DESC_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public string DESC_CARGO { get; set; }

        [DataMember]
        public string OBSERVACION_INSP { get; set; }

        [DataMember]
        public string NUMERO_TELEFONO { get; set; }

        [DataMember]
        public string CORREO { get; set; }

        [DataMember]
        [Display(Name = "Activo?")]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        public byte[] FIRMA { get; set; }

        [DataMember]
        public string FOTO_INSPECCIONADO { get; set; }

        [DataMember]        
        public bool FLG_FIRMO_INSPECCION { get; set; }

        [DataMember]
        public List<string> l_Correo_Idx { get; set; }
    }
}
