using Entidades.Helpers;
using Entidades; 
using Entidades.Base;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;
using AccesoDatos.Base;
namespace AccesoDatos
{
    
    public class T_GEND_EVALUACION_COMLING_PREG_DA:BaseConexion
    {

        public (int siguienteNroPregunta, int siguienteNroPartePreg) Get_Next_Question_AND_MOMENT(string XID_EVALUACION_COMLING_PVE)
        {
            int siguienteNroPregunta = -1;
            int siguienteNroPartePreg = -1;

            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("SII_DGAC.PCK_PVE_DGAC_CL.OBTENER_SIGUIENTE_PREGUNTA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    // Esto no retorna elmismo valor de la base ded datos, a pesar de ser la msima evaluacion.
                    cmd.Parameters.Add("p_id_evaluacion", OracleDbType.Int32).Value =
                        CShrapEncryption.DecryptString(XID_EVALUACION_COMLING_PVE, VariablesWeb.AuthKey);
                    int idEvaluacion = Convert.ToInt32(CShrapEncryption.DecryptString(XID_EVALUACION_COMLING_PVE, VariablesWeb.AuthKey));
                    OracleParameter paramNroPregunta = new OracleParameter("p_siguiente_nro_pregunta", OracleDbType.Int32);
                    paramNroPregunta.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(paramNroPregunta);
                    OracleParameter paramNroPartePreg = new OracleParameter("p_siguiente_nro_parte_preg", OracleDbType.Int32);
                    paramNroPartePreg.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(paramNroPartePreg);

                    cn.Open();
                    cmd.ExecuteNonQuery();


                    if (paramNroPregunta.Value != DBNull.Value)
                    {
                        siguienteNroPregunta = ((OracleDecimal)paramNroPregunta.Value).ToInt32();
                    }

                    if (paramNroPartePreg.Value != DBNull.Value)
                    {
                        siguienteNroPartePreg = ((OracleDecimal)paramNroPartePreg.Value).ToInt32();
                    }

                    cn.Close();
                }
            }

            return (siguienteNroPregunta, siguienteNroPartePreg);
        }


        public (int, int) ObtenerSiguientePregunta(string XID_EVALUACION_COMLING_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("SII_DGAC.PCK_PVE_DGAC_CL.SP_OBTENER_ULTIMA_PREGUNTA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("p_ID_EVALUACION_COMLING_PVE", OracleDbType.Int32, ParameterDirection.Input).Value =
                        CShrapEncryption.DecryptString(XID_EVALUACION_COMLING_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("p_ID_USUARIO_REG", OracleDbType.Int32, ParameterDirection.Input).Value = 0;

                    OracleParameter outParam_1 = new OracleParameter("p_NRO_PREGUNTA", OracleDbType.Int32, ParameterDirection.Output);
                    cmd.Parameters.Add(outParam_1);
                    OracleParameter outParam_2 = new OracleParameter("p_NRO_PART_PREGUNTA", OracleDbType.Int32, ParameterDirection.Output);
                    cmd.Parameters.Add(outParam_2);
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    cn.Close();
                    return (Convert.ToInt32(((Oracle.ManagedDataAccess.Types.OracleDecimal)outParam_1.Value).Value), Convert.ToInt32(((Oracle.ManagedDataAccess.Types.OracleDecimal)outParam_2.Value).Value));

                }
            }
        }


        public T_GEND_EVALUACION_COMLING prd_Get_Evaluacion_Comling_Preg(string XID_EVALUACION_COMLING_PVE, int NRO_PREGUNTA)
        {

            //NRO_PREGUNTA = ObtenerSiguientePregunta( XID_EVALUACION_COMLING_PVE);
            //NRO_PREGUNTA = 10;
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("SII_DGAC.PCK_PVE_DGAC_CL.PRD_GET_PREG_ID_P", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Evaluacion_Comling_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_EVALUACION_COMLING_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Nro_Pregunta", OracleDbType.Int32, ParameterDirection.Input).Value = NRO_PREGUNTA;
                    cmd.Parameters.Add("Out_Cur_Eval_Comling_Preg", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Parte_Pregunta_Examen", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GEND_EVALUACION_COMLING o_Gend_Evaluacion_Comling_Preg = null;
                    List<T_GEND_PARTE_PREGUNTA_EXAMEN> l_Gend_Parte_Pregunta_Examen = new List<T_GEND_PARTE_PREGUNTA_EXAMEN>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    //foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_PARTE_PREGUNTA_EXAMEN o_Gend_Parte_Pregunta_Examen = new T_GEND_PARTE_PREGUNTA_EXAMEN();
                        o_Gend_Parte_Pregunta_Examen.XID_PARTE_PREGUNTA_EXAMEN = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PARTE_PREGUNTA_EXAMEN"]), VariablesWeb.AuthKey);
                        o_Gend_Parte_Pregunta_Examen.XID_PREGUNTA_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PREGUNTA_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Parte_Pregunta_Examen.ID_ROL_PREGUNTA_PVE = DataUtil.ObjectToInt(dr["ID_ROL_PREGUNTA_PVE"]);
                        o_Gend_Parte_Pregunta_Examen.NRO_PARTE_PREG = DataUtil.ObjectToInt(dr["NRO_PARTE_PREG"]);
                        o_Gend_Parte_Pregunta_Examen.PROBLEMATICA = DataUtil.ObjectToString(dr["PROBLEMATICA"]);
                        o_Gend_Parte_Pregunta_Examen.URL_AUDIO_PROBLEMATICA = DataUtil.ObjectToString(dr["URL_AUDIO_PROBLEMATICA"]);
                        o_Gend_Parte_Pregunta_Examen.URL_MULTIMEDIA_ENUNCIADO = DataUtil.ObjectToString(dr["URL_MULTIMEDIA_ENUNCIADO"]);
                        o_Gend_Parte_Pregunta_Examen.NRO_REPETICION = DataUtil.ObjectToInt(dr["NRO_REPETICION"]);
                        o_Gend_Parte_Pregunta_Examen.URL_IMAGEN_1 = DataUtil.ObjectToString(dr["URL_IMAGEN_1"]);
                        o_Gend_Parte_Pregunta_Examen.URL_IMAGEN_2 = DataUtil.ObjectToString(dr["URL_IMAGEN_2"]);
                        o_Gend_Parte_Pregunta_Examen.URL_IMAGEN_3 = DataUtil.ObjectToString(dr["URL_IMAGEN_3"]);
                        o_Gend_Parte_Pregunta_Examen.URL_IMAGEN_4 = DataUtil.ObjectToString(dr["URL_IMAGEN_4"]);
                        o_Gend_Parte_Pregunta_Examen.PREGUNTA_1 = DataUtil.ObjectToString(dr["PREGUNTA_1"]);
                        o_Gend_Parte_Pregunta_Examen.PREGUNTA_2 = DataUtil.ObjectToString(dr["PREGUNTA_2"]);
                        o_Gend_Parte_Pregunta_Examen.PREGUNTA_3 = DataUtil.ObjectToString(dr["PREGUNTA_3"]);
                        o_Gend_Parte_Pregunta_Examen.PREGUNTA_4 = DataUtil.ObjectToString(dr["PREGUNTA_4"]);
                        o_Gend_Parte_Pregunta_Examen.XML_OPCION_01 = DataUtil.XmlToObject<BEXmlOption>(DataUtil.ObjectToString(dr["XML_OPCION_1"]));
                        o_Gend_Parte_Pregunta_Examen.XML_OPCION_02 = DataUtil.XmlToObject<BEXmlOption>(DataUtil.ObjectToString(dr["XML_OPCION_2"]));
                        o_Gend_Parte_Pregunta_Examen.XML_OPCION_03 = DataUtil.XmlToObject<BEXmlOption>(DataUtil.ObjectToString(dr["XML_OPCION_3"]));
                        o_Gend_Parte_Pregunta_Examen.XML_OPCION_04 = DataUtil.XmlToObject<BEXmlOption>(DataUtil.ObjectToString(dr["XML_OPCION_4"]));
                        o_Gend_Parte_Pregunta_Examen.TIEMPO_PREPARACION = DataUtil.ObjectToInt(dr["TIEMPO_PREPARACION"]);
                        o_Gend_Parte_Pregunta_Examen.TIEMPO_RESPUESTA = DataUtil.ObjectToInt(dr["TIEMPO_RESPUESTA"]);
                        o_Gend_Parte_Pregunta_Examen.FLG_RPTA_INTERACCION = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_RPTA_INTERACCION"]));
                        o_Gend_Parte_Pregunta_Examen.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Gend_Parte_Pregunta_Examen.Add(o_Gend_Parte_Pregunta_Examen);
                    }

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Gend_Evaluacion_Comling_Preg = new T_GEND_EVALUACION_COMLING();
                        o_Gend_Evaluacion_Comling_Preg.XID_EVALUACION_COMLING_PREG = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EVALUACION_COMLING_PREG"]), VariablesWeb.AuthKey);
                        o_Gend_Evaluacion_Comling_Preg.XID_PREGUNTA_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PREGUNTA_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Evaluacion_Comling_Preg.ID_FORMATO_PREGUNTA_PVE = DataUtil.ObjectToInt(dr["ID_FORMATO_PREGUNTA_PVE"]);
                        o_Gend_Evaluacion_Comling_Preg.NRO_PREGUNTA = DataUtil.ObjectToInt(dr["NRO_PREGUNTA"]);
                        o_Gend_Evaluacion_Comling_Preg.ENUNCIADO = DataUtil.ObjectToString(dr["ENUNCIADO"]);
                        o_Gend_Evaluacion_Comling_Preg.URL_AUDIO_ENUNCIADO = DataUtil.ObjectToString(dr["URL_AUDIO_ENUNCIADO"]);
                        o_Gend_Evaluacion_Comling_Preg.FLG_AUDIO_ENUNCIADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_AUDIO_ENUNCIADO"]));
                        o_Gend_Evaluacion_Comling_Preg.DESC_ESTRUCTURA_SECCION = DataUtil.ObjectToString(dr["DESCRIPCION_ESTRUCTURA_SECCION"]);
                        o_Gend_Evaluacion_Comling_Preg.DESC_ESTRUCTURA_PARTE = DataUtil.ObjectToString(dr["DESC_ESTRUCTURA_PARTE"]);
                        o_Gend_Evaluacion_Comling_Preg.DESC_ESTRUCTURA_PREGUNTA = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Gend_Evaluacion_Comling_Preg.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Gend_Evaluacion_Comling_Preg.List_Parte_Pregunta_Examen = l_Gend_Parte_Pregunta_Examen;
                    }

                    //o_Gend_Evaluacion_Comling_Preg = new T_GEND_EVALUACION_COMLING_PREG();
                    //o_Gend_Evaluacion_Comling_Preg.List_Parte_Pregunta_Examen = l_Gend_Parte_Pregunta_Examen;
                    cn.Close();

                    return o_Gend_Evaluacion_Comling_Preg;
                }
            }
        }

        public T_GEND_EVALUACION_COMLING prd_Get_Evaluacion_Comling_Preg_2(string XID_EVALUACION_COMLING_PVE, int NRO_PREGUNTA, int NRO_PARTE_PREG)
        {
           
            //NRO_PREGUNTA = 10;
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("SII_DGAC.PCK_CALIFICACION_DGAC_CL.GET_PREGUNTA_TO_CALIFICATE", cn))
                {
                    
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("P_ID_EVALUACION_COMLING_PVE", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_EVALUACION_COMLING_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("P_NRO_PREGUNTA", OracleDbType.Int32, ParameterDirection.Input).Value = NRO_PREGUNTA;
                    cmd.Parameters.Add("P_NRO_PARTE_PREGUNTA", OracleDbType.Int32, ParameterDirection.Input).Value = 0;                 
                    cmd.Parameters.Add("Out_Cur_Eval_Comling_Preg", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Parte_Pregunta_Examen", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GEND_EVALUACION_COMLING o_Gend_Evaluacion_Comling_Preg = null;
                    List<T_GEND_PARTE_PREGUNTA_EXAMEN> l_Gend_Parte_Pregunta_Examen = new List<T_GEND_PARTE_PREGUNTA_EXAMEN>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    //foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_PARTE_PREGUNTA_EXAMEN o_Gend_Parte_Pregunta_Examen = new T_GEND_PARTE_PREGUNTA_EXAMEN();
                        o_Gend_Parte_Pregunta_Examen.XID_PARTE_PREGUNTA_EXAMEN = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PARTE_PREGUNTA_EXAMEN"]), VariablesWeb.AuthKey);
                        o_Gend_Parte_Pregunta_Examen.XID_PREGUNTA_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PREGUNTA_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Parte_Pregunta_Examen.ID_ROL_PREGUNTA_PVE = DataUtil.ObjectToInt(dr["ID_ROL_PREGUNTA_PVE"]);
                        o_Gend_Parte_Pregunta_Examen.NRO_PARTE_PREG = DataUtil.ObjectToInt(dr["NRO_PARTE_PREG"]);
                        o_Gend_Parte_Pregunta_Examen.PROBLEMATICA = DataUtil.ObjectToString(dr["PROBLEMATICA"]);
                        o_Gend_Parte_Pregunta_Examen.URL_AUDIO_PROBLEMATICA = DataUtil.ObjectToString(dr["URL_AUDIO_PROBLEMATICA"]);
                        o_Gend_Parte_Pregunta_Examen.URL_MULTIMEDIA_ENUNCIADO = DataUtil.ObjectToString(dr["URL_MULTIMEDIA_ENUNCIADO"]);
                        o_Gend_Parte_Pregunta_Examen.NRO_REPETICION = DataUtil.ObjectToInt(dr["NRO_REPETICION"]);
                        o_Gend_Parte_Pregunta_Examen.URL_IMAGEN_1 = DataUtil.ObjectToString(dr["URL_IMAGEN_1"]);
                        o_Gend_Parte_Pregunta_Examen.URL_IMAGEN_2 = DataUtil.ObjectToString(dr["URL_IMAGEN_2"]);
                        o_Gend_Parte_Pregunta_Examen.URL_IMAGEN_3 = DataUtil.ObjectToString(dr["URL_IMAGEN_3"]);
                        o_Gend_Parte_Pregunta_Examen.URL_IMAGEN_4 = DataUtil.ObjectToString(dr["URL_IMAGEN_4"]);
                        o_Gend_Parte_Pregunta_Examen.PREGUNTA_1 = DataUtil.ObjectToString(dr["PREGUNTA_1"]);
                        o_Gend_Parte_Pregunta_Examen.PREGUNTA_2 = DataUtil.ObjectToString(dr["PREGUNTA_2"]);
                        o_Gend_Parte_Pregunta_Examen.PREGUNTA_3 = DataUtil.ObjectToString(dr["PREGUNTA_3"]);
                        o_Gend_Parte_Pregunta_Examen.PREGUNTA_4 = DataUtil.ObjectToString(dr["PREGUNTA_4"]);                     
                        o_Gend_Parte_Pregunta_Examen.XML_OPCION_01 = DataUtil.XmlToObject<BEXmlOption>(DataUtil.ObjectToString(dr["XML_OPCION_1"]));
                        o_Gend_Parte_Pregunta_Examen.XML_OPCION_02 = DataUtil.XmlToObject<BEXmlOption>(DataUtil.ObjectToString(dr["XML_OPCION_2"]));
                        o_Gend_Parte_Pregunta_Examen.XML_OPCION_03 = DataUtil.XmlToObject<BEXmlOption>(DataUtil.ObjectToString(dr["XML_OPCION_3"]));
                        o_Gend_Parte_Pregunta_Examen.XML_OPCION_04 = DataUtil.XmlToObject<BEXmlOption>(DataUtil.ObjectToString(dr["XML_OPCION_4"]));
                        o_Gend_Parte_Pregunta_Examen.TIEMPO_PREPARACION = DataUtil.ObjectToInt(dr["TIEMPO_PREPARACION"]);
                        o_Gend_Parte_Pregunta_Examen.TIEMPO_RESPUESTA = DataUtil.ObjectToInt(dr["TIEMPO_RESPUESTA"]);
                        o_Gend_Parte_Pregunta_Examen.FLG_RPTA_INTERACCION = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_RPTA_INTERACCION"]));
                        o_Gend_Parte_Pregunta_Examen.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Gend_Parte_Pregunta_Examen.URL_IMAGEN_ROL = DataUtil.ObjectToString(dr["URL_IMAGEN_ROL"]);
                        o_Gend_Parte_Pregunta_Examen.DESC_ROL = DataUtil.ObjectToString(dr["DESC_ROL"]);
                        //respuestas
                        o_Gend_Parte_Pregunta_Examen.RPTA_URL_AUDIO = DataUtil.ObjectToString(dr["URL_AUDIO_RPTA"]);
                        o_Gend_Parte_Pregunta_Examen.RPTA_TEXTO = DataUtil.ObjectToString(dr["RPTA_TEXTO"]);
                        o_Gend_Parte_Pregunta_Examen.RPTA_XML_1 = DataUtil.ObjectToString(dr["RPTA_XML_1"]);
                        o_Gend_Parte_Pregunta_Examen.RPTA_XML_2 = DataUtil.ObjectToString(dr["RPTA_XML_2"]);
                        o_Gend_Parte_Pregunta_Examen.RPTA_XML_3 = DataUtil.ObjectToString(dr["RPTA_XML_3"]);
                        o_Gend_Parte_Pregunta_Examen.RPTA_XML_4 = DataUtil.ObjectToString(dr["RPTA_XML_4"]);
                        o_Gend_Parte_Pregunta_Examen.RPTA_URL_AUDIO_ROL = DataUtil.ObjectToString(dr["URL_AUDIO_RPTA_ROL"]);
                        l_Gend_Parte_Pregunta_Examen.Add(o_Gend_Parte_Pregunta_Examen);
                    }
                

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Gend_Evaluacion_Comling_Preg = new T_GEND_EVALUACION_COMLING();
                        o_Gend_Evaluacion_Comling_Preg.XID_EVALUACION_COMLING_PREG = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EVALUACION_COMLING_PREG"]), VariablesWeb.AuthKey);
                        o_Gend_Evaluacion_Comling_Preg.XID_PREGUNTA_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PREGUNTA_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Evaluacion_Comling_Preg.ID_FORMATO_PREGUNTA_PVE = DataUtil.ObjectToInt(dr["ID_FORMATO_PREGUNTA_PVE"]);
                        o_Gend_Evaluacion_Comling_Preg.NRO_PREGUNTA = DataUtil.ObjectToInt(dr["NRO_PREGUNTA"]);
                        o_Gend_Evaluacion_Comling_Preg.ENUNCIADO = DataUtil.ObjectToString(dr["ENUNCIADO"]);
                        o_Gend_Evaluacion_Comling_Preg.TOTAL_MOMENTOS = DataUtil.ObjectToInt32(dr["TOTAL_MOMENTOS"]);
                        o_Gend_Evaluacion_Comling_Preg.URL_AUDIO_ENUNCIADO = DataUtil.ObjectToString(dr["URL_AUDIO_ENUNCIADO"]);
                        o_Gend_Evaluacion_Comling_Preg.FLG_AUDIO_ENUNCIADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_AUDIO_ENUNCIADO"]));
                        o_Gend_Evaluacion_Comling_Preg.DESC_ESTRUCTURA_SECCION = DataUtil.ObjectToString(dr["DESCRIPCION_ESTRUCTURA_SECCION"]);
                        o_Gend_Evaluacion_Comling_Preg.DESC_ESTRUCTURA_PARTE = DataUtil.ObjectToString(dr["DESC_ESTRUCTURA_PARTE"]);
                        o_Gend_Evaluacion_Comling_Preg.DESC_ESTRUCTURA_PREGUNTA = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Gend_Evaluacion_Comling_Preg.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Gend_Evaluacion_Comling_Preg.List_Parte_Pregunta_Examen = l_Gend_Parte_Pregunta_Examen;
                    } 
                    cn.Close();

                    return o_Gend_Evaluacion_Comling_Preg;
                }
            }
        }

        public List<T_GEND_EVALUACION_COMLING> prd_Get_Evaluacion_Comling(string XID_EVALUACION_COMLING_PVE)
        {

            //NRO_PREGUNTA = 10;
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("SII_DGAC.PCK_CALIFICACION_DGAC_CL.SP_GET_PREGUNTAS_EVALUACION", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("P_ID_EVALUACION_COMLING_PVE", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_EVALUACION_COMLING_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("OUT_CUR_PREGUNTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GEND_EVALUACION_COMLING o_Gend_Evaluacion_Comling_Preg = null;
                    List<T_GEND_EVALUACION_COMLING> l_Gend_Parte_Pregunta_Examen = new List<T_GEND_EVALUACION_COMLING>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Gend_Evaluacion_Comling_Preg = new T_GEND_EVALUACION_COMLING();
                        o_Gend_Evaluacion_Comling_Preg.XID_EVALUACION_COMLING_PREG = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EVALUACION_COMLING_PREG"]), VariablesWeb.AuthKey);                    
                        o_Gend_Evaluacion_Comling_Preg.ID_FORMATO_PREGUNTA_PVE = DataUtil.ObjectToInt(dr["ID_FORMATO_PREGUNTA_PVE"]);
                        o_Gend_Evaluacion_Comling_Preg.NRO_PREGUNTA = DataUtil.ObjectToInt(dr["NRO_PREGUNTA"]); 
                        o_Gend_Evaluacion_Comling_Preg.DESC_ESTRUCTURA_SECCION = DataUtil.ObjectToString(dr["DESCRIPCION_ESTRUCTURA_SECCION"]);
                        o_Gend_Evaluacion_Comling_Preg.DESC_ESTRUCTURA_PARTE = DataUtil.ObjectToString(dr["DESC_ESTRUCTURA_PARTE"]);
                        o_Gend_Evaluacion_Comling_Preg.DESC_ESTRUCTURA_PREGUNTA = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        l_Gend_Parte_Pregunta_Examen.Add(o_Gend_Evaluacion_Comling_Preg);
                       
                    }
                    cn.Close();

                    return l_Gend_Parte_Pregunta_Examen;
                }
            }
        }

        public Dictionary<string, object> prd_Update_Evaluacion_Comling_Preg(T_GEND_EVALUACION_COMLING o_Gend_Evaluacion_Comling_Preg)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("SII_DGAC.PCK_PVE_DGAC_CL.PRD_UPDATE_PREG_EXAM_TEORICO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    //cmd.Parameters.Add("In_Id_Evaluacion_Comling_Preg", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Evaluacion_Comling_Preg.XID_PREGUNTA_EXAM_TEORICO, VariablesWeb.AuthKey);
                    //cmd.Parameters.Add("In_Rpta_Postulante", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Evaluacion_Comling_Preg.RPTA_POSTULANTE;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Evaluacion_Comling_Preg.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Evaluacion_Comling_Preg.FEC_ACT;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    return result;
                }
            }
        }
    }
}
