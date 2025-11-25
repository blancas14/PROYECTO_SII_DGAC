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
    public partial class T_GEND_ACCIDENTES_AEREO_PA : BEPaginacion
    {
        [DataMember]
        public int ID_ACCIDENTE_AEREO_PA { get; set; }

        [DataMember]
        public int ID_AERONAVE_PA { get; set; }

        [DataMember]
        public int CONTREGISTRO { get; set; }

        [DataMember]
        public int CORRE { get; set; }

        [DataMember]
        public string TIP_ACCIDENTE { get; set; }

        [DataMember]
        public DateTime FEC_ACCIDENTE { get; set; }

        [DataMember]
        public string HORA_ACCIDENTE { get; set; }

        [DataMember]
        public int ID_PAIS { get; set; }

        [DataMember]
        public string UBIGEO { get; set; }

        [DataMember]
        public string NOM_PILOTO { get; set; }

        [DataMember]
        public string NOM_COPILOTO { get; set; }

        [DataMember]
        public int ID_INSPECTOR1 { get; set; }

        [DataMember]
        public int ID_INSPECTOR_2 { get; set; }

        [DataMember]
        public string FEC_INFORME { get; set; }

        [DataMember]
        public string DESC_INFORME { get; set; }

        [DataMember]
        public string FEC_FINAL { get; set; }

        [DataMember]
        public string ID_TIPO_DANIO { get; set; }

        [DataMember]
        public int MUERTOS_TRIP { get; set; }

        [DataMember]
        public int MUERTOS_TOT { get; set; }

        [DataMember]
        public int GRAVES_TRIP { get; set; }

        [DataMember]
        public int GRAVES_TOT { get; set; }

        [DataMember]
        public int LEVES_TRIP { get; set; }

        [DataMember]
        public int LEVES_TOT { get; set; }

        [DataMember]
        public int CANT_TRIP { get; set; }

        [DataMember]
        public int CANT_PASJ { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_LUGAR_TRAMO { get; set; }

        [DataMember]
        public string DESC_INFINAL { get; set; }

    }
}
