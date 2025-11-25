using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public class T_GENM_RE_INTRA_RATING
    {
        public List<T_GENM_COMENTARIO_INTER_RATING> comentarios { get; set; }
        public List<T_GENM_RESULTA_INTRA_RATING> IntraRating { get; set; }
    

    }
}
