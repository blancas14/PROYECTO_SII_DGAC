using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_SUBDIMENSION_IDE_LN
    {
        public List<T_MAE_SUBDIMENSION_IDE> prd_pag_lista_subdimension(string DESCRIPCION, int page = 1, int pageSize = 10)
        {
            return new T_MAE_SUBDIMENSION_IDE_DA().prd_pag_lista_subdimension(DESCRIPCION, page, pageSize);
        }
        public T_MAE_SUBDIMENSION_IDE prd_detalle_subdimension(T_MAE_SUBDIMENSION_IDE o_SubDimension)
        {
            return new T_MAE_SUBDIMENSION_IDE_DA().prd_detalle_subdimension(o_SubDimension);
        }
        public Dictionary<string, object> prd_inserta_subdimension(T_MAE_SUBDIMENSION_IDE o_SubDimension)
        {
            return new T_MAE_SUBDIMENSION_IDE_DA().prd_inserta_subdimension(o_SubDimension);
        }
        public Dictionary<string, object> prd_actualiza_subdimension(T_MAE_SUBDIMENSION_IDE o_SubDimension)
        {
            return new T_MAE_SUBDIMENSION_IDE_DA().prd_actualiza_subdimension(o_SubDimension);
        }
        public List<T_MAE_SUBDIMENSION_IDE> prd_lista_subdimension_ide()
        {
            return new T_MAE_SUBDIMENSION_IDE_DA().prd_lista_subdimension_ide();
        }
        public List<T_MAE_SUBDIMENSION_IDE> prd_get_subdimension_ide(int Id_Lista_Verificacion, int Id_Dimension)
        {
            return new T_MAE_SUBDIMENSION_IDE_DA().prd_get_subdimension_ide(Id_Lista_Verificacion, Id_Dimension);
        }
    }
}
