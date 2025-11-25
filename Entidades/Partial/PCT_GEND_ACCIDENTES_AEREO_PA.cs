using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_ACCIDENTES_AEREO_PA
    {
        public T_GEND_ACCIDENTES_AEREO_PA() { }

        [DataMember]
        public string XID_ACCIDENTE_AEREO_PA { get; set; }

        [DataMember]
        public string XID_AERONAVE_PA { get; set; }

        [DataMember]
        public string XCONTREGISTRO { get; set; }

        [DataMember]
        public string DESC_DANIO { get; set; }
        [DataMember]
        public string FECHA { get; set; }
        [DataMember]
        public string NOM_PAIS { get; set; }
        [DataMember]
        public string LUGAR { get; set; }

        [DataMember]
        public string XID_BANDEJA { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        public string MATRICULA { get; set; }

        [DataMember]
        public string NUMERO_SERIE { get; set; }

        [DataMember]
        public string MARCA_MODELO { get; set; }

        [DataMember]
        public string DESC_SITUACION { get; set; }

        [DataMember]
        public string XDEPARTAMENTO { get; set; }

        [DataMember]
        public string XPROVINCIA { get; set; }

        [DataMember]
        public string XDISTRITO { get; set; }

        [DataMember]
        public string XID_LUGAR_TRAMO { get; set; }

        [DataMember]
        public string XID_INSPECTOR1 { get; set; }

        [DataMember]
        public string XID_INSPECTOR_2 { get; set; }

        [DataMember]
        public string XPAIS { get; set; }

        [DataMember]
        public string XID_TIPO_ACCIDENTE { get; set; }

        [DataMember]
        public string XID_INSPECTOR_PA { get; set; }

        [DataMember]
        public string XLUGARTRAMO { get; set; }

        [DataMember]
        public int FLG_MIGRADO { get; set; }

        [DataMember]
        public string XID_INSPECTOR_PA_1 { get; set; }

        [DataMember]
        public string XID_INSPECTOR_PA_2 { get; set; }

    }
}
