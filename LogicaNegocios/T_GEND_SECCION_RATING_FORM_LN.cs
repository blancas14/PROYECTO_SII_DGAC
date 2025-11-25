using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_SECCION_RATING_FORM_LN
    {
        public List<T_GEND_SECCION_RATING_FORM> prd_Search_Seccion_Rating_Form(T_GEND_SECCION_RATING_FORM p_Gend_Seccion_Rating_Form)
        {
            return new T_GEND_SECCION_RATING_FORM_DA().prd_Search_Seccion_Rating_Form(p_Gend_Seccion_Rating_Form);
        }

        public T_GEND_SECCION_RATING_FORM prd_Get_Seccion_Rating_Form(string XID_SECCION_RATING_FORM)
        {
            return new T_GEND_SECCION_RATING_FORM_DA().prd_Get_Seccion_Rating_Form(XID_SECCION_RATING_FORM);
        }

        public Dictionary<string, object> prd_Update_Seccion_Rating_Form(T_GEND_SECCION_RATING_FORM o_Gend_Seccion_Rating_Form)
        {
            return new T_GEND_SECCION_RATING_FORM_DA().prd_Update_Seccion_Rating_Form(o_Gend_Seccion_Rating_Form);
        }

        public Dictionary<string, object> prd_Update_Dim_Score_Rating(T_GEND_SECCION_RATING_FORM o_Gend_Seccion_Rating_Form)
        {
            return new T_GEND_SECCION_RATING_FORM_DA().prd_Update_Dim_Score_Rating(o_Gend_Seccion_Rating_Form);
        }

        //public List<T_GEND_SECCION_RATING_FORM> prd_Select_Estructura_Examen_Pve()
        //{
        //    return new T_GEND_SECCION_RATING_FORM_DA().prd_Select_Estructura_Examen_Pve();
        //}
    }
}
