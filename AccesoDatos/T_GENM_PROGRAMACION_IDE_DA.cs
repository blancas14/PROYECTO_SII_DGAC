using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_PROGRAMACION_IDE_DA : BaseConexion
    {
        public Dictionary<string, object> prd_inserta_programa_ide(T_GENM_PROGRAMACION_IDE o_Programacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_inserta_programa_ide", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Programacion", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.ID_PERSONA_JURIDICA);
                    cmd.Parameters.Add("In_Id_Inspeccion_Lista", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.ID_LISTA_VERIFICACION_DSA);
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.ID_COORDINACION_TECNICA);
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.ID_TIPO_INSPECCION);
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.ID_GIRO);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.ID_HABILITACION);
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.ID_TIPO_ACTIVIDAD_DS);
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.ID_PERSONA_NATURAL);
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.ID_MES);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Programacion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Programacion.FEC_REG;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.ID_INSPECTOR);
                    cmd.Parameters.Add("In_Id_Tipo_Chequeo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.ID_TIPO_CHEQUEO);
                    cmd.Parameters.Add("In_Fecha_Programacion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Programacion.FECHA_PROGRAMACION).Date;

                    //Datos del Evaluador
                    cmd.Parameters.Add("In_Id_Personal_Aeronautico", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.o_T_GENM_EVALUADOR_LICENCIA.ID_PERSONAL_AERONAUTICO);
                    cmd.Parameters.Add("In_Id_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.o_T_GENM_EVALUADOR_LICENCIA.ID_LICENCIA);
                    cmd.Parameters.Add("In_Id_Nacionalidad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.o_T_GENM_EVALUADOR_LICENCIA.ID_NACIONALIDAD);
                    cmd.Parameters.Add("In_Id_Tipo_Funcion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.o_T_GENM_EVALUADOR_LICENCIA.ID_TIPO_FUNCION);
                    cmd.Parameters.Add("In_Id_Tipo_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.o_T_GENM_EVALUADOR_LICENCIA.ID_TIPO_LICENCIA);
                    cmd.Parameters.Add("In_Nombres_Eval", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Programacion.o_T_GENM_EVALUADOR_LICENCIA.NOMBRES_EVAL);
                    cmd.Parameters.Add("In_Ape_Paterno_Eval", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Programacion.o_T_GENM_EVALUADOR_LICENCIA.APELLIDO_PATERNO_EVAL);
                    cmd.Parameters.Add("In_Ape_Materno_Eval", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Programacion.o_T_GENM_EVALUADOR_LICENCIA.APELLIDO_MATERNO_EVAL);
                    cmd.Parameters.Add("In_Desc_Nacionalidad", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Programacion.o_T_GENM_EVALUADOR_LICENCIA.DESC_NACIONALIDAD);
                    cmd.Parameters.Add("In_Desc_Tipo_Funcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Programacion.o_T_GENM_EVALUADOR_LICENCIA.DESC_TIPO_FUNCION);
                    cmd.Parameters.Add("In_Desc_Tipo_Licencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Programacion.o_T_GENM_EVALUADOR_LICENCIA.DESC_TIPO_LICENCIA);
                    cmd.Parameters.Add("In_Nro_Licencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Programacion.o_T_GENM_EVALUADOR_LICENCIA.NRO_LICENCIA);
                    cmd.Parameters.Add("In_Fecha_Apto", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Programacion.o_T_GENM_EVALUADOR_LICENCIA.XFECHA_APTO_MEDICO).Equals(string.Empty) ? Convert.ToDateTime("01/01/1900").Date : DataUtil.ObjectToDateTime(o_Programacion.o_T_GENM_EVALUADOR_LICENCIA.XFECHA_APTO_MEDICO).Date;
                    cmd.Parameters.Add("In_Flg_Vencido", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Programacion.o_T_GENM_EVALUADOR_LICENCIA.FLG_VENCIDO_TRIPULANTE);                    
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.o_T_GENM_EVALUADOR_LICENCIA.ID_TIPO_DOCUMENTO);
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.o_T_GENM_EVALUADOR_LICENCIA.NUMERO_DOCUMENTO);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Programacion", cmd.Parameters[2].Value.ToString().Trim());
                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_actualiza_programa_ide(T_GENM_PROGRAMACION_IDE o_Programacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_actualiza_programa_ide", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Programacion_Ide", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Programacion.XID_PROGRAMACION_IDE, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.ID_PERSONA_JURIDICA);
                    cmd.Parameters.Add("In_Id_Inspeccion_Lista", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.ID_LISTA_VERIFICACION_DSA);
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.ID_COORDINACION_TECNICA);
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.ID_TIPO_INSPECCION);
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.ID_GIRO);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.ID_HABILITACION);
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.ID_TIPO_ACTIVIDAD_DS);
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.ID_PERSONA_NATURAL);
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.ID_MES);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Programacion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Programacion.FEC_ACT;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.ID_INSPECTOR);
                    cmd.Parameters.Add("In_Id_Tipo_Chequeo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.ID_TIPO_CHEQUEO);
                    cmd.Parameters.Add("In_Fecha_Programacion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Programacion.FECHA_PROGRAMACION).Date;

                    //Datos del Evaluador
                    cmd.Parameters.Add("In_Id_Evaluador_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.o_T_GENM_EVALUADOR_LICENCIA.ID_EVALUADOR_LICENCIA);
                    cmd.Parameters.Add("In_Id_Personal_Aeronautico", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.o_T_GENM_EVALUADOR_LICENCIA.ID_PERSONAL_AERONAUTICO);
                    cmd.Parameters.Add("In_Id_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.o_T_GENM_EVALUADOR_LICENCIA.ID_LICENCIA);
                    cmd.Parameters.Add("In_Id_Nacionalidad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.o_T_GENM_EVALUADOR_LICENCIA.ID_NACIONALIDAD);
                    cmd.Parameters.Add("In_Id_Tipo_Funcion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.o_T_GENM_EVALUADOR_LICENCIA.ID_TIPO_FUNCION);
                    cmd.Parameters.Add("In_Id_Tipo_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.o_T_GENM_EVALUADOR_LICENCIA.ID_TIPO_LICENCIA);
                    cmd.Parameters.Add("In_Nombres_Eval", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Programacion.o_T_GENM_EVALUADOR_LICENCIA.NOMBRES_EVAL);
                    cmd.Parameters.Add("In_Ape_Paterno_Eval", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Programacion.o_T_GENM_EVALUADOR_LICENCIA.APELLIDO_PATERNO_EVAL);
                    cmd.Parameters.Add("In_Ape_Materno_Eval", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Programacion.o_T_GENM_EVALUADOR_LICENCIA.APELLIDO_MATERNO_EVAL);
                    cmd.Parameters.Add("In_Desc_Nacionalidad", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Programacion.o_T_GENM_EVALUADOR_LICENCIA.DESC_NACIONALIDAD);
                    cmd.Parameters.Add("In_Desc_Tipo_Funcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Programacion.o_T_GENM_EVALUADOR_LICENCIA.DESC_TIPO_FUNCION);
                    cmd.Parameters.Add("In_Desc_Tipo_Licencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Programacion.o_T_GENM_EVALUADOR_LICENCIA.DESC_TIPO_LICENCIA);
                    cmd.Parameters.Add("In_Nro_Licencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Programacion.o_T_GENM_EVALUADOR_LICENCIA.NRO_LICENCIA);
                    cmd.Parameters.Add("In_Fecha_Apto", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Programacion.o_T_GENM_EVALUADOR_LICENCIA.XFECHA_APTO_MEDICO).Equals(string.Empty) ? Convert.ToDateTime("01/01/1900").Date : DataUtil.ObjectToDateTime(o_Programacion.o_T_GENM_EVALUADOR_LICENCIA.XFECHA_APTO_MEDICO).Date;
                    cmd.Parameters.Add("In_Flg_Vencido", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Programacion.o_T_GENM_EVALUADOR_LICENCIA.FLG_VENCIDO_TRIPULANTE);
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.o_T_GENM_EVALUADOR_LICENCIA.ID_TIPO_DOCUMENTO);
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.o_T_GENM_EVALUADOR_LICENCIA.NUMERO_DOCUMENTO);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Programacion", Convert.ToInt32(CShrapEncryption.DecryptString(o_Programacion.XID_PROGRAMACION_IDE, VariablesWeb.AuthKey)));

                    return result;
                }
            }
        }
        public T_GENM_PROGRAMACION_IDE prd_detalle_programa_ide(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_detalle_programa_ide", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Programacion_Ide", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PROGRAMACION_IDE o_PROGRAMACION_IDE = null;


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_PROGRAMACION_IDE = new T_GENM_PROGRAMACION_IDE();
                        o_PROGRAMACION_IDE.XID_PROGRAMACION_IDE = CShrapEncryption.EncryptString(dr["ID_PROGRAMACION_IDE"].ToString(), VariablesWeb.AuthKey);
                        o_PROGRAMACION_IDE.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_PROGRAMACION_IDE.ID_LISTA_VERIFICACION_DSA = DataUtil.ObjectToIntTryParse(dr["ID_LISTA_VERIFICACION_DSA"]);
                        o_PROGRAMACION_IDE.ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]);
                        o_PROGRAMACION_IDE.ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]);
                        o_PROGRAMACION_IDE.ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]);
                        o_PROGRAMACION_IDE.ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]);
                        o_PROGRAMACION_IDE.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_PROGRAMACION_IDE.ID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        o_PROGRAMACION_IDE.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]);
                        o_PROGRAMACION_IDE.ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]);
                        o_PROGRAMACION_IDE.DESC_GIRO = DataUtil.ObjectToStringTryParse(dr["DESC_GIRO"]);
                        o_PROGRAMACION_IDE.DESC_HABILITACION = DataUtil.ObjectToStringTryParse(dr["DESC_HABILITACION"]);
                        o_PROGRAMACION_IDE.DESC_TIPO_INSPECCION = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_INSPECCION"]);
                        o_PROGRAMACION_IDE.DESC_LISTA = DataUtil.ObjectToStringTryParse(dr["DESC_LISTA"]);
                        o_PROGRAMACION_IDE.DESC_RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_PROGRAMACION_IDE.DESC_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]);
                        o_PROGRAMACION_IDE.NOMBRE_INSPECTOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSPECTOR"]);
                        o_PROGRAMACION_IDE.ID_TIPO_CONFIGURACION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CONFIGURACION"]);
                    }

                    cn.Close();

                    return o_PROGRAMACION_IDE;
                }
            }
        }

        public List<T_GENM_PROGRAMACION_IDE> prd_pagina_programa_ide(int Id_Persona_Natural, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_pagina_programa_ide", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Persona_Natural);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PROGRAMACION_IDE> l_T_GENM_PROGRAMACION_IDE = new List<T_GENM_PROGRAMACION_IDE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PROGRAMACION_IDE o_T_GENM_PROGRAMACION_IDE = new T_GENM_PROGRAMACION_IDE();
                        o_T_GENM_PROGRAMACION_IDE.XID_PROGRAMACION_IDE = CShrapEncryption.EncryptString(dr["ID_PROGRAMACION_IDE"].ToString().Trim(), VariablesWeb.AuthKey);                        
                        o_T_GENM_PROGRAMACION_IDE.DESC_LISTA = DataUtil.ObjectToStringTryParse(dr["DESC_LISTA"]);
                        o_T_GENM_PROGRAMACION_IDE.DESC_RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["DESC_RAZON_SOCIAL"]);
                        o_T_GENM_PROGRAMACION_IDE.DESC_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]);
                        o_T_GENM_PROGRAMACION_IDE.DESC_ANIO = DataUtil.ObjectToStringTryParse(dr["DESC_ANIO"]);
                        o_T_GENM_PROGRAMACION_IDE.FLG_VIEW = DataUtil.ObjectToStringTryParse(dr["FLG_VIEW"]);
                        o_T_GENM_PROGRAMACION_IDE.NOMBRE_INSPECTOR = DataUtil.ObjectToStringTryParse(dr["INSPECTOR_ENCARGADO"]);
                        o_T_GENM_PROGRAMACION_IDE.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_T_GENM_PROGRAMACION_IDE.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());

                        l_T_GENM_PROGRAMACION_IDE.Add(o_T_GENM_PROGRAMACION_IDE);
                    }

                    cn.Close();
                    return l_T_GENM_PROGRAMACION_IDE;
                }
            }
        }
        public Dictionary<string, object> prd_estado_programa_ide(T_GENM_PROGRAMACION_IDE o_Programacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_estado_programa_ide", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Programa_Ide", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_Programacion.ID_PROGRAMACION_IDE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Programacion.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Programacion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Programacion.FEC_ACT;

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

        public List<T_GENM_PROGRAMACION_IDE> prd_listar_bandeja_eval(int PAGE, int PAGESIZE, int MES_INICIO, int MES_FIN, int ANIO, int USUARIO_EVAL)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_listar_bandeja_eval", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("IN_USUARIO_EVAL", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(USUARIO_EVAL);
                    cmd.Parameters.Add("IN_MES_INICIO", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(MES_INICIO);
                    cmd.Parameters.Add("IN_MES_FIN", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(MES_FIN);
                    cmd.Parameters.Add("IN_ANO", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(ANIO);
                    cmd.Parameters.Add("IN_PAGE", OracleDbType.Varchar2, ParameterDirection.Input).Value = PAGE;
                    cmd.Parameters.Add("IN_PAGESIZE", OracleDbType.Varchar2, ParameterDirection.Input).Value = PAGESIZE;
                    cmd.Parameters.Add("OUT_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_VAR_TOTAL", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PROGRAMACION_IDE> l_GENM_PROGRAMACION_IDE = new List<T_GENM_PROGRAMACION_IDE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PROGRAMACION_IDE o_GENM_PROGRAMACION_IDE = new T_GENM_PROGRAMACION_IDE();
                        o_GENM_PROGRAMACION_IDE.XID_PROGRAMACION_IDE = CShrapEncryption.EncryptString(dr["ID_PROGRAMACION_IDE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PROGRAMACION_IDE.ID_PROGRAMACION_IDE = DataUtil.ObjectToIntTryParse(dr["ID_PROGRAMACION_IDE"]);
                        o_GENM_PROGRAMACION_IDE.NOMBRE_INSPECTOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSPECTOR"]);
                        o_GENM_PROGRAMACION_IDE.DESC_LISTA = DataUtil.ObjectToStringTryParse(dr["DESC_LISTA"]);
                        o_GENM_PROGRAMACION_IDE.DESC_ANIO = DataUtil.ObjectToStringTryParse(dr["DESC_ANIO"]);
                        o_GENM_PROGRAMACION_IDE.DESC_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]);
                        o_GENM_PROGRAMACION_IDE.ID_ESTADO_PROGRAMACION = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_PROGRAMACION"]);
                        o_GENM_PROGRAMACION_IDE.ID_USUARIO_EVAL = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]);
                        o_GENM_PROGRAMACION_IDE.ID_EVALUACION_COMPLEMENTARIA = DataUtil.ObjectToIntTryParse(dr["ID_EVALUACION_COMPLEMENTARIA"]);
                        o_GENM_PROGRAMACION_IDE.CODIGO = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);
                        o_GENM_PROGRAMACION_IDE.TotalVirtual = Convert.ToInt32(cmd.Parameters[7].Value.ToString().Trim());
                        l_GENM_PROGRAMACION_IDE.Add(o_GENM_PROGRAMACION_IDE);
                    }

                    cn.Close();
                    return l_GENM_PROGRAMACION_IDE;
                }
            }
        }

        public T_GENM_PROGRAMACION_IDE prd_get_datos_programacion(T_GENM_PROGRAMACION_IDE o_T_GENM_PROGRAMACION_IDE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_get_datos_programacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario_Ide", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_PROGRAMACION_IDE.ID_USUARIO_EVAL;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_PROGRAMACION_IDE.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_PROGRAMACION_IDE.ID_TIPO_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_PROGRAMACION_IDE.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("Out_Cur_Ins_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Licencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Chequeo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Documento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PROGRAMACION_IDE o_Programacion_IDE = new T_GENM_PROGRAMACION_IDE();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Programacion_IDE.DESC_RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_Programacion_IDE.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]);
                        o_Programacion_IDE.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                    }

                    List<T_GENM_INSPECTOR> l_GENM_INSPECTOR = new List<T_GENM_INSPECTOR>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_INSPECTOR o_Inspector = new T_GENM_INSPECTOR();
                        o_Inspector.ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]);
                        o_Inspector.XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSPECTOR"]);
                        o_Inspector.ID_TIPO_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR"]);
                        l_GENM_INSPECTOR.Add(o_Inspector);
                    }
                    o_Programacion_IDE.l_T_GENM_INSPECTOR = l_GENM_INSPECTOR;

                    List<T_MAE_MES> l_MAE_MES = new List<T_MAE_MES>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_MES o_Mes = new T_MAE_MES();
                        o_Mes.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_Mes.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_MAE_MES.Add(o_Mes);
                    }
                    o_Programacion_IDE.l_T_MAE_MES = l_MAE_MES;

                    List<T_GENM_LISTA_VERIFICACION_DSA> l_Lista_Verifica = new List<T_GENM_LISTA_VERIFICACION_DSA>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_LISTA_VERIFICACION_DSA o_Lista_Verifica = new T_GENM_LISTA_VERIFICACION_DSA();
                        o_Lista_Verifica.ID_LISTA_VERIFICACION_DSA = DataUtil.ObjectToIntTryParse(dr["ID_LISTA_VERIFICACION_DSA"]);
                        o_Lista_Verifica.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Lista_Verifica.Add(o_Lista_Verifica);
                    }
                    o_Programacion_IDE.l_T_GENM_LISTA_VERIFICACION = l_Lista_Verifica;

                    //Datos del Tipo de Licencia
                    List<T_MAE_TIPO_LICENCIA> l_Tipo_Licencia = new List<T_MAE_TIPO_LICENCIA>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_TIPO_LICENCIA o_Tipo_Licencia = new T_MAE_TIPO_LICENCIA();
                        o_Tipo_Licencia.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString(), VariablesWeb.AuthKey);
                        o_Tipo_Licencia.DESCRIPCION_ESPANOL = dr["DESCRIPCION_ESPANOL"].ToString();
                        o_Tipo_Licencia.DESCRIPCION_INGLES = dr["DESCRIPCION_INGLES"].ToString();
                        l_Tipo_Licencia.Add(o_Tipo_Licencia);
                    }
                    o_Programacion_IDE.l_T_MAE_TIPO_LICENCIA = l_Tipo_Licencia;

                    List<T_MAE_TIPO_CHEQUEO> l_MAE_TIPO_CHEQUEO = new List<T_MAE_TIPO_CHEQUEO>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_MAE_TIPO_CHEQUEO o_Tipo_Chequeo = new T_MAE_TIPO_CHEQUEO();
                        o_Tipo_Chequeo.ID_TIPO_CHEQUEO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CHEQUEO"]);
                        o_Tipo_Chequeo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_MAE_TIPO_CHEQUEO.Add(o_Tipo_Chequeo);
                    }
                    o_Programacion_IDE.l_T_MAE_TIPO_CHEQUEO = l_MAE_TIPO_CHEQUEO;

                    List<T_MAE_TIPO_DOCUMENTO> Tipo_Documento = new List<T_MAE_TIPO_DOCUMENTO>();
                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_MAE_TIPO_DOCUMENTO o_Tipo_Documento = new T_MAE_TIPO_DOCUMENTO();
                        o_Tipo_Documento.XTIPODOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Tipo_Documento.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        Tipo_Documento.Add(o_Tipo_Documento);
                    }
                    o_Programacion_IDE.T_MAE_TIPO_DOCUMENTO = Tipo_Documento;


                    o_Programacion_IDE.l_T_MAE_TIPO_INSPECCION = new List<T_MAE_TIPO_INSPECCION>();
                    o_Programacion_IDE.l_T_GENM_GIRO = new List<T_GENM_GIRO>();
                    o_Programacion_IDE.l_T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();
                    cn.Close();

                    return o_Programacion_IDE;
                }
            }
        }

        public T_GENM_PROGRAMACION_IDE prd_edit_programa_ide(T_GENM_PROGRAMACION_IDE o_T_GENM_PROGRAMACION_IDE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_edit_programa_ide", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Programacion_Ide", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_GENM_PROGRAMACION_IDE.XID_PROGRAMACION_IDE.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Ide", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_PROGRAMACION_IDE.ID_USUARIO_EVAL;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_PROGRAMACION_IDE.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilita", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Evaluados", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Licencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Chequeo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Documento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PROGRAMACION_IDE o_Programacion_IDE = new T_GENM_PROGRAMACION_IDE();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Programacion_IDE.XID_PROGRAMACION_IDE = CShrapEncryption.EncryptString(dr["ID_PROGRAMACION_IDE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Programacion_IDE.ID_LISTA_VERIFICACION_DSA = DataUtil.ObjectToIntTryParse(dr["ID_LISTA_VERIFICACION_DSA"]);
                        o_Programacion_IDE.ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]);
                        o_Programacion_IDE.ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]);
                        o_Programacion_IDE.ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]);
                        o_Programacion_IDE.ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]);
                        o_Programacion_IDE.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_Programacion_IDE.ID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        o_Programacion_IDE.ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]);
                        o_Programacion_IDE.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]);
                        o_Programacion_IDE.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Programacion_IDE.DESC_RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_Programacion_IDE.MOTIVO = DataUtil.ObjectToStringTryParse(dr["MOTIVO"]);
                        o_Programacion_IDE.ID_ESTADO_PROGRAMACION = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_PROGRAMACION"]);
                        o_Programacion_IDE.ID_TIPO_CHEQUEO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CHEQUEO"]);
                        o_Programacion_IDE.FECHA_PROGRAMACION = DataUtil.ObjectToDateTimeNull(dr["FECHA_PROGRAMACION"]);
                        o_Programacion_IDE.DESC_TIPO_CHEQUEO = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_CHEQUEO"]);
                        o_Programacion_IDE.NOMBRE_INSTRUCTOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_IDE"]);
                        o_Programacion_IDE.XFECHA_CANCELACION = DataUtil.ObjectToStringTryParse(dr["FECHA_CANCELACION"]);
                    }

                    List<T_GENM_LISTA_VERIFICACION_DSA> l_Lista_Verifica = new List<T_GENM_LISTA_VERIFICACION_DSA>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_LISTA_VERIFICACION_DSA o_Lista_Verifica = new T_GENM_LISTA_VERIFICACION_DSA();
                        o_Lista_Verifica.ID_LISTA_VERIFICACION_DSA = DataUtil.ObjectToIntTryParse(dr["ID_LISTA_VERIFICACION_DSA"]);
                        o_Lista_Verifica.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Lista_Verifica.Add(o_Lista_Verifica);
                    }
                    o_Programacion_IDE.l_T_GENM_LISTA_VERIFICACION = l_Lista_Verifica;

                    List<T_MAE_TIPO_INSPECCION> l_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_TipoInspeccion = new T_MAE_TIPO_INSPECCION();
                        o_TipoInspeccion.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        o_TipoInspeccion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Tipo_Inspeccion.Add(o_TipoInspeccion);
                    }
                    o_Programacion_IDE.l_T_MAE_TIPO_INSPECCION = l_Tipo_Inspeccion;

                    List<T_GENM_GIRO> l_Giro = new List<T_GENM_GIRO>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_GIRO o_T_Genm_Giro = new T_GENM_GIRO();
                        o_T_Genm_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_T_Genm_Giro.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_T_Genm_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_Giro.Add(o_T_Genm_Giro);
                    }
                    o_Programacion_IDE.l_T_GENM_GIRO = l_Giro;

                    List<T_GENM_HABILITACION> l_Habilita = new List<T_GENM_HABILITACION>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_GENM_HABILITACION o_T_GENM_HABILITACION = new T_GENM_HABILITACION();
                        o_T_GENM_HABILITACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_GENM_HABILITACION.XHABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_HABILITACION.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        l_Habilita.Add(o_T_GENM_HABILITACION);
                    }
                    o_Programacion_IDE.l_T_GENM_HABILITACION = l_Habilita;

                    List<T_GENM_INSPECTOR> l_GENM_INSPECTOR = new List<T_GENM_INSPECTOR>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_GENM_INSPECTOR o_Inspector = new T_GENM_INSPECTOR();
                        o_Inspector.ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]);
                        o_Inspector.XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSPECTOR"]);
                        o_Inspector.ID_TIPO_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR"]);
                        l_GENM_INSPECTOR.Add(o_Inspector);
                    }
                    o_Programacion_IDE.l_T_GENM_INSPECTOR = l_GENM_INSPECTOR;

                    List<T_MAE_MES> l_MAE_MES = new List<T_MAE_MES>();
                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_MAE_MES o_Mes = new T_MAE_MES();
                        o_Mes.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_Mes.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_MAE_MES.Add(o_Mes);
                    }
                    o_Programacion_IDE.l_T_MAE_MES = l_MAE_MES;

                    o_Programacion_IDE.o_T_GENM_EVALUADOR_LICENCIA = new T_GENM_EVALUADOR_LICENCIA();
                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {                        
                        o_Programacion_IDE.o_T_GENM_EVALUADOR_LICENCIA.XID_EVALUADOR_LICENCIA = CShrapEncryption.EncryptString(dr["ID_EVALUADOR_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);                        
                        o_Programacion_IDE.o_T_GENM_EVALUADOR_LICENCIA.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(dr["ID_PERSONAL_AERONAUTICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Programacion_IDE.o_T_GENM_EVALUADOR_LICENCIA.XID_LICENCIA = CShrapEncryption.EncryptString(dr["ID_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Programacion_IDE.o_T_GENM_EVALUADOR_LICENCIA.NOMBRES_EVAL = DataUtil.ObjectToStringTryParse(dr["NOMBRES_EVAL"]);
                        o_Programacion_IDE.o_T_GENM_EVALUADOR_LICENCIA.APELLIDO_PATERNO_EVAL = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO_EVAL"]);
                        o_Programacion_IDE.o_T_GENM_EVALUADOR_LICENCIA.APELLIDO_MATERNO_EVAL = DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO_EVAL"]);
                        o_Programacion_IDE.o_T_GENM_EVALUADOR_LICENCIA.XID_NACIONALIDAD = CShrapEncryption.EncryptString(dr["ID_NACIONALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Programacion_IDE.o_T_GENM_EVALUADOR_LICENCIA.DESC_NACIONALIDAD = DataUtil.ObjectToStringTryParse(dr["DESC_NACIONALIDAD"]);
                        o_Programacion_IDE.o_T_GENM_EVALUADOR_LICENCIA.XID_TIPO_FUNCION = CShrapEncryption.EncryptString(dr["ID_TIPO_FUNCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Programacion_IDE.o_T_GENM_EVALUADOR_LICENCIA.DESC_TIPO_FUNCION = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_FUNCION"]);
                        o_Programacion_IDE.o_T_GENM_EVALUADOR_LICENCIA.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Programacion_IDE.o_T_GENM_EVALUADOR_LICENCIA.DESC_TIPO_LICENCIA = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_LICENCIA"]);
                        o_Programacion_IDE.o_T_GENM_EVALUADOR_LICENCIA.NRO_LICENCIA = DataUtil.ObjectToStringTryParse(dr["NRO_LICENCIA"]);
                        o_Programacion_IDE.o_T_GENM_EVALUADOR_LICENCIA.XFECHA_APTO_MEDICO = DataUtil.ObjectToStringTryParse(dr["XFECHA_APTO_MEDICO"]);
                        o_Programacion_IDE.o_T_GENM_EVALUADOR_LICENCIA.FLG_VENCIDO_TRIPULANTE = DataUtil.ObjectToStringTryParse(dr["FLG_VENCIDO_EVAL"]);
                        o_Programacion_IDE.o_T_GENM_EVALUADOR_LICENCIA.ID_TIPO_DOCUMENTO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_DOCUMENTO"]);
                        o_Programacion_IDE.o_T_GENM_EVALUADOR_LICENCIA.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(dr["NUMERO_DOCUMENTO"]);
                    }

                    List<T_MAE_TIPO_LICENCIA> l_Tipo_Licencia = new List<T_MAE_TIPO_LICENCIA>();
                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        T_MAE_TIPO_LICENCIA o_Tipo_Licencia = new T_MAE_TIPO_LICENCIA();
                        o_Tipo_Licencia.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString(), VariablesWeb.AuthKey);
                        o_Tipo_Licencia.DESCRIPCION_ESPANOL = dr["DESCRIPCION_ESPANOL"].ToString();
                        o_Tipo_Licencia.DESCRIPCION_INGLES = dr["DESCRIPCION_INGLES"].ToString();
                        l_Tipo_Licencia.Add(o_Tipo_Licencia);
                    }
                    o_Programacion_IDE.l_T_MAE_TIPO_LICENCIA = l_Tipo_Licencia;

                    List<T_MAE_TIPO_CHEQUEO> l_Tipo_Chequeo = new List<T_MAE_TIPO_CHEQUEO>();
                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        T_MAE_TIPO_CHEQUEO o_Tipo_Chequeo = new T_MAE_TIPO_CHEQUEO();
                        o_Tipo_Chequeo.ID_TIPO_CHEQUEO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CHEQUEO"]);
                        o_Tipo_Chequeo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Tipo_Chequeo.Add(o_Tipo_Chequeo);
                    }
                    o_Programacion_IDE.l_T_MAE_TIPO_CHEQUEO = l_Tipo_Chequeo;

                    List<T_MAE_TIPO_DOCUMENTO> Tipo_Documento = new List<T_MAE_TIPO_DOCUMENTO>();
                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        T_MAE_TIPO_DOCUMENTO o_Tipo_Documento = new T_MAE_TIPO_DOCUMENTO();
                        o_Tipo_Documento.XTIPODOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Tipo_Documento.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        Tipo_Documento.Add(o_Tipo_Documento);
                    }
                    o_Programacion_IDE.T_MAE_TIPO_DOCUMENTO = Tipo_Documento;

                    cn.Close();

                    return o_Programacion_IDE;
                }
            }
        }
        public List<T_GENM_PROGRAMACION_IDE> prd_listar_bandeja_gen_eval(int PAGE, int PAGESIZE, int PERSONA_JURIDICA, int MES_INICIO, int MES_FIN, int LISTA_VERIFICACION, int Id_Anio, int INSPECTOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_listar_bandeja_gen_eval", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("IN_PERSONA_JURIDICA", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(PERSONA_JURIDICA);
                    cmd.Parameters.Add("IN_MES_INICIO", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(MES_INICIO);
                    cmd.Parameters.Add("IN_MES_FIN", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(MES_FIN);
                    cmd.Parameters.Add("IN_LISTA_VERIFICACION", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(LISTA_VERIFICACION);
                    cmd.Parameters.Add("IN_INSPECTOR", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(INSPECTOR);
                    cmd.Parameters.Add("IN_ANO", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Anio);
                    cmd.Parameters.Add("IN_PAGE", OracleDbType.Varchar2, ParameterDirection.Input).Value = PAGE;
                    cmd.Parameters.Add("IN_PAGESIZE", OracleDbType.Varchar2, ParameterDirection.Input).Value = PAGESIZE;
                    cmd.Parameters.Add("OUT_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_VAR_TOTAL", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PROGRAMACION_IDE> l_GENM_PROGRAMACION_IDE = new List<T_GENM_PROGRAMACION_IDE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PROGRAMACION_IDE o_GENM_PROGRAMACION_IDE = new T_GENM_PROGRAMACION_IDE();
                        o_GENM_PROGRAMACION_IDE.XID_PROGRAMACION_IDE = CShrapEncryption.EncryptString(dr["ID_PROGRAMACION_IDE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PROGRAMACION_IDE.ID_PROGRAMACION_IDE = DataUtil.ObjectToIntTryParse(dr["ID_PROGRAMACION_IDE"]);
                        o_GENM_PROGRAMACION_IDE.NOMBRE_INSPECTOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSPECTOR"]);
                        o_GENM_PROGRAMACION_IDE.DESC_LISTA = DataUtil.ObjectToStringTryParse(dr["DESC_LISTA"]);
                        o_GENM_PROGRAMACION_IDE.DESC_ANIO = DataUtil.ObjectToStringTryParse(dr["DESC_ANIO"]);
                        o_GENM_PROGRAMACION_IDE.DESC_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]);
                        o_GENM_PROGRAMACION_IDE.ID_ESTADO_PROGRAMACION = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_PROGRAMACION"]);
                        o_GENM_PROGRAMACION_IDE.ID_USUARIO_EVAL = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]);
                        o_GENM_PROGRAMACION_IDE.ID_EVALUACION_COMPLEMENTARIA = DataUtil.ObjectToIntTryParse(dr["ID_EVALUACION_COMPLEMENTARIA"]);
                        o_GENM_PROGRAMACION_IDE.CODIGO = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);
                        o_GENM_PROGRAMACION_IDE.TotalVirtual = Convert.ToInt32(cmd.Parameters[9].Value.ToString().Trim());
                        l_GENM_PROGRAMACION_IDE.Add(o_GENM_PROGRAMACION_IDE);
                    }

                    cn.Close();
                    return l_GENM_PROGRAMACION_IDE;
                }
            }
        }

        public T_GENM_PROGRAMACION_IDE prd_filtros_bandeja_evaluacion(int In_CT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_filtros_bandeja_evaluacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(In_CT);                    
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Anio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PROGRAMACION_IDE o_Programacion_IDE = new T_GENM_PROGRAMACION_IDE();


                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_Persona_Juridica.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Persona_Juridica.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        l_GENM_PERSONA_JURIDICA.Add(o_Persona_Juridica);
                    }
                    o_Programacion_IDE.l_T_GENM_PERSONA_JURIDICA = l_GENM_PERSONA_JURIDICA;

                    List<T_MAE_MES> l_MAE_MES = new List<T_MAE_MES>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_MES o_Mes = new T_MAE_MES();
                        o_Mes.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_Mes.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_MAE_MES.Add(o_Mes);
                    }
                    o_Programacion_IDE.l_T_MAE_MES = l_MAE_MES;

                    List<T_GENM_LISTA_VERIFICACION_DSA> l_Lista_Verifica = new List<T_GENM_LISTA_VERIFICACION_DSA>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_LISTA_VERIFICACION_DSA o_Lista_Verifica = new T_GENM_LISTA_VERIFICACION_DSA();
                        o_Lista_Verifica.ID_LISTA_VERIFICACION_DSA = DataUtil.ObjectToIntTryParse(dr["ID_LISTA_VERIFICACION_DSA"]);
                        o_Lista_Verifica.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Lista_Verifica.Add(o_Lista_Verifica);
                    }
                    o_Programacion_IDE.l_T_GENM_LISTA_VERIFICACION = l_Lista_Verifica;

                    List<T_MAE_ANO> l_Mae_Ano = new List<T_MAE_ANO>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_MAE_ANO o_Anio = new T_MAE_ANO();
                        o_Anio.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]);
                        o_Anio.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Mae_Ano.Add(o_Anio);
                    }
                    o_Programacion_IDE.l_T_MAE_ANO = l_Mae_Ano;

                    cn.Close();

                    return o_Programacion_IDE;
                }
            }
        }

        public Dictionary<string, object> prd_baja_programa_ide(T_GENM_PROGRAMACION_IDE o_Programacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_baja_programa_ide", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Programacion_Ide", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Programacion.XID_PROGRAMACION_IDE, VariablesWeb.AuthKey));                    
                    cmd.Parameters.Add("In_Motivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Programacion.MOTIVO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Programacion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Programacion.FEC_ACT;
                    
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
        public List<T_GENM_PROGRAMACION_IDE> prd_listar_evaluaciones_IDE(int Id_Persona_Juridica, int Id_Inspector, int Id_Persona_Natural, int Id_Lista, int Id_Estado_Programacion, int Id_Tipo_Chequeo, string str_fec_ini, string str_fec_fin, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_listar_evaluaciones_IDE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Persona_Juridica);
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Inspector);
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Persona_Natural);
                    cmd.Parameters.Add("In_Id_Lista_Verificacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Lista);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_ini.Trim()).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_fin.Trim()).Date;
                    cmd.Parameters.Add("In_Id_Estado_Programacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Estado_Programacion);
                    cmd.Parameters.Add("In_Id_Tipo_Chequeo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Tipo_Chequeo);
                    

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PROGRAMACION_IDE> l_GENM_PROGRAMACION_IDE = new List<T_GENM_PROGRAMACION_IDE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PROGRAMACION_IDE o_GENM_PROGRAMACION_IDE = new T_GENM_PROGRAMACION_IDE();
                        o_GENM_PROGRAMACION_IDE.XID_PROGRAMACION_IDE = CShrapEncryption.EncryptString(dr["ID_PROGRAMACION_IDE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PROGRAMACION_IDE.ID_PROGRAMACION_IDE = DataUtil.ObjectToIntTryParse(dr["ID_PROGRAMACION_IDE"]);
                        o_GENM_PROGRAMACION_IDE.NOMBRE_INSPECTOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSPECTOR"]);
                        o_GENM_PROGRAMACION_IDE.DESC_LISTA = DataUtil.ObjectToStringTryParse(dr["DESC_LISTA"]);
                        o_GENM_PROGRAMACION_IDE.DESC_ANIO = DataUtil.ObjectToStringTryParse(dr["DESC_ANIO"]);
                        o_GENM_PROGRAMACION_IDE.DESC_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]);
                        o_GENM_PROGRAMACION_IDE.ID_ESTADO_PROGRAMACION = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_PROGRAMACION"]);
                        o_GENM_PROGRAMACION_IDE.ID_USUARIO_EVAL = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]);
                        o_GENM_PROGRAMACION_IDE.ID_EVALUACION_COMPLEMENTARIA = DataUtil.ObjectToIntTryParse(dr["ID_EVALUACION_COMPLEMENTARIA"]);
                        o_GENM_PROGRAMACION_IDE.CODIGO = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);
                        o_GENM_PROGRAMACION_IDE.NOMBRE_INSTRUCTOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSTRUCTOR"]);
                        o_GENM_PROGRAMACION_IDE.XFECHA_PROGRAMACION = DataUtil.ObjectToStringTryParse(dr["FECHA_PROGRAMACION"]);
                        o_GENM_PROGRAMACION_IDE.DESC_TIPO_CHEQUEO = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_CHEQUEO"]);
                        o_GENM_PROGRAMACION_IDE.NOMBRE_EVALUADO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_EVALUADO"]);
                        o_GENM_PROGRAMACION_IDE.TotalVirtual = Convert.ToInt32(cmd.Parameters[2].Value.ToString().Trim());
                        l_GENM_PROGRAMACION_IDE.Add(o_GENM_PROGRAMACION_IDE);
                    }

                    cn.Close();
                    return l_GENM_PROGRAMACION_IDE;
                }
            }
        }

        public List<BEPersonal> prd_lista_instructor(string In_Criterio, int Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_lista_instructor", cn))
                {


                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = In_Criterio.ToUpper().Trim();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("Out_Cur_Personal", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEPersonal> l_GENM_PERSONAL = new List<BEPersonal>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEPersonal o_TGENM_PERSONAL = new BEPersonal();
                        o_TGENM_PERSONAL.ID_PERSONA_NATURAL = Convert.ToInt32(dr["ID_PERSONA_NATURAL"]);
                        o_TGENM_PERSONAL.NOMBRES = dr["FULLNAME_PERSONA_NATURAL"].ToString().Trim();
                        l_GENM_PERSONAL.Add(o_TGENM_PERSONAL);
                    }

                    cn.Close();
                    return l_GENM_PERSONAL;
                }
            }
        }
        public T_GENM_PROGRAMACION_IDE prd_filtros_lista_evaluacion(int In_CT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_filtros_lista_evaluacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(In_CT);
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;                    
                    cmd.Parameters.Add("Out_Cur_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Estado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Chequeo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PROGRAMACION_IDE o_Programacion_IDE = new T_GENM_PROGRAMACION_IDE();


                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_Persona_Juridica.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Persona_Juridica.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        l_GENM_PERSONA_JURIDICA.Add(o_Persona_Juridica);
                    }
                    o_Programacion_IDE.l_T_GENM_PERSONA_JURIDICA = l_GENM_PERSONA_JURIDICA;                                      

                    List<T_GENM_LISTA_VERIFICACION_DSA> l_Lista_Verifica = new List<T_GENM_LISTA_VERIFICACION_DSA>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_LISTA_VERIFICACION_DSA o_Lista_Verifica = new T_GENM_LISTA_VERIFICACION_DSA();
                        o_Lista_Verifica.ID_LISTA_VERIFICACION_DSA = DataUtil.ObjectToIntTryParse(dr["ID_LISTA_VERIFICACION_DSA"]);
                        o_Lista_Verifica.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Lista_Verifica.Add(o_Lista_Verifica);
                    }
                    o_Programacion_IDE.l_T_GENM_LISTA_VERIFICACION = l_Lista_Verifica;

                    List<T_GENM_INSPECTOR> l_Genm_Inspector = new List<T_GENM_INSPECTOR>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_INSPECTOR o_Inspector = new T_GENM_INSPECTOR();
                        o_Inspector.ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]);
                        o_Inspector.XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSPECTOR"]);
                        l_Genm_Inspector.Add(o_Inspector);
                    }
                    o_Programacion_IDE.l_T_GENM_INSPECTOR = l_Genm_Inspector;

                    List<T_MAE_ESTADO_EVALUACION_IDE> l_Estado_Evaluacion = new List<T_MAE_ESTADO_EVALUACION_IDE>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_MAE_ESTADO_EVALUACION_IDE o_Estado_Evaluacion = new T_MAE_ESTADO_EVALUACION_IDE();
                        o_Estado_Evaluacion.ID_ESTADO_EVALUACION_IDE = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_EVALUACION_IDE"]);
                        o_Estado_Evaluacion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Estado_Evaluacion.Add(o_Estado_Evaluacion);
                    }
                    o_Programacion_IDE.l_T_MAE_ESTADO_EVALUACION_IDE = l_Estado_Evaluacion;

                    List<T_MAE_TIPO_CHEQUEO> l_Tipo_Chequeo = new List<T_MAE_TIPO_CHEQUEO>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_TIPO_CHEQUEO o_Tipo_Chequeo = new T_MAE_TIPO_CHEQUEO();
                        o_Tipo_Chequeo.ID_TIPO_CHEQUEO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CHEQUEO"]);
                        o_Tipo_Chequeo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Tipo_Chequeo.Add(o_Tipo_Chequeo);
                    }
                    o_Programacion_IDE.l_T_MAE_TIPO_CHEQUEO = l_Tipo_Chequeo;

                    cn.Close();

                    return o_Programacion_IDE;
                }
            }
        }
        public Dictionary<string, object> prd_eliminar_evaluacion_ide(T_GENM_PROGRAMACION_IDE o_Programacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_eliminar_evaluacion_ide", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Programacion_Ide", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Programacion.XID_PROGRAMACION_IDE, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Motivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Programacion.MOTIVO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Programacion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Programacion.FEC_ACT;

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

        public T_GENM_PROGRAMACION_IDE prd_view_programa_ide(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_view_programa_ide", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Programacion_Ide", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Evaluados", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PROGRAMACION_IDE o_Programacion_IDE = null;


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Programacion_IDE = new T_GENM_PROGRAMACION_IDE();
                        o_Programacion_IDE.XID_PROGRAMACION_IDE = CShrapEncryption.EncryptString(dr["ID_PROGRAMACION_IDE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Programacion_IDE.ID_LISTA_VERIFICACION_DSA = DataUtil.ObjectToIntTryParse(dr["ID_LISTA_VERIFICACION_DSA"]);
                        o_Programacion_IDE.ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]);
                        o_Programacion_IDE.ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]);
                        o_Programacion_IDE.ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]);
                        o_Programacion_IDE.ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]);
                        o_Programacion_IDE.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_Programacion_IDE.ID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        o_Programacion_IDE.ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]);
                        o_Programacion_IDE.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]);
                        o_Programacion_IDE.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Programacion_IDE.DESC_RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_Programacion_IDE.MOTIVO = DataUtil.ObjectToStringTryParse(dr["MOTIVO"]);
                        o_Programacion_IDE.ID_ESTADO_PROGRAMACION = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_PROGRAMACION"]);
                        o_Programacion_IDE.ID_TIPO_CHEQUEO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CHEQUEO"]);
                        o_Programacion_IDE.FECHA_PROGRAMACION = DataUtil.ObjectToDateTimeNull(dr["FECHA_PROGRAMACION"]);
                        o_Programacion_IDE.DESC_TIPO_CHEQUEO = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_CHEQUEO"]);
                        o_Programacion_IDE.NOMBRE_INSTRUCTOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_IDE"]);
                        o_Programacion_IDE.XFECHA_CANCELACION = DataUtil.ObjectToStringTryParse(dr["FECHA_CANCELACION"]);
                    }

                    o_Programacion_IDE.o_T_GENM_EVALUADOR_LICENCIA = new T_GENM_EVALUADOR_LICENCIA();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        o_Programacion_IDE.o_T_GENM_EVALUADOR_LICENCIA.XID_EVALUADOR_LICENCIA = CShrapEncryption.EncryptString(dr["ID_EVALUADOR_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Programacion_IDE.o_T_GENM_EVALUADOR_LICENCIA.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(dr["ID_PERSONAL_AERONAUTICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Programacion_IDE.o_T_GENM_EVALUADOR_LICENCIA.XID_LICENCIA = CShrapEncryption.EncryptString(dr["ID_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Programacion_IDE.o_T_GENM_EVALUADOR_LICENCIA.NOMBRES_EVAL = DataUtil.ObjectToStringTryParse(dr["NOMBRES_EVAL"]);
                        o_Programacion_IDE.o_T_GENM_EVALUADOR_LICENCIA.APELLIDO_PATERNO_EVAL = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO_EVAL"]);
                        o_Programacion_IDE.o_T_GENM_EVALUADOR_LICENCIA.APELLIDO_MATERNO_EVAL = DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO_EVAL"]);
                        o_Programacion_IDE.o_T_GENM_EVALUADOR_LICENCIA.XID_NACIONALIDAD = CShrapEncryption.EncryptString(dr["ID_NACIONALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Programacion_IDE.o_T_GENM_EVALUADOR_LICENCIA.DESC_NACIONALIDAD = DataUtil.ObjectToStringTryParse(dr["DESC_NACIONALIDAD"]);
                        o_Programacion_IDE.o_T_GENM_EVALUADOR_LICENCIA.XID_TIPO_FUNCION = CShrapEncryption.EncryptString(dr["ID_TIPO_FUNCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Programacion_IDE.o_T_GENM_EVALUADOR_LICENCIA.DESC_TIPO_FUNCION = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_FUNCION"]);
                        o_Programacion_IDE.o_T_GENM_EVALUADOR_LICENCIA.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Programacion_IDE.o_T_GENM_EVALUADOR_LICENCIA.DESC_TIPO_LICENCIA = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_LICENCIA"]);
                        o_Programacion_IDE.o_T_GENM_EVALUADOR_LICENCIA.NRO_LICENCIA = DataUtil.ObjectToStringTryParse(dr["NRO_LICENCIA"]);
                        o_Programacion_IDE.o_T_GENM_EVALUADOR_LICENCIA.XFECHA_APTO_MEDICO = DataUtil.ObjectToStringTryParse(dr["XFECHA_APTO_MEDICO"]);
                        o_Programacion_IDE.o_T_GENM_EVALUADOR_LICENCIA.FLG_VENCIDO_TRIPULANTE = DataUtil.ObjectToStringTryParse(dr["FLG_VENCIDO_EVAL"]);
                        o_Programacion_IDE.o_T_GENM_EVALUADOR_LICENCIA.ID_TIPO_DOCUMENTO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_DOCUMENTO"]);
                        o_Programacion_IDE.o_T_GENM_EVALUADOR_LICENCIA.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(dr["NUMERO_DOCUMENTO"]);
                    }

                    cn.Close();

                    return o_Programacion_IDE;
                }
            }
        }
    }
}
