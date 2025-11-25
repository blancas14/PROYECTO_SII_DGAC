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
    public partial class T_GENM_SOLICITANTE_PERMISO_AUT
    {
        [DataMember]
        public int ID_SOLICITANTE { get; set; }

        [DataMember]
        public int ID_HPERSONA_JURIDICA { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        public int ID_PAIS { get; set; }

        [DataMember]
        public string DIRECCION { get; set; }

        [DataMember]
        public string NOMBRE_REPRESENTANTE { get; set; }

        [DataMember]
        public string APELLIDO_REPRESENTANTE { get; set; }

        [DataMember]
        public int ID_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public string NUM_DOCUMENTO { get; set; }

        [DataMember]
        public string CORREO { get; set; }

        [DataMember]
        public int ID_PAIS_TELEFONO { get; set; }

        [DataMember]
        public string NUM_TELEFONO { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public string NUMERO_TELEFONO { get; set; }

        [DataMember]
        public bool FLG_RUC { get; set; }

        [DataMember]
        public string RUC { get; set; }
        
        /*PERMISO DE VUELO INTERNACIONAL*/
        [DataMember]
        public string CORREO_OPERADOR { get; set; }
        [DataMember]
        public string NUM_TELEFONO_OPERADOR { get; set; }
        [DataMember]
        public string DIRECCION_REPRESENTANTE { get; set; }
        [DataMember]
        public string CARGO_REPRESENTANTE { get; set; }
        [DataMember]
        public string NOMBRE_FACTURA { get; set; }
        [DataMember]
        public string DIRECCION_FACTURA { get; set; }
        [DataMember]
        public string CORREO_FACTURA { get; set; }
        [DataMember]
        public string NUM_TELEFONO_FACTURA { get; set; }


        [DataMember]
        public bool FLG_RUC_FBO { get; set; }
        [DataMember]
        [Display(Name = "RUC:")]
        public string RUC_FBO { get; set; }
        [DataMember]
        [Display(Name = "Razon Social / Name:")]
        public string NOMBRE_FBO { get; set; }
        [DataMember]
        [Display(Name = "Dirección / Address:")]
        public string DIRECCION_FBO { get; set; }

        [DataMember]
        public string ID_PERFIL_USUARIO_PV { get; set; }
    }
}
