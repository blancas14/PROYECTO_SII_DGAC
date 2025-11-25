using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_DATOS_INSPECCION_PA
    {
        public T_GENM_DATOS_INSPECCION_PA() { }

        [DataMember]
        public string XDATOSINSPECCIONPA { get; set; }

        [DataMember]
        public string XASIGINSPECCIONPA { get; set; }

        [DataMember]
        public string XASIGINSPECTORPA { get; set; }

        [DataMember]
        public string XLUGARINSPPA { get; set; }

        [DataMember]
        public string XLUGARTRAMO { get; set; }

        [DataMember]
        public string XAERONAVEPA { get; set; }

        [DataMember]
        public string XESTADOINSPECCIONPA { get; set; }

        [DataMember]
        public string XPAIS { get; set; }

        [DataMember]
        [Display(Name = "Matricula")]
        public string MATRICULA { get; set; }

        [DataMember]
        [Display(Name = "Numero de Serie")]
        public string NUMERO_SERIE { get; set; }

        [DataMember]
        [Display(Name = "Propietario")]
        public string XRAZONSOCIAL { get; set; }

        [DataMember]
        public string XCATEGORIAAERONAVE { get; set; }

        [DataMember]
        public string XDESRAP { get; set; }

        [DataMember]
        public string XESTADOAERONAVE { get; set; }

        [DataMember]
        public int XCOUNT { get; set; }

        [DataMember]
        public string XAERONAVE_PA_BANDEJA { get; set; }

        [DataMember]
        public string XCONTREGISTRO { get; set; }

        [DataMember]
        [Display(Name = "Frabricante Y Modelo")]
        public string XFABRIMODEL { get; set; }

        [DataMember]
        public string XPERSONA_JURIDICA { get; set; }

        [DataMember]
        public string XINSPECCION { get; set; }

        [DataMember]
        public string XDESCRIPINSPECCION { get; set; }

        [DataMember]
        public string XID_SITUACION_AERONAVE_PA { get; set; }

        [DataMember]
        public string XID_AERODROMO { get; set; }

        [DataMember]        
        public string XFEC_VENC_PESO_BAL { get; set; }

        [DataMember]
        public string XFEC_VENC_ALTIMERO { get; set; }

        [DataMember]
        public string XFEC_VENC_ESTATICA { get; set; }

        [DataMember]
        public string XFEC_VENC_COMP_MAG { get; set; }

        [DataMember]
        public string XFEC_VENC_VELOCIMETRO { get; set; }

        [DataMember]
        public string XFEC_VENC_ATC { get; set; }

    }
}
