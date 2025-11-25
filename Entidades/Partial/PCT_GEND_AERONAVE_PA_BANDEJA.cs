using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_AERONAVE_PA_BANDEJA
    {
        public T_GEND_AERONAVE_PA_BANDEJA()
        {
        }

        [DataMember]
        public string XID_AERONAVE_PA_BANDEJA { get; set; }

        [DataMember]
        public string XID_AERONAVE_PA { get; set; }

        [DataMember]
        public string XID_BANDEJA { get; set; }

        [DataMember]
        public string XID_SITUACION_BANDEJA { get; set; }

        [DataMember]
        public string XID_USUARIO_ENVIO { get; set; }

        [DataMember]
        public string XID_USUARIO_ORIGEN { get; set; }

        [DataMember]
        public List<T_GENM_AERONAVE_PA> l_Genm_Aeronave_Matricula { get; set; }

        [DataMember]
        public List<T_GENM_PARTE_AERONAVE_PA> l_Genm_Parte_Aeronave_PA { get; set; }

        [DataMember]
        public List<T_MAE_ANO> l_TMae_Anio { get; set; }

        [DataMember]
        public List<T_GENM_PERSONA_JURIDICA> l_Genm_Persona_Juridica { get; set; }


        [DataMember]
        public List<T_GENM_MOTOR_AERONAVE_PA> l_Genm_Motor_Aeronave_Pa { get; set; }


        [DataMember]
        public List<T_GENM_PARTE_MOTOR_PA> l_Genm_Parte_Motor_PA { get; set; }

        [DataMember]
        public List<T_MAE_MES> l_TMae_Mes { get; set; }

        [DataMember]
        public List<T_GENM_HELICES_PA> l_Genm_Helice { get; set; }

        [DataMember]
        public List<T_GENM_PARTE_HELICES_PA> l_Genm_Parte_Helice_PA { get; set; }


    }
}
