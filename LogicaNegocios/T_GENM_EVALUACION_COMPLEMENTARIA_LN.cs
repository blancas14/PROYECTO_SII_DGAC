using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace LogicaNegocios
{
    public class T_GENM_EVALUACION_COMPLEMENTARIA_LN
    {
        public T_GENM_EVALUACION_COMPLEMENTARIA prd_get_datos_evaluacion(T_GENM_EVALUACION_COMPLEMENTARIA o_Evaluacion)
        {
            return new T_GENM_EVALUACION_COMPLEMENTARIA_DA().prd_get_datos_evaluacion(o_Evaluacion);
        }
        public Dictionary<string, object> prd_insertar_evaluacion(T_GENM_EVALUACION_COMPLEMENTARIA o_Evaluacion, XElement xEleTripulante, XElement xEleResultado)
        {
            return new T_GENM_EVALUACION_COMPLEMENTARIA_DA().prd_insertar_evaluacion(o_Evaluacion, xEleTripulante, xEleResultado);
        }
        public Dictionary<string, object> prd_actualizar_evaluacion(T_GENM_EVALUACION_COMPLEMENTARIA o_Evaluacion, XElement xEleTripulante, XElement xEleResultado)
        {
            return new T_GENM_EVALUACION_COMPLEMENTARIA_DA().prd_actualizar_evaluacion(o_Evaluacion, xEleTripulante, xEleResultado);
        }
        public T_GENM_EVALUACION_COMPLEMENTARIA prd_rpt_eval_complementaria(int Id_Evaluacion)
        {
            return new T_GENM_EVALUACION_COMPLEMENTARIA_DA().prd_rpt_eval_complementaria(Id_Evaluacion);
        }
        public List<T_GENM_EVALUACION_COMPLEMENTARIA> prd_rpt_bandeja_eval(int ANIO, int MES_INICIO, int MES_FIN, int USUARIO_EVAL, int Id_Inspector)
        {
            return new T_GENM_EVALUACION_COMPLEMENTARIA_DA().prd_rpt_bandeja_eval(ANIO, MES_INICIO, MES_FIN, USUARIO_EVAL, Id_Inspector);
        }
        public List<T_GENM_EVALUACION_COMPLEMENTARIA> prd_rpt_evaluaciones(int Id_Persona_Juridica, int Id_Inspector, int Id_Persona_Natural, int Id_Lista, int Id_Tipo_Chequeo, int Id_Estado_Programacion, string str_fec_ini, string str_fec_fin)
        {
            return new T_GENM_EVALUACION_COMPLEMENTARIA_DA().prd_rpt_evaluaciones(Id_Persona_Juridica, Id_Inspector, Id_Persona_Natural, Id_Lista, Id_Tipo_Chequeo, Id_Estado_Programacion, str_fec_ini, str_fec_fin);
        }
        public Dictionary<string, object> prd_habilitar_evaluacion(T_GENM_EVALUACION_COMPLEMENTARIA o_Evaluacion)
        {
            return new T_GENM_EVALUACION_COMPLEMENTARIA_DA().prd_habilitar_evaluacion(o_Evaluacion);
        }

        public List<T_GENM_EVALUACION_COMPLEMENTARIA> prd_rpt_data_evalaucion()
        {
            return new T_GENM_EVALUACION_COMPLEMENTARIA_DA().prd_rpt_data_evalaucion();
        }
    }
}
