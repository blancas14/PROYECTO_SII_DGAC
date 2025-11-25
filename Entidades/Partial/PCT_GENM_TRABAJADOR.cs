using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_TRABAJADOR
    {
        public T_GENM_TRABAJADOR()
        {
        }
        
        [DataMember]
        public List<T_GENM_CARGO> T_GENM_CARGOS { get; set; }
        
        [DataMember]
        public string CARGO { get; set; }

        [DataMember]
        public List<T_GENM_COORDINACION_TECNICA> T_GENM_COORDINACION_TECNICAS { get; set; }

        [DataMember]
        public string COORDINACION_TECNICA { get; set; }

        [DataMember]
        public List<T_GENM_DIRECCION_MTC> T_GENM_DIRECCIONES_MTC { get; set; }

        [DataMember]
        public string DIRECCION_MTC { get; set; }

        [DataMember]
        [Display(Name = "Persona Natural")]
        public string FULLNAME_PERSONA_NATURAL { get; set; }

        [DataMember]
        [Display(Name = "Persona Natural")]
        public string NOMBRE_COMPLETO { get; set; }

        [DataMember]
        [Display(Name = "Desea asignarse el Cargo de Inspector ?")]
        public bool FLG_COORDINADOR { get; set; }

        [DataMember]
        public string XID_TRABAJADOR { get; set; }

        [DataMember]
        [Display(Name = "Foto")]
        public string ARCHIVO_FOTO { get; set; }

        [DataMember]
        public string ESPECIALIDAD { get; set; }

        [DataMember]
        public string CONTRATO { get; set; }

        [DataMember]
        public string ANIO_INGRESO { get; set; }

        [DataMember]
        public string XID_ESPECIALIDAD { get; set; }

        [DataMember]
        public string XID_TIPO_CONTRATO { get; set; }


        [DataMember]
        public string XID_PERSONA_NATURAL { get; set; }

        [DataMember]
        public string XID_USUARIO { get; set; }

        [DataMember]
        public string NUMERO_DOCUMENTO { get; set; }

        [DataMember]
        public string LOGIN { get; set; }

        [DataMember]
        public string CORREO_TRABAJADOR { get; set; }

        [DataMember]
        public List<T_MAE_ESPECIALIDAD> T_MAE_ESPECIALIDAD { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_CONTRATO> T_MAE_TIPO_CONTRATO { get; set; }

        [DataMember]
        public string XID_DIRECCION_COORDINACION { get; set; }

        [DataMember]
        public string XID_DIRECCION_MTC { get; set; }
        [DataMember]
        public string XID_COORDINACION_TECNICA { get; set; }
        [DataMember]
        public int ID_INSPECTOR { get; set; }
        [DataMember]
        public bool FLG_VACACIONES { get; set; }

        #region RRHH (CAMPOS PARA RECURSOS HUMANOS)
        [DataMember]
        public string XID_DIRECCION_MTC_RRHH { get; set; }
        [DataMember]
        public string XID_COORDINACION_TECNICA_RRHH { get; set; }
        [DataMember]
        public string COORDINACION_TECNICA_RRHH { get; set; }
        [DataMember]
        public string DIRECCION_MTC_RRHH { get; set; }
        #endregion
        
        [DataMember]
        public string XID_ESTADO_TRABAJADOR { get; set; }
        [DataMember]
        public string XID_CONDICION_LABORAL { get; set; }
        [DataMember]
        public string XID_PROFESION { get; set; }
        [DataMember]
        public string XID_SEDE { get; set; }
        [DataMember]
        public string  XID_SEDE_RRHH { get; set; }
        [DataMember]
        public string XID_HPERSONA_JURIDICA { get; set; }
        [DataMember]
        public string XID_CARGO_DGAC { get; set; }

        [DataMember]
        public string XID_NIVEL_TRABAJADOR_CONTRATO { get; set; }
        [DataMember]
        public string XID_NIVEL_TRABAJADOR_FISICO { get; set; }
        [DataMember]
        public string XID_TIPO_CUENTA_BANCO { get; set; }
        [DataMember]
        public string NRO_CTA_CCI { get; set; }
        [DataMember]
        public string CUSSPP_AFP { get; set; }
        [DataMember]
        [DataType(DataType.Date)]
        public string FEC_AFILIACION_AFP { get; set; }

        [DataMember]
        public string XID_TIPO_COMISION { get; set; }
        [DataMember]
        public string NRO_CTA_BANCO_CTS { get; set; }

        [DataMember]
        public string MONEDA_BANCO_CTS { get; set; }
        [DataMember]
        public string XID_NIVEL_TRABAJADOR { get; set; }
        [DataMember]
        public string XID_TIPO_COMISION_SEGURO { get; set; }
        [DataMember]
        public T_GEND_TRABAJADOR_INFO_FINANZA o_GEND_TRABAJADOR_INFO_FINANZA { get; set; }
        [DataMember]
        public T_GENM_CONTRATO_TRABAJADOR o_GENM_CONTRATO_TRABAJADOR { get; set; }

        [DataMember]
        public string XID_CONTRATO_TRABAJADOR { get; set; }
        [DataMember]
        public string XID_TRABAJADOR_INFO_FINANZA { get; set; }

        //INFO - FINANZA
        [DataMember]
        public string XID_HPJ_BANCO_SUELDO { get; set; }
        [DataMember]
        public string XID_TIPO_CUENTA_BANCO_SUELDO { get; set; }
        [DataMember]
        public string NRO_CTA_BANCO_SUELDO { get; set; }
        [DataMember]
        public string NRO_CTA_CCI_BANCO_SUELDO { get; set; }
        [DataMember]
        public string XID_HPJ_BANCO_AFP { get; set; }
        [DataMember]
        public string CUSS_AFP { get; set; }
        [DataMember]
        public string XID_HPJ_BANCO_CTS { get; set; }
        [DataMember]
        public string NRO_CUENTA_BANCO_CTS { get; set; }
        [DataMember]
        public string REG_LABORAL { get; set; }
        [DataMember]
        public string REG_PENSION { get; set; }
        [DataMember]
        public string NRO_ESSALUD { get; set; }
        [DataMember]
        public string IMEI_CELULAR { get; set; }

        [DataMember]
        public int CANT_DIAS_VACACION { get; set; }

        [DataMember]
        public int CANT_NEW_DIAS { get; set; }

        [DataMember]
        public StringBuilder TREE_VIEW_CONTRATOS { get; set; }

        #region TRABAJADOR

        [DataMember]
        public string XID_HTRABAJADOR { get; set; }
        [DataMember]
        public string DESC_DIRECCION_MTC { get; set; }
        [DataMember]
        public string DESC_COORDINACION_MTC { get; set; }
        [DataMember]
        public string DESC_CONDICION_LABORAL { get; set; }
        [DataMember]
        public string DESC_TIPO_CONTRATO { get; set; }
        [DataMember]
        public string DESC_CARGO { get; set; }
        [DataMember]
        public string DESC_FECHA_CONTRATO { get; set; }
        [DataMember]
        public string ANEXO { get; set; }
        [DataMember]
        public string COD_PER_CAS_AEREO { get; set; }
        [DataMember]
        public string DESC_DIRECCION_MTC_RRHH { get; set; }
        [DataMember]
        public string DESC_COORDINACION_MTC_RRHH { get; set; }

        [DataMember]
        public string DESC_NIVEL_TRABAJADOR { get; set; }
        [DataMember]
        public string DESC_PROFESION { get; set; }
        [DataMember]
        public string FEC_CESE_CONTRATO { get; set; }
        [DataMember]
        public string DESC_ESTADO_TRABAJADOR { get; set; }
        [DataMember]
        public string DES_FLG_BANCO_SUELDO { get; set; }
        [DataMember]
        public string RAZON_SOCIAL_BANCO_SUELDO { get; set; }
        [DataMember]
        public string XID_HPJ_AFP { get; set; }
        [DataMember]
        public string RAZON_SOCIAL_AFP { get; set; }
        [DataMember]
        public string DESC_TIPO_CUENTA_BANCO_SUELDO { get; set; }
        [DataMember]
        public string RAZON_SOCIAL_CTS { get; set; }
        [DataMember]
        public string DES_FLG_BANCO_AFP { get; set; }
        [DataMember]
        public string DESC_TIPO_COMISION_SEGURO { get; set; }

        [DataMember]
        public string DESC_SEDE_CONTRATO { get; set; }
        [DataMember]
        public string DESC_SEDE_RRHH { get; set; }

        [DataMember]
        public List<T_GENM_TRABAJADOR_EXPERIENCIA> l_T_GENM_TRABAJADOR_EXPERIENCIA { get; set; }
        [DataMember]
        public List<T_GENM_CONTRATO_TRABAJADOR> l_T_GENM_CONTRATO_TRABAJADOR { get; set; }
        [DataMember]
        public List<T_GENM_CAPACITACION_PERSONAL> l_GENM_CAPACITACION_PERSONAL { get; set; }
        [DataMember]
        public List<T_GENM_TRABAJADOR_CONOCIMIENTO> l_GENM_TRABAJADOR_CONOCIMIENTO { get; set; }

        [DataMember]
        public int ID_ESTADO_TRABAJADOR { get; set; }
        [DataMember]
        public string DESC_COLOR_TRABAJADOR { get; set; }

        #endregion 

        [DataMember]
        public string APELLIDO_PATERNO { get; set; }

        [DataMember]
        public string APELLIDO_MATERNO { get; set; }

        [DataMember]
        public string NOMBRES { get; set; }

        [DataMember]
        public string TELEFONO { get; set; }

        [DataMember]
        public string DESC_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public int ID_TIPO_CARGO_DGAC { get; set; }

        [DataMember]
        public string DESC_CARGO_DGAC { get; set; }

        [DataMember]
        public int ID_PERFIL_INFORME_OACI { get; set; }
    }
}
