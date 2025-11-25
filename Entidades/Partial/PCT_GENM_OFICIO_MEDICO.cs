using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_OFICIO_MEDICO : BEPaginacion
    {
        public T_GENM_OFICIO_MEDICO() { }
        
        [DataMember]
        public string XID_OFICIO_MEDICO { get; set; }

        [DataMember]
        public string XID_INSPECCION_MEDICO { get; set; }

        [DataMember]
        public string XTIPO_OFICIO { get; set; }

        [DataMember]
        public string DIRECCION_OFICIO { get; set; }

        [DataMember]
        public string XFECHAINSPECCION { get; set; }

        [DataMember]
        public string XID_ACRONIMO { get; set; }

        [DataMember]
        public string XID_CONTACTO { get; set; }

        [DataMember]
        public string XID_FIRMA_OFICIO { get; set; }

        [DataMember]
        public string XID_CARGO_FIRMA { get; set; }

        [DataMember]
        public List<int> ID_OFICIO_REF { get; set; }

        [DataMember]
        public T_GENM_INSPECCION_MEDICO o_T_GENM_INSPECCION_MEDICO { get; set; }

        [DataMember]
        public List<T_GENM_OFICIO_MEDICO> l_Numero_Oficio { get; set; }

        [DataMember]
        public string XFECHA_OFICIO { get; set; }

        [DataMember]
        public string FLG_VALIDA_OFI { get; set; }

        [DataMember]
        public string NUMERO_OFICIO_REFERENCIA { get; set; }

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
        public string XREFERENCIA { get; set; }

        [DataMember]
        public string CUERPO { get; set; }

        [DataMember]
        public string XNOMBRECOMPLETO { get; set; }

        [DataMember]
        public string XID_DIRECCION_COORDINACION { get; set; }

        [DataMember]
        public string VALIDACION { get; set; }

        [DataMember]
        public string CARGO_FIRMA_2 { get; set; }

        [DataMember]
        public string ABREV_NOMBRE { get; set; }

        [DataMember]
        public string ABREV_FECHA { get; set; }

        [DataMember]
        public string COPIA { get; set; }

        [DataMember]
        public string ABREV_COORDI { get; set; }

        [DataMember]
        public string REFERENCIA_6 { get; set; }

        [DataMember]
        public string REFERENCIA_5 { get; set; }

        [DataMember]
        public string DEPENDENCIA { get; set; }

        [DataMember]
        public string DES_CARG_INSPEC { get; set; }

        [DataMember]
        public string OACI { get; set; }

        [DataMember]
        public List<T_GENM_DISCREPANCIA_MEDICO> l_T_GENM_DISCREPANCIA_MEDICO { get; set; }

    }
}
