using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    
    public partial class T_GENM_AUTORIZACION 
    {
        [DataMember]
        public string XAUTORIZACION { get; set; }
        [DataMember]
        public string XPERSONA_JURIDICA { get; set; }
        
        [DataMember]
        [Display(Name = "Tipo Autorización")]
        [Required(ErrorMessage = "Debe seleccionar el tipo de autorización")]
        public string XTIPO_AUTORIZACION { get; set; }
        [Display(Name = "Autorizaciones")]        
        [Required(ErrorMessage = "Debe seleccionar la autorización")]
        public string XTIPO_AUTORIZACION_ORIGEN { get; set; }
        [DataMember]
        [Display(Name = "Estado")]
        [Required(ErrorMessage = "Debe seleccionar la tipo de estado")]
        public string XESTADO_AUTO_CERT { get; set; }
        [DataMember]
        [Display(Name = "Tipo Autorización")]
        public string TIPO_AUTORIZACION { get; set; }
        [DataMember]
        [Display(Name = "Autorizacion")]
        public string TIPO_AUTORIZACION_ORIGEN { get; set; }
        [DataMember]
        public string TIPO { get; set; }//Valor No encriptado del tipo autorizacion origen
        [DataMember]
        [Display(Name = "Estado")]
        public string TIPO_ESTADO { get; set; }
        [DataMember]
        public List<T_GENM_CONTACTO_AUTORIZACION> ListaContactoAutorizacion { get; set; }
        [DataMember]
        public string XNACIONALIDAD { get; set; }
        [DataMember]
        public string XTIPO_USUARIO { get; set; }

        //PARA HISTORICOS
        [DataMember]
        public string DESCRIPCION { get; set; }
        [DataMember]
        public string DESC_ESTADO { get; set; }
        [DataMember]
        public string LOGIN { get; set; }
        [DataMember]
        public string FEC_HISTORICO { get; set; }

        [DataMember]
        public string FECHA_INICIO_H { get; set; }
        [DataMember]
        public string FECHA_CADUCIDAD_H { get; set; }
        [DataMember]
        public string XID_HISTORICO { get; set; }
        [DataMember]
        public string SITUACION { get; set; }
        [DataMember]
        [Display(Name = "Tipo Actividad")]
        public string XTIPO_ACTIVIDAD { get; set; }
        [DataMember]
        public string CADENA_TIPO_ACTIVIDAD { get; set; }
        [DataMember]
        [Display(Name = "Renovación")]
        public bool FLG_RENOVACION { get; set; }
    }
}
