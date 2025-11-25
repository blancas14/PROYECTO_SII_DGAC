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
    public partial class T_GENM_DATOS_BASICO_NAV_NO
    {
        [DataMember]
        public int ID_DATOS_BASICO_NO { get; set; }

        [DataMember]
        public int ID_SUCESO_NO { get; set; }

        [DataMember]
        public int ID_AERONAVE_PA { get; set; }

        [DataMember]
        [Display(Name = "Matrícula")]
        public string MATRICULA { get; set; }

        [DataMember]
        [Display(Name = "Tipo Aeronave")]
        public int ID_MODELO_PA { get; set; }

        [DataMember]
        public int ID_TIPO_AERONAVE_PA { get; set; }

        [DataMember]
        [Display(Name = "Serie")]
        public string NRO_SERIE { get; set; }

        [DataMember]
        [Display(Name = "Origen")]
        public int ID_AERODROMO_ORIGEN { get; set; }

        [DataMember]
        [Display(Name = "Destino")]
        public int ID_AERODROMO_DESTINO { get; set; }

        [DataMember]
        [Display(Name = "Rumbo")]
        public string RUMBO { get; set; }

        [DataMember]
        [Display(Name = "Velocidad")]
        public decimal VELOCIDAD { get; set; }

        [DataMember]
        [Display(Name = "Nivel Vuelo/Altitud")]
        public decimal NIVEL_VUELO_ALTITUD { get; set; }

        [DataMember]
        [Display(Name = "IAS")]
        public string IAS { get; set; }

        [DataMember]
        [Display(Name = "EDOPS")]
        public bool FLG_EDTOPS { get; set; }

        [DataMember]
        [Display(Name = "FIR")]
        public string FIR { get; set; }

        [DataMember]
        public List<T_GENM_AERONAVE_PA> T_GENM_AERONAVE_PA { get; set; }

        [DataMember]
        public List<T_MAE_AERODROMO> T_MAE_AERODROMO { get; set; }

        [DataMember]
        public List<T_GENM_FABRICANTE_PA> l_T_GENM_FABRICANTE_PA { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_MODELO_PA> l_T_MAE_MODELO_TIPO_AERONAVE_PA { get; set; }

        [DataMember]
        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        [Display(Name = "TSN (HH:MM)")]
        public int TSN_HORA { get; set; }

        [DataMember]
        public int TSN_MINUTO { get; set; }

        [DataMember]
        [Display(Name = "TSN (CICLO)")]
        public int TSN_CICLO { get; set; }

        [DataMember]
        [Display(Name = "TSLMC (HH:MM)")]
        public int TSLMC_HORA { get; set; }

        [DataMember]
        public int TSLMC_MINUTO { get; set; }

        [DataMember]
        [Display(Name = "TSLMC (CICLO)")]
        public int TSLMC_CICLO { get; set; }

        [DataMember]
        [Display(Name = "Fabricante")]
        public int ID_FABRICANTE_PA { get; set; }

        [DataMember]
        public List<T_MAE_UNIDAD_MEDIDA_NO> T_MAE_UNIDAD_MEDIDA_NO { get; set; }

        [DataMember]
        [Display(Name = "Fase Vuelo")]
        public int ID_FASE_VUELO { get; set; }

        [DataMember]
        public List<T_MAE_FASE_VUELO> l_T_MAE_FASE_VUELO { get; set; }

        [DataMember]
        public List<T_MAE_FASE_MANTENIMIENTO> l_T_MAE_FASE_MANTENIMIENTO { get; set; }

        [DataMember]
        [Display(Name = "Causa del Fallo, Defecto o Mal Funcionamiento")]
        public int ID_CAUSA_FALLO_IDS { get; set; }

        [DataMember]
        public List<T_MAE_CAUSA_FALLO_IDS> l_T_MAE_CAUSA_FALLO_IDS { get; set; }

        [DataMember]
        public List<T_MAE_SITUACION_IDS> l_T_MAE_SITUACION_IDS { get; set; }

        [DataMember]
        [Display(Name = "Procedimiento Emergencia")]
        public int ID_PROCEDIMIENTO { get; set; }

        [DataMember]
        [Display(Name = "Mantenimiento")]
        public int ID_FASE_MANTENIMIENTO { get; set; }

        [DataMember]
        public bool FLG_MATRICULA_DGAC { get; set; }

        [DataMember]
        [Display(Name = "Número Vuelo")]
        public string NRO_VUELO { get; set; }

        [DataMember]
        [Display(Name = "Cantidad de Personas a bordo")]
        public int NRO_PASAJERO { get; set; }

        [DataMember]
        [Display(Name = "Ruta")]
        public string RUTA { get; set; }

        [DataMember]
        public bool FLG_ORIGEN { get; set; }

        [DataMember]
        public bool FLG_DESTINO { get; set; }

        [DataMember]
        public string DESC_ORIGEN { get; set; }

        [DataMember]
        public string DESC_DESTINO { get; set; }

        [DataMember]
        public int ID_DATOS_LICENCIA_NO { get; set; }

        [DataMember]
        public int ID_TIPO_LICENCIA { get; set; }

        [DataMember]
        [Display(Name = "Nro. Licencia")]
        public string NRO_LICENCIA { get; set; }

        [DataMember]
        public int ID_PERSONAL_AERONAUTICO { get; set; }

        [DataMember]
        [Display(Name = "Nombre")]
        public string NOMBRES { get; set; }

        [DataMember]
        [Display(Name = "Apellido Paterno")]
        public string APELLIDO_PATERNO { get; set; }

        [DataMember]
        [Display(Name = "Apellido Materno")]
        public string APELLIDO_MATERNO { get; set; }

        [DataMember]
        public string DESC_TIPO_LICENCIA { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_LICENCIA> l_T_MAE_TIPO_LICENCIA { get; set; }

        [DataMember]
        public int ID_TIPO_BUSQUEDA { get; set; }

        [DataMember]
        public int ID_LICENCIA { get; set; } 
    }
}
