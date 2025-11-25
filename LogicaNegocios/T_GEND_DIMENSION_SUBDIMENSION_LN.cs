using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_DIMENSION_SUBDIMENSION_LN
    {
        public List<T_GEND_DIMENSION_SUBDIMENSION> prd_pag_lista_dimsubdim(int In_Id_Lista, int In_Id_Dimension, int In_Id_SubDimension, int page = 1, int pageSize = 10)
        {
            return new T_GEND_DIMENSION_SUBDIMENSION_DA().prd_pag_lista_dimsubdim(In_Id_Lista, In_Id_Dimension, In_Id_SubDimension, page, pageSize);
        }
        public T_GEND_DIMENSION_SUBDIMENSION prd_det_dimsubdimension(T_GEND_DIMENSION_SUBDIMENSION o_DimSubDimension)
        {
            return new T_GEND_DIMENSION_SUBDIMENSION_DA().prd_det_dimsubdimension(o_DimSubDimension);
        }
        public Dictionary<string, object> prd_inserta_dimsubdimension(T_GEND_DIMENSION_SUBDIMENSION o_DimSubDimension)
        {
            return new T_GEND_DIMENSION_SUBDIMENSION_DA().prd_inserta_dimsubdimension(o_DimSubDimension);
        }
        public Dictionary<string, object> prd_actualiza_dimsubdimension(T_GEND_DIMENSION_SUBDIMENSION o_DimSubDimension)
        {
            return new T_GEND_DIMENSION_SUBDIMENSION_DA().prd_actualiza_dimsubdimension(o_DimSubDimension);
        }
    }
}
