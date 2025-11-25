using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_ORDEN_INSPECCION : BEPaginacion
    { 
        [DataMember]
        public string XCORRELATIVO { get; set; }

        [DataMember]
        public string XFECHAREGISTRO { get; set; }

        [DataMember]
        public string XFECHAREGINICIO { get; set; }

        [DataMember]
        public string XFECHAREGFIN { get; set; }

        [DataMember]
        public string XTIPO_ACTIVIDAD { get; set; }

        [DataMember]
        [Display(Name = "Inspector")]
        public string XINSPECTOR { get; set; }

        [DataMember]
        [Display(Name = "Coordinación Técnica")] 
        public string XCOORDINACION_TECNICA { get; set; }

        [DataMember]
        [Display(Name = "Coordinador Técnico")]
        public string XCOORDINADOR_TECNICO { get; set; }


        [DataMember]
        [Display(Name = "Director")]
        public string XDIRECTOR { get; set; }

        [DataMember]
        [Display(Name = "Dirección")]
        public string XDIRECCION { get; set; }

        [DataMember]
        [Display(Name = "Evaluado")]
        public string XEVALUADO { get; set; }

        [DataMember]
        [Display(Name = "Compañia")]
        public string XCOMPANIA { get; set; }

        [DataMember]
        [Display(Name = "Motivo")]
        public string XMOTIVO { get; set; }

        [DataMember]
        [Display(Name = "Fecha Inicio")]
        public string XFECHAINICIO { get; set; }

        [DataMember]
        [Display(Name = "Fecha Fin")] 
        public string XFECHAFIN { get; set; }

        [DataMember]
        [Display(Name = "Lugar")]
        public string XLUGAR { get; set; }

        [DataMember]
        [Display(Name = "Comprobante Pago")]
        public string XCOMPROBANTE { get; set; }

        [DataMember]
        public string XMONEDA { get; set; }

        [DataMember]
        public double XVIATICO { get; set; }

        [DataMember]
        public string X_VIATICO { get; set; }

        [DataMember]
        public double XPSJTERRESTRE { get; set; }

        [DataMember]
        public string X_PSJTERRESTRE { get; set; }

        [DataMember]
        public double XPSJAEREO { get; set; }

        [DataMember]
        public string X_PSJAEREO { get; set; }

        [DataMember]
        public double XMOVILIDAD { get; set; }

        [DataMember]
        public string X_MOVILIDAD { get; set; }

        [DataMember]
        public string XESTADO { get; set; }

        [DataMember]
        public string XCNTDIAS { get; set; }
          
        [DataMember]
        public string XTIPOINSPECCION { get; set; } 
    }
}
