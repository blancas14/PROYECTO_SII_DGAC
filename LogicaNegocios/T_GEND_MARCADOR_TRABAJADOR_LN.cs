using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilFactoria;

namespace LogicaNegocios
{
    public class T_GEND_MARCADOR_TRABAJADOR_LN
    {
        public List<T_GEND_MARCADOR_TRABAJADOR> prd_Search_Marcador_Trabajador(T_GEND_MARCADOR_TRABAJADOR p_Gend_Marcador_Trabajador)
        {
            return new T_GEND_MARCADOR_TRABAJADOR_DA().prd_Search_Marcador_Trabajador(p_Gend_Marcador_Trabajador);
        }

        public List<T_TEMP_MTRABAJADOR> prd_Search_MTrabajador(T_TEMP_MTRABAJADOR p_Temp_MTrabajador)
        {
            return new T_GEND_MARCADOR_TRABAJADOR_DA().prd_Search_MTrabajador(p_Temp_MTrabajador);
        }

        public Dictionary<string, object> prd_Insert_MTrabajador(T_TEMP_MTRABAJADOR o_Temp_MTrabajador)
        {
            return new T_GEND_MARCADOR_TRABAJADOR_DA().prd_Insert_MTrabajador(o_Temp_MTrabajador);
        }

        //public T_GEND_MARCADOR_TRABAJADOR prd_Get_Marcador_Trabajador(string XID_TURNO_EXAMEN_PVE)
        //{
        //    return new T_GEND_MARCADOR_TRABAJADOR_DA().prd_Get_Marcador_Trabajador(XID_TURNO_EXAMEN_PVE);
        //}

        //public Dictionary<string, object> prd_Insert_Marcador_Trabajador(T_GEND_MARCADOR_TRABAJADOR o_Gend_Marcador_Trabajador)
        //{
        //    return new T_GEND_MARCADOR_TRABAJADOR_DA().prd_Insert_Marcador_Trabajador(o_Gend_Marcador_Trabajador);
        //}

        //public Dictionary<string, object> prd_Update_Marcador_Trabajador(T_GEND_MARCADOR_TRABAJADOR o_Gend_Marcador_Trabajador)
        //{
        //    return new T_GEND_MARCADOR_TRABAJADOR_DA().prd_Update_Marcador_Trabajador(o_Gend_Marcador_Trabajador);
        //}

        public Dictionary<string, object> prd_MoveAll_Marcador_Trabajador(T_GEND_MARCADOR_TRABAJADOR o_Gend_Marcador_Trabajador)
        {
            return new T_GEND_MARCADOR_TRABAJADOR_DA().prd_MoveAll_Marcador_Trabajador(o_Gend_Marcador_Trabajador);
        }

        //public Dictionary<string, object> prd_RemoveAll_Marcador_Trabajador(T_GEND_MARCADOR_TRABAJADOR o_Gend_Marcador_Trabajador)
        //{
        //    return new T_GEND_MARCADOR_TRABAJADOR_DA().prd_RemoveAll_Marcador_Trabajador(o_Gend_Marcador_Trabajador);
        //}

        //public List<T_GEND_MARCADOR_TRABAJADOR> prd_Select_Marcador_Trabajador(int ID_TIPO_EXAMEN_PVE)
        //{
        //    return new T_GEND_MARCADOR_TRABAJADOR_DA().prd_Select_Marcador_Trabajador(ID_TIPO_EXAMEN_PVE);
        //}
    }
}
