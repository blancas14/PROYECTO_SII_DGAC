using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_CONTENIDO_LISTA_DSA
    {
        public T_GENM_CONTENIDO_LISTA_DSA() { }
       
        [DataMember]
        public string XID_CONTENIDO_LISTA_DSA { get; set; }

        [DataMember]
        public string XID_LISTA_VERIFICACION_DSA { get; set; }

        [DataMember]
        public string DESC_LISTA { get; set; }

        [DataMember]
        [Required]
        [Display(Name = "Tipos")]
        public List<int> ID_CONTENEDORES_DSA { get; set; }

        [DataMember]
        public string XID_CONTENEDOR_DSA { get; set; }

        [DataMember]
        public List<T_MAE_CONTENEDOR_DSA> l_T_MAE_CONTENEDOR_DSA { get; set; }

        [DataMember]
        public List<T_GENM_CONTENIDO_LISTA_DSA> l_T_Contenido_Lista_DSA { get; set; }

        [DataMember]
        public string XID_ITEM_INSP_LISTA_DSA { get; set; }

        [DataMember]
        public int ID_RESULTADO_LISTA_DSA { get; set; }

        [DataMember]
        public string OBSERVACION { get; set; }

        [DataMember]
        public string NOMBRE_LISTA { get; set; }

        [DataMember]
        public string CODIFICACION_PELIGRO { get; set; }        

        [DataMember]
        public string XID_RAP_LISTA_DSA { get; set; }

        [DataMember]
        public string DESC_RAP_LISTA { get; set; }

        [DataMember]
        public int ID_TIPO_ORIENTACION_LV { get; set; }

        [DataMember]
        public int ID_TIPO_CONFIGURACION { get; set; }

        [DataMember]
        public int ID_TIPO_CUMPLIMIENTO { get; set; }

        [DataMember]
        public string DESC_UMBRAL { get; set; }

        [DataMember]
        public int ID_UMBRAL_LV { get; set; }

        [DataMember]
        public int ID_TIPO_CUMPLIMIENTO_02 { get; set; }

        [DataMember]
        public int ID_TIPO_CUMPLIMIENTO_03 { get; set; }

        [DataMember]
        public int ID_TIPO_CUMPLIMIENTO_04 { get; set; }

        [DataMember]
        public string DESC_UMBRAL_01 { get; set; }

        [DataMember]
        public string DESC_UMBRAL_02 { get; set; }

        [DataMember]
        public string DESC_UMBRAL_03 { get; set; }

        [DataMember]
        public string DESC_UMBRAL_04 { get; set; }

        [DataMember]
        public int CANTIDAD_ARCHIVOS { get; set; }

    }
}
