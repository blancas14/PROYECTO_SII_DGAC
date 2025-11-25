using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PDGAC_Integrado.Helper
{
    public class TGenmCoordinacionTecnicaComparer : EqualityComparer<T_GENM_COORDINACION_TECNICA>
    {
        public override bool Equals(T_GENM_COORDINACION_TECNICA x, T_GENM_COORDINACION_TECNICA y)
        {
            return x.ID_COORDINACION_TECNICA.Equals(y.ID_COORDINACION_TECNICA) && x.DESCRIPCION.Equals(y.DESCRIPCION);
        }

        public override int GetHashCode(T_GENM_COORDINACION_TECNICA obj)
        {
            return obj.ID_COORDINACION_TECNICA.GetHashCode() ^ obj.DESCRIPCION.GetHashCode();
        }
    }
}