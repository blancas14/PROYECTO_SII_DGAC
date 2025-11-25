using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_OFICIO_INSPECCION
    {
        public T_GENM_OFICIO_INSPECCION() { }

        [DataMember]
        public string XID_OFICIO_INSPECCION { get; set; }

        [DataMember]
        public string XID_OFICIO_REFERENCIA { get; set; }

        [DataMember]
        public string XID_ACRONIMO_OFICIO { get; set; }

        [DataMember]
        public string XID_CONTACTO { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string XID_INSPECTOR { get; set; }

        [DataMember]
        public string XREFERENCIA { get; set; }

        [DataMember]
        public string XFECHAINSPECCION { get; set; }

        [DataMember]
        public string XNOMBRECOMPLETO { get; set; }

        [DataMember]
        public string XCARGOCOMPLETO { get; set; }

        [DataMember]
        public string XID_DIRECCION_COORDINACION { get; set; }

        [DataMember]
        public string XID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public string XID_INSPECCION { get; set; }

        [DataMember]
        public string XTIPO_OFICIO { get; set; }

        [DataMember]
        public string NUMERO_OFICIO_COMPLETO { get; set; }

        [DataMember]
        public string XFECHA_OFICIO { get; set; }

        [DataMember]
        public string NUMERO_OFICIO_REFERENCIA { get; set; }

        public List<string> XCONTACTO { get; set; }

        public List<string> XID_TRABAJADOR { get; set; }

        [DataMember]
        public List<T_GENM_TRABAJADOR> T_GENM_TRABAJADOR { get; set; }

        [DataMember]
        public List<T_GENM_CONTACTO> T_GENM_CONTACTO { get; set; }

        [DataMember]
        public string XNOMBRE_TRABAJADOR { get; set; }

        [DataMember]
        public string XID_INSPECCION_BASE { get; set; }

        [DataMember]
        public T_GENM_INSPECCION_BASE CT_GENM_INSPECCION_BASE { get; set; }

        [DataMember]
        public string XID_DIRECTOR { get; set; }

        [DataMember]
        public T_GENM_INSPECCION CT_GENM_INSPECCION { get; set; }
        
        [DataMember]
        public string XID_TIPO_INSPECCION { get; set; }

        [DataMember]
        public string NOMBRE_CARGO { get; set; }

        [DataMember]
        public string XID_FIRMA_OFICIO { get; set; }

        [DataMember]
        public string XID_CARGO_FIRMA { get; set; }

        [DataMember]
        public string IN_INSP_AVSEC { get; set; }

        [DataMember]
        public string DESC_ANIO { get; set; }

        [DataMember]
        public string DESC_DECENIO { get; set; }

        [DataMember]
        public string NOMBRE_COMPLETO_CONTACTO { get; set; }

        [DataMember]
        public string DESCRIPCION_CARGO_CONTACTO { get; set; }

        [DataMember]
        public string DESCRIPCION_ACRONIMO { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }
        
        [DataMember]
        public string DESCRIPCION_TIPO_INSPECCION { get; set; }

        [DataMember]
        public string CUERPO { get; set; }

        [DataMember]
        public string VALIDACION { get; set; }

        [DataMember]
        public string CARGO_FIRMA_2 { get; set; }

        [DataMember]
        public string ABREV_NOMBRE { get; set; }

        [DataMember]
        public string ABREV_FECHA { get; set; }

        public List<T_GENM_DISCREPANCIA> l_GENM_DISCREPANCIA { get; set; }

        public List<T_MAE_TIPO_INSPECCION> l_GENM_TIPO_INSPECCION { get; set; }

        public List<T_GENM_COORDINACION_TECNICA> l_GENM_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public string COPIA { get; set; }

        [DataMember]
        public string ABREV_COORDI { get; set; }

        [DataMember]
        public string DEPENDENCIA { get; set; }

        [DataMember]
        public string DES_CARG_INSPEC { get; set; }

        [DataMember]
        public string INSP_FIRMA_OFICIO { get; set; }

        [DataMember]
        public string USER_REGISTRA_OFICIO { get; set; }

        [DataMember]
        public string DES_TIPO_ACTIVIDAD { get; set; }

        [DataMember]
        public string DES_CIUDAD { get; set; }

        [DataMember]
        public string DES_RAZON_SOCIAL { get; set; }

        [DataMember]
        public string DES_HABILITACION { get; set; }

        [DataMember]
        public string DES_GIRO { get; set; }

        [DataMember]
        public string DES_TIPO_INSPECCION { get; set; }

        [DataMember]
        public string XFECHA_INICIO { get; set; }

        [DataMember]
        public string XFECHA_FIN { get; set; }

        [DataMember]
        public List<T_MAE_ACRONIMO> T_MAE_ACRONIMO { get; set; }

        [DataMember]
        public List<T_GENM_FIRMA_RESPONSABLE_DGAC> T_GENM_FIRMA_RESPONSABLE_DGAC { get; set; }

        [DataMember]
        public List<T_GENM_CARGO> T_GENM_CARGO { get; set; }

        [DataMember]
        public List<T_GENM_OFICIO_INSPECCION> l_Numero_Oficio { get; set; }

        [DataMember]        
        public List<int> ID_OFICIO_REF { get; set; }

        [DataMember]
        public string DES_MES { get; set; }

        [DataMember]
        public string NUM_OFICIO { get; set; }

        [DataMember]
        public int ID_ESTADO_PAC_DS { get; set; }

        [DataMember]
        public string DESC_ESTADO_PAC { get; set; }

        [DataMember]
        public string ANO_GENERADO_PAC { get; set; }

        [DataMember]
        public string NUM_GENERADO_PAC { get; set; }

        [DataMember]
        public int ID_PAC_DS { get; set; }
    }
}
