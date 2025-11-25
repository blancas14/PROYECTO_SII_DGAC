using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_DATOS_HELICOPTERO_NO
    {
        public T_GENM_DATOS_HELICOPTERO_NO() { }

        [DataMember]
        public string XID_DATOS_HELICOPTERO_NO { get; set; }

        [DataMember]
        public string XID_DATOS_BASICO_NO { get; set; }

        [DataMember]
        public string XID_SUCESO_NO { get; set; }

        [DataMember]
        public string XID_TIPO_HELICOPTERO_PA { get; set; }

        [DataMember]
        public string XID_MODELO_PA { get; set; }

        [DataMember]
        public string XID_FABRICANTE_PA { get; set; }

        [DataMember]
        public List<T_GENM_DATOS_HELICOPTERO_NO> l_T_GENM_DATOS_HELICOPTERO_NO { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_HELICOPTERO_PA> l_T_MAE_TIPO_HELICOPTERO_PA { get; set; }

        [DataMember]
        public List<T_GENM_FABRICANTE_PA> l_T_GENM_FABRICANTE_PA { get; set; }

        [DataMember]
        public List<T_GENM_MODELO_PA> l_T_GENM_MODELO_PA { get; set; }

        [DataMember]
        public int ITEM { get; set; }

        [DataMember]
        public string MATRICULA { get; set; }

        [DataMember]
        public string HORA_TSN_HORA { get; set; }

        [DataMember]
        public string HORA_TSO_HORA { get; set; }

        [DataMember]
        public string DESC_FABRICANTE_HELICOP { get; set; }

        [DataMember]
        public string DESC_MODELO_HELICOP { get; set; }

        [DataMember]
        public string COD_SUCESO { get; set; }

        [DataMember]
        public string DESC_POSICION { get; set; }

        [DataMember]
        public string HORA_TSN_CICLO { get; set; }

        [DataMember]
        public string HORA_TSO_CICLO { get; set; }

        [DataMember]
        public int FLG_ENVIADO { get; set; }
    }
}
