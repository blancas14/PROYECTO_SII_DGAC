using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_PERMISO_VUELO_AUT
    {
        public T_GENM_PERMISO_VUELO_AUT() { }

        [DataMember]
        [Required(ErrorMessage="No existe el identificador del permiso de vuelo")]
        public string XID_PERMISO_VUELO { get; set; }

        [DataMember]
        public string XID_PAIS { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string XID_TIPO_LICENCIA { get; set; }

        [DataMember]
        public string XID_TIPO_FUNCION { get; set; }

        [DataMember]
        public string XID_NACIONALIDAD { get; set; }

        [DataMember]
        public List<string> XTIPO_ACTIVIDAD { get; set; }

        [DataMember]
        public bool OUT_FLG_RESULT { get; set; }

        [DataMember]
        public string OUT_MESSAGE  { get; set; }

        [DataMember]
        public string STR_FEC_SOLICITUD { get; set; }

        [DataMember]
        public List<T_MAE_PV_SITUACION_PERMISO> l_MAE_PV_SITUACION_PERMISO  { get; set; }

        [DataMember]
        [Required(ErrorMessage = "No existe el identificador, contador, del permiso de vuelo")]
        public string XCONT_PERMISO { get; set; }

        /*PERMISO DE VUELO INTERNACIONAL*/
        [DataMember]
        public string STR_DOC_OBRA_DGAC { get; set; }
        [DataMember]
        public string DESC_MOTIVO_VUELO { get; set; }
        [DataMember]
        public string DESC_MERCANCIAS_PELIGROSAS { get; set; }
        [DataMember]
        public string DESC_ADELANTO_DEMORA { get; set; }
        [DataMember]
        public string DESC_TIPO_SOLICITUD { get; set; }

        [DataMember]
        public string XFECHA_INICIO { get; set; }

        [DataMember]
        public string XFECHA_FIN { get; set; }

        [DataMember]
        [Display(Name = "Número de pasajeros / Number of Passengers:")]
        public string NUMERO_PASAJEROS { get; set; }

        [DataMember]
        [Display(Name = "(Adelanto / Demora) / (Ahead of Schedule / Delay):")]
        public string XADELANTO_DEMORA { get; set; }

        [DataMember]
        public string XID_EMISION_PV { get; set; }

        [DataMember]
        public T_GENM_OPERADOR_PERMISO_AUT o_T_GENM_OPERADOR_PERMISO_AUT { get; set; }
    }
}
