using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_DIREC_COORDI_LN
    {
        public T_GEND_DIREC_COORDI prd_lista_encargado(int Id_Trabajador, int Id_Ano)
        {
            return new T_GEND_DIREC_COORDI_DA().prd_lista_encargado(Id_Trabajador, Id_Ano);
        }
    }
}
