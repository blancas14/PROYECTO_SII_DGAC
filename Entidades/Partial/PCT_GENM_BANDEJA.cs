using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_BANDEJA
    {
        public T_GENM_BANDEJA()
        {
        }

        [DataMember]
        public string XUSUARIO { get; set; }

        [DataMember]
        public string XIDPERSONAJURIDICA { get; set; }

        [DataMember]
        public string XRAZONSOCIAL { get; set; }

        [DataMember]
        public string XFLG_USUARIO_INTERNO { get; set; }
        
        [DataMember]
        public string FLG_RECEPCIONADO { get; set; }

        [DataMember]
        public string MATRICULA { get; set; }

        [DataMember]
        public string NUMERO_SERIE { get; set; }

        [DataMember]
        public string XAERONAVE_PA_BANDEJA { get; set; }

        [DataMember]
        public string XBANDEJA { get; set; }

        [DataMember]
        public string XAERONAVE_PA { get; set; }
     
        [DataMember]
        public string XMODELO_PA { get; set; }

        [DataMember]
        public string XFABRICANTE_PA { get; set; }
       
        [DataMember]
        public string XESTADO_AERONAVE { get; set; }

        [DataMember]
        public string XCATEGORIAAERONAVE { get; set; }

        [DataMember]
        public string XDESRAP { get; set; }

        [DataMember]
        public int XTIPOASIGNACION { get; set; }

        [DataMember]
        public int XSITUACIONBANDEJA { get; set; }

        [DataMember]
        public int XCOUNT { get; set; }

        [DataMember]
        public int XTOTAL { get; set; }

        [DataMember]
        public int XINSPECCION { get; set; }

        [DataMember]
        public string XDESCRIPINSPECCION { get; set; }

        [DataMember]
        public string XCONTREGISTRO { get; set; }

        [DataMember]
        public string DES_TIPO_AERONAVE { get; set; }

        [DataMember]
        public string DES_TIPO_SERVICIO { get; set; }

        [DataMember]
        public string DES_REGISTRO_AERONAVE { get; set; }

        [DataMember]
        public int CONTREGISTRO { get; set; }

        public List<T_GENM_PERSONA_JURIDICA> T_Genm_Persona_Juridica { get; set; }
        public List<T_MAE_TIPO_AERONAVE_PA> T_Mae_Tipo_Aeronave_PA { get; set; }
        public List<T_GENM_BANDEJA> l_T_Genm_Bandeja { get; set; }

        [DataMember]
        public T_GENM_AERONAVE_PA T_Genm_Aeronave_PA { get; set; }

        [DataMember]
        public List<T_GENM_MOTOR_AERONAVE_PA> l_T_Genm_Motor_PA { get; set; }

        [DataMember]
        public List<T_GENM_HELICES_PA> l_T_Genm_Helice_PA { get; set; }

        [DataMember]
        public List<T_GENM_CAMBIO_MATRICULA_PA> l_T_Genm_Cambio_Matricula { get; set; }

        [DataMember]
        public List<T_GENM_CAMBIO_PROPIETARIO_PA> l_T_Genm_Cambio_Propietario { get; set; }
    }
}
