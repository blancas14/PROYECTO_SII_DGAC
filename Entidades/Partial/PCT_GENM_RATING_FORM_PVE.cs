using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_GENM_RATING_FORM_PVE
    {
        public T_GENM_RATING_FORM_PVE()
        {
            List_Seccion_Rating_Form = new List<T_GEND_SECCION_RATING_FORM>();
        }

        [DataMember]
        public string XID_RATING_FORM_PVE { get; set; }

        [DataMember]
        public string XID_ESTRUCTURA_EXAMEN_PVE { get; set; }

        [DataMember]
        public List<T_GEND_SECCION_RATING_FORM> List_Seccion_Rating_Form { get; set; }
    }
}
