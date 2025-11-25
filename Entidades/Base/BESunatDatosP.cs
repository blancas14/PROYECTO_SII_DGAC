using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public class BESunatDatosP
    {
        //Datos Principales
        [DataMember]
        public string TipoIdentidad { get; set; }

        [DataMember]
        public string TipoEmpresa { get; set; }

        [DataMember]
        public string Dependencia { get; set; }

        [DataMember]
        public string ClaseIndustrial { get; set; }

        [DataMember]
        public string NombreEmpresa { get; set; }

        [DataMember]
        public string ruc { get; set; }

        [DataMember]
        public string FechaAlta { get; set; }

        [DataMember]
        public string FechaActualizacion { get; set; }

        [DataMember]
        public string FechaBaja { get; set; }

        [DataMember]
        public bool EstadoActivo { get; set; }

        [DataMember]
        public bool EstadoHabido { get; set; }

        [DataMember]
        public string Ubigeo { get; set; }

        [DataMember]
        public string TipoVia { get; set; }

        [DataMember]
        public string CodigoVia { get; set; }

        [DataMember]
        public string Referencia { get; set; }

        //Datos Secundarios
        [DataMember]
        public string FechaInicio { get; set; }

        [DataMember]
        public string CarnetPatronal { get; set; }

        [DataMember]
        public string Telefonos { get; set; }

        [DataMember]
        public string ComercioExterior { get; set; }

        [DataMember]
        public string TipoContabilidad { get; set; }

        [DataMember]
        public string TipoFactura { get; set; }

        [DataMember]
        public string MotivoBaja { get; set; }

        [DataMember]
        public string OrigenEntidad { get; set; }

        //Datos Adicionales
        [DataMember]
        public string OficinaRPP { get; set; }

        [DataMember]
        public string FechaActualizacion_Sec { get; set; }

        [DataMember]
        public string FechaBaja_Sec { get; set; }

        [DataMember]
        public string Nombre_Sec { get; set; }

        [DataMember]
        public string NroRegistroSec { get; set; }

        //Domicilio Legal
        [DataMember]
        public string DomicilioLegal { get; set; }

        [DataMember]
        public List<BEAnexosRS> l_AnexosSunat { get; set; }

        [DataMember]
        public List<BERepresentantesRS> l_RepresentantesSunat { get; set; }

        [DataMember]
        public List<BEAdicionalesRS> l_dicionalesRS { get; set; }
    }
}
