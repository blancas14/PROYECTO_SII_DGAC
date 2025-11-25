using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_COORDINACION_TECNICA
    {
        public T_GENM_COORDINACION_TECNICA()
        {
        }

        public T_GENM_COORDINACION_TECNICA(int ID_COORDINACION_TECNICA, string DESCRIPCION)
        {
            this.ID_COORDINACION_TECNICA = ID_COORDINACION_TECNICA;
            this.DESCRIPCION = DESCRIPCION;
            if (this.DESCRIPCION == ConfigSettings.ReadConfigValue("SinCoordinacion", "-"))
            {
                this.DESCRIPCION = "SELECCIONE AQUÍ";
            }
        }

        [DataMember]
        [Display(Name = "C. Técnica")]
        public string XCOORDINACIONTECNICA { get; set; }

        [DataMember]
        [Required(ErrorMessage = "Debe Seleccionar la Dirección MTC")]
        public string XDIRECCIONMTC { get; set; }

        [DataMember]
        [Display(Name = "Dirección MTC")]
        public string DESCRIPCIONDIRMTC { get; set; }

        [DataMember]
        public string XID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public int ID_OFICIO_INSPECCION { get; set; }

        [DataMember]
        public string XID_INSPECCION { get; set; }

        [DataMember]
        public string XID_INSPECTOR { get; set; }

        [DataMember]
        public string XID_INSPECTORES { get; set; }

        [DataMember]
        public int ID_GIRO { get; set; }

    }
}
