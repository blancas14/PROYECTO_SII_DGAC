using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_INSPECTOR
    {
        public T_GENM_INSPECTOR() { }

        [DataMember]
        public string XIDINSPECTOR { get; set; }

        [DataMember]
        public string XDESCOORDINACION { get; set; }

        [DataMember]
        public string XNUMERODOC { get; set; }

        [DataMember]
        public string XNOMBRES { get; set; }

        [DataMember]
        public string XPATERNO { get; set; }

        [DataMember]
        public string XMATERNO { get; set; }

        [DataMember]
        public string XNOMBRECOMPLETO { get; set; }

        [DataMember]
        public DateTime FECHA_INICIO { get; set; }

        [DataMember]
        public DateTime FECHA_FIN { get; set; }

        [DataMember]
        public string TIPO_INSPECTOR { get; set; }

        [DataMember]
        public string XNOMBRECOMPLETO_INSPECTOR { get; set; }
        
        [DataMember]
        public int ID_INSPECTOR_USUARIO { get; set; }
        
        [DataMember]
        public int ID_USUARIO { get; set; }

        [DataMember]
        public string XID_PERSONA_NATURAL { get; set; }

        [DataMember]
        public string XID_TRABAJADOR { get; set; }

        [DataMember]
        public string XID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public string XID_DIRECCION_MTC { get; set; }

        [DataMember]
        public string COORDINACION_TECNICA { get; set; }

        [DataMember]
        public string DIRECCION_MTC { get; set; }

        [DataMember]
        public string FULLNAME_PERSONA_NATURAL { get; set; }

        [DataMember]
        public List<T_GENM_DIRECCION_MTC> T_GENM_DIRECCIONES_MTC { get; set; }

        [DataMember]
        public int ID_GIRO { get; set; }

        [DataMember]
        public int ID_HABILITACION { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string DES_CARGO { get; set; }

        [DataMember]
        public int ID_TIPO_INSPECTOR { get; set; }

        [DataMember]
        [Display(Name = "Dirección")]
        public int ID_DIRECCION_MTC { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public int ID_CARGO { get; set; }

        [DataMember]
        [Display(Name = "Foto")]
        public string ARCHIVO_FOTO { get; set; }
    }
}
