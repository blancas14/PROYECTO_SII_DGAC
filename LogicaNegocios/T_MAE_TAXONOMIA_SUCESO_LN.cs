using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TAXONOMIA_SUCESO_LN
    {
        public List<T_MAE_TAXONOMIA_SUCESO> prd_select_taxonomia_suceso()
        {
            return new T_MAE_TAXONOMIA_SUCESO_DA().prd_select_taxonomia_suceso();
        }
        public List<T_MAE_TAXONOMIA_SUCESO> prd_get_grupo_adrep(int Id_Persona_Juridica, int Id_Ano)
        {
            return new T_MAE_TAXONOMIA_SUCESO_DA().prd_get_grupo_adrep(Id_Persona_Juridica, Id_Ano);
        }
    }
}
