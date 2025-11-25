using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_AERODROMO
    {
        public T_MAE_AERODROMO()
        { }

        [DataMember]
        [Display(Name = "Aerodromo:")]
        public string XAERODROMO { get; set; }
        [DataMember]
        public string XAERODROMO_FIN { get; set; }

        [DataMember]
        public string XPAIS { get; set; }

        [DataMember]
        public string XCIUDAD { get; set; }

        [DataMember]
        public string XDEPARTAMENTO { get; set; }

        [DataMember]
        public string XPROVINCIA { get; set; }

        [DataMember]
        public string XDISTRITO { get; set; }

        [DataMember]
        public string DESPAIS { get; set; }

        [DataMember]
        public string DESDEPARTAMENTO { get; set; }

        [DataMember]
        public string DESPROVINCIA { get; set; }

        [DataMember]
        public string DESDISTRITO { get; set; }

        [DataMember]
        [Display(Name="Tipo de Aeródromo:")]
        public string XTIPOAERODROMO { get; set; }

        [DataMember]
        public T_GENM_OPERADOR_AERODROMO o_GENM_OPERADOR_AERODROMO { get; set; }
        [DataMember]
        public List<string> NameRD { get; set; }

        [DataMember]
        public int ID_OPERADOR_AERODROMO { get; set; }

        [DataMember]
        public string DESC_OPERADOR { get; set; }

        [DataMember]
        public string SECCION_CARACTERISTICA { get; set; }

        [DataMember]
        public string SECCION_DISTANCIAS { get; set; }

        [DataMember]
        public string SECCION_PLATAFORMA { get; set; }

        [DataMember]
        public string SECCION_CALLES { get; set; }

        [DataMember]
        public string SECCION_RADIOAYUDA { get; set; }

        [DataMember]
        public string SECCION_ATERRIZAJE { get; set; }

        [DataMember]
        public string DESC_IATA { get; set; }
    }
}
