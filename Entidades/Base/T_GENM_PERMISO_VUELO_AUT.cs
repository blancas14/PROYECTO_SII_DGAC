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
    public partial class T_GENM_PERMISO_VUELO_AUT
    {
        [DataMember]
        public int ID_PERMISO_VUELO { get; set; }

        [DataMember]
        public int ID_PAIS { get; set; }

        /*DATOS DEL PERMISO AMBITO AUT*/
        public T_GENM_PERMISO_AMBITO_AUT o_GENM_PERMISO_AMBITO_AUT { get; set; }

        /*DATOS DEL SOLICITANTE*/
        [DataMember]
        public T_GENM_SOLICITANTE_PERMISO_AUT o_GENM_SOLICITANTE_PERMISO_AUT { get; set; }

        /*INFORMACION DE AERONAVES*/
        [DataMember]
        public T_MAE_MATERIAL_AERONAUTICO_AUT o_MAE_MATERIAL_AERONAUTICO_AUT { get; set; }

        [DataMember]
        public List<T_MAE_MATERIAL_AERONAUTICO_AUT> l_MAE_MATERIAL_AERONAUTICO_AUT { get; set; }

        [DataMember]
        public string DIAS_OPERACION { get; set; }

        /*LUGARES DE OPERACION*/
        [DataMember]
        public T_GEND_PERMISO_OPERACION_AUT o_GEND_PERMISO_OPERACION_AUT { get; set; }

        [DataMember]
        public List<T_GEND_PERMISO_OPERACION_AUT> l_GEND_PERMISO_OPERACION_AUT { get; set; }

        [DataMember]
        public List<BEOperacion> l_BEOperacion { get; set; }

        /*BASE DE OPERACION*/
        [DataMember]
        public T_GEND_PERMISO_OPERACION_AUT o_GEND_PERMISO_OPERACION_BASE_AUT { get; set; }

        [DataMember]
        public List<T_GEND_PERMISO_OPERACION_AUT> l_GEND_PERMISO_OPERACION_BASE_AUT { get; set; }


        /*LUGARES DE OPERACION POR AERONAVE*/
        [DataMember]
        public List<T_GEND_OPERACION_AERONAVE_AUT> l_GEND_OPERACION_AERONAVE_AUT { get; set; }

        /*PERSONAL AEREO INVOLUCRADO*/
        [DataMember]
        public T_GEND_PERSONAL_PERMISO_AUT o_GEND_PERSONAL_PERMISO_AUT { get; set; }

        [DataMember]
        public List<T_GEND_PERSONAL_PERMISO_AUT> l_GEND_PERSONAL_PERMISO_AUT { get; set; }

        /*FILES ADJUNTADOS*/
        [DataMember]
        public List<T_GEND_FILE_PERMISO_AUT> l_GEND_FILE_PERMISO_AUT { get; set; }

        /*CONCEPTO_TUPA*/
        [DataMember]
        public T_GENM_CONCEPTO_TUPA o_GENM_CONCEPTO_TUPA { get; set; }
 
        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public bool FLG_VIEW_PAGO { get; set; }

        [DataMember]
        public List<BN_ViewPagos> L_BN_ViewPagos { get; set; }

        /*PERMISO DE VUELO INTERNACIONAL*/
        [DataMember]
        public bool FLG_DOC_OBRA_DGAC { get; set; }
        [DataMember]
        public string NRO_PASAJEROS { get; set; }
        [DataMember]
        public DateTime FECHA_ARRIBO { get; set; }
        [DataMember]
        public DateTime FECHA_DESPEGUE { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_ADJUNTO_AUT> l_MAE_TIPO_ADJUNTO_AUT{ get; set; }
        [DataMember]
        public List<T_GEND_RUTA_AERODROMO_AUT> l_GEND_RUTA_AERODROMO_AUT { get; set; }

        [DataMember]
        public string OBS_PERMISO_VUELO { get; set; }

        [DataMember]
        [Display(Name = "Mercancias Peligrosas:")]
        public bool MERCANCIA_PELIGROSA { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        public bool FLG_AUT_FLOTA_AERONAVE { get; set; }
        [DataMember]
        public bool FLG_AUT_FLOTA_PERSONAL { get; set; }

    }
}
