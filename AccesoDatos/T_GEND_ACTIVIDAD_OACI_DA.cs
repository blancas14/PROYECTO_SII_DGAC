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
    public class T_GEND_ACTIVIDAD_OACI_DA : BaseConexion
    {
        public List<T_GEND_ACTIVIDAD_OACI> prd_lista_actividad(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_lista_actividad", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Meta_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_ACTIVIDAD_OACI> l_Actividad = new List<T_GEND_ACTIVIDAD_OACI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ACTIVIDAD_OACI o_Actividad = new T_GEND_ACTIVIDAD_OACI();
                        o_Actividad.XID_ACTIVIDAD_OACI = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_OACI"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_META_OACI = CShrapEncryption.EncryptString(dr["ID_META_OACI"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.ITEM = DataUtil.ObjectToIntTryParse(dr["ITEM"]);
                        o_Actividad.ACTIVIDAD = DataUtil.ObjectToStringTryParse(dr["ACTIVIDAD"]);
                        o_Actividad.ENTREGABLE = DataUtil.ObjectToStringTryParse(dr["ENTREGABLE"]);
                        o_Actividad.XFECHA_PROGRAMA = "Del " + DataUtil.ObjectToDateTime(dr["FECHA_PROGRAMA_INICIO"]).ToString("dd'/'MM'/'yyyy") + " al " + DataUtil.ObjectToDateTime(dr["FECHA_PROGRAMA_FINAL"]).ToString("dd'/'MM'/'yyyy");
                        o_Actividad.ID_EST_ACTIVIDAD_OACI = DataUtil.ObjectToIntTryParse(dr["ID_EST_ACTIVIDAD_OACI"]);
                        o_Actividad.DESC_ESTADO = DataUtil.ObjectToStringTryParse(dr["DESC_ESTADO"]);
                        o_Actividad.XFECHA_CUMPLE = DataUtil.NullString(dr["FECHA_CUMPLIDO"]).Trim().Equals(string.Empty) == true ? "" : DataUtil.ObjectToDateTime(dr["FECHA_CUMPLIDO"]).ToString("dd'/'MM'/'yyyy");
                        o_Actividad.EVIDENCIA = DataUtil.ObjectToStringTryParse(dr["EVIDENCIA"]);
                        o_Actividad.COMENTARIO = DataUtil.ObjectToStringTryParse(dr["COMENTARIO"]);
                        o_Actividad.ID_DIFICULTAD_OACI = DataUtil.ObjectToIntTryParse(dr["ID_DIFICULTAD_OACI"]);
                        o_Actividad.DESC_DIFICULTAD = DataUtil.ObjectToStringTryParse(dr["DESC_DIFICULTAD"]);
                        o_Actividad.OBS_JEFE = DataUtil.ObjectToStringTryParse(dr["OBS_JEFE"]);
                        o_Actividad.ID_SEGUIMIENTO = DataUtil.ObjectToIntTryParse(dr["ID_SEGUIMIENTO"]);
                        l_Actividad.Add(o_Actividad);
                    }

                    cn.Close();
                    return l_Actividad;
                }
            }
        }

        public T_GEND_ACTIVIDAD_OACI prd_get_actividad_oaci(T_GEND_ACTIVIDAD_OACI Actividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_get_actividad_oaci", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Actividad_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Actividad.XID_ACTIVIDAD_OACI, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GEND_ACTIVIDAD_OACI o_Actividad = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Actividad = new T_GEND_ACTIVIDAD_OACI();
                        o_Actividad.XID_ACTIVIDAD_OACI = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_OACI"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.ITEM = DataUtil.ObjectToIntTryParse(dr["ITEM"]);
                        o_Actividad.META = DataUtil.ObjectToStringTryParse(dr["META"]);
                        o_Actividad.ACTIVIDAD = DataUtil.ObjectToStringTryParse(dr["ACTIVIDAD"]);
                        o_Actividad.ENTREGABLE = DataUtil.ObjectToStringTryParse(dr["ENTREGABLE"]);
                        o_Actividad.FECHA_PROGRAMA_INICIO = DataUtil.ObjectToDateTimeTryParse(dr["FECHA_PROGRAMA_INICIO"]);
                        o_Actividad.FECHA_PROGRAMA_FINAL = DataUtil.ObjectToDateTimeTryParse(dr["FECHA_PROGRAMA_FINAL"]);
                        o_Actividad.ID_EST_ACTIVIDAD_OACI = DataUtil.ObjectToIntTryParse(dr["ID_EST_ACTIVIDAD_OACI"]);
                        o_Actividad.FECHA_CUMPLIDO = DataUtil.NullString(dr["FECHA_CUMPLIDO"]).Equals(string.Empty) == true ? (DateTime?)null : DataUtil.ObjectToDateTimeTryParse(dr["FECHA_CUMPLIDO"]);
                        o_Actividad.EVIDENCIA = DataUtil.ObjectToStringTryParse(dr["EVIDENCIA"]);
                        o_Actividad.COMENTARIO = DataUtil.ObjectToStringTryParse(dr["COMENTARIO"]);
                        o_Actividad.ID_DIFICULTAD_OACI = DataUtil.ObjectToIntTryParse(dr["ID_DIFICULTAD_OACI"]);
                        o_Actividad.DESC_DIFICULTAD = DataUtil.ObjectToStringTryParse(dr["DESC_DIFICULTAD"]);
                        o_Actividad.OBS_JEFE = DataUtil.ObjectToStringTryParse(dr["OBS_JEFE"]);
                        o_Actividad.ID_PROPIETARIO = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]);
                        o_Actividad.ID_SEGUIMIENTO = DataUtil.ObjectToIntTryParse(dr["ID_SEGUIMIENTO_OACI"]);
                        
                    }

                    cn.Close();
                    return o_Actividad;
                }
            }
        }
        public Dictionary<string, object> prd_update_actividad(T_GEND_ACTIVIDAD_OACI Actividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_update_actividad", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    /*Datos del Informe*/
                    cmd.Parameters.Add("In_Id_Actividad_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = Actividad.ID_ACTIVIDAD_OACI;
                    cmd.Parameters.Add("In_Actividad", OracleDbType.Varchar2, ParameterDirection.Input).Value = Actividad.ACTIVIDAD;
                    cmd.Parameters.Add("In_Entregable", OracleDbType.Varchar2, ParameterDirection.Input).Value = Actividad.ENTREGABLE;
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Actividad.FECHA_PROGRAMA_INICIO;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Actividad.FECHA_PROGRAMA_FINAL;
                    cmd.Parameters.Add("In_Id_Estado", OracleDbType.Int32, ParameterDirection.Input).Value = Actividad.ID_EST_ACTIVIDAD_OACI;
                    cmd.Parameters.Add("In_Fecha_Cumple", OracleDbType.Date, ParameterDirection.Input).Value = Actividad.XFECHA_CUMPLE;
                    cmd.Parameters.Add("In_Evidencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = Actividad.EVIDENCIA;
                    cmd.Parameters.Add("In_Comentario", OracleDbType.Varchar2, ParameterDirection.Input).Value = Actividad.COMENTARIO;
                    cmd.Parameters.Add("In_Id_Dificultad", OracleDbType.Int32, ParameterDirection.Input).Value = Actividad.ID_DIFICULTAD_OACI;
                    cmd.Parameters.Add("In_Desc_Dificultad", OracleDbType.Varchar2, ParameterDirection.Input).Value = Actividad.DESC_DIFICULTAD;
                    cmd.Parameters.Add("In_Obs_Jefe", OracleDbType.Varchar2, ParameterDirection.Input).Value = Actividad.OBS_JEFE;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(Actividad.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = Actividad.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = Actividad.FEC_REG;
                    cmd.Parameters.Add("In_Id_Meta_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = Actividad.ID_META_OACI;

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

        public Dictionary<string, object> prd_insert_actividad(T_GEND_ACTIVIDAD_OACI Actividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_insert_actividad", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    /*Datos del Informe*/
                    cmd.Parameters.Add("In_Id_Meta_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = Actividad.ID_META_OACI;
                    cmd.Parameters.Add("In_Actividad", OracleDbType.Varchar2, ParameterDirection.Input).Value = Actividad.ACTIVIDAD;
                    cmd.Parameters.Add("In_Entregable", OracleDbType.Varchar2, ParameterDirection.Input).Value = Actividad.ENTREGABLE;
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Actividad.FECHA_PROGRAMA_INICIO;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Actividad.FECHA_PROGRAMA_FINAL;
                    cmd.Parameters.Add("In_Id_Estado", OracleDbType.Int32, ParameterDirection.Input).Value = Actividad.ID_EST_ACTIVIDAD_OACI;
                    cmd.Parameters.Add("In_Fecha_Cumple", OracleDbType.Date, ParameterDirection.Input).Value = Actividad.XFECHA_CUMPLE;
                    cmd.Parameters.Add("In_Evidencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = Actividad.EVIDENCIA;
                    cmd.Parameters.Add("In_Comentario", OracleDbType.Varchar2, ParameterDirection.Input).Value = Actividad.COMENTARIO;
                    cmd.Parameters.Add("In_Id_Dificultad", OracleDbType.Int32, ParameterDirection.Input).Value = Actividad.ID_DIFICULTAD_OACI;
                    cmd.Parameters.Add("In_Desc_Dificultad", OracleDbType.Varchar2, ParameterDirection.Input).Value = Actividad.DESC_DIFICULTAD;
                    cmd.Parameters.Add("In_Obs_Jefe", OracleDbType.Varchar2, ParameterDirection.Input).Value = Actividad.OBS_JEFE;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(Actividad.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = Actividad.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = Actividad.FEC_REG;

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
        public List<T_GEND_ACTIVIDAD_OACI> prd_pagina_actividad(string Id_Informe_Oaci, int NumPag = 1, int CantRegxPag = 5)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_pagina_actividad", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Informe_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Informe_Oaci.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_ACTIVIDAD_OACI> l_T_Actividad = new List<T_GEND_ACTIVIDAD_OACI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ACTIVIDAD_OACI o_Actividad = new T_GEND_ACTIVIDAD_OACI();
                        o_Actividad.XID_ACTIVIDAD_OACI = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_OACI"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.ITEM = DataUtil.ObjectToIntTryParse(dr["ITEM"]);
                        o_Actividad.META = DataUtil.ObjectToStringTryParse(dr["META"]);
                        o_Actividad.ACTIVIDAD = DataUtil.ObjectToStringTryParse(dr["ACTIVIDAD"]);
                        o_Actividad.ENTREGABLE = DataUtil.ObjectToStringTryParse(dr["ENTREGABLE"]);
                        o_Actividad.XFECHA_PROGRAMA = DataUtil.ObjectToDateTime(dr["FECHA_PROGRAMA_INICIO"]).ToString("dd'/'MM'/'yyyy") + "-" + DataUtil.ObjectToDateTime(dr["FECHA_PROGRAMA_FINAL"]).ToString("dd'/'MM'/'yyyy");
                        o_Actividad.ID_EST_ACTIVIDAD_OACI = DataUtil.ObjectToIntTryParse(dr["ID_EST_ACTIVIDAD_OACI"]);
                        o_Actividad.DESC_ESTADO = DataUtil.ObjectToStringTryParse(dr["DESC_ESTADO"]);
                        o_Actividad.XFECHA_CUMPLE = DataUtil.NullString(dr["FECHA_CUMPLIDO"]).Trim().Equals(string.Empty) == true ? "" : DataUtil.ObjectToDateTime(dr["FECHA_CUMPLIDO"]).ToString("dd'/'MM'/'yyyy");
                        o_Actividad.EVIDENCIA = DataUtil.ObjectToStringTryParse(dr["EVIDENCIA"]);
                        o_Actividad.COMENTARIO = DataUtil.ObjectToStringTryParse(dr["COMENTARIO"]);
                        o_Actividad.ID_DIFICULTAD_OACI = DataUtil.ObjectToIntTryParse(dr["ID_DIFICULTAD_OACI"]);
                        o_Actividad.DESC_DIFICULTAD = DataUtil.ObjectToStringTryParse(dr["DESC_DIFICULTAD"]);
                        o_Actividad.OBS_JEFE = DataUtil.ObjectToStringTryParse(dr["OBS_JEFE"]);
                        o_Actividad.ID_SEGUIMIENTO = DataUtil.ObjectToIntTryParse(dr["ID_SEGUIMIENTO_OACI"]);
                        o_Actividad.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());

                        l_T_Actividad.Add(o_Actividad);
                    }

                    cn.Close();
                    return l_T_Actividad;
                }
            }
        }
        public Dictionary<string, object> prd_delete_actividad(T_GEND_ACTIVIDAD_OACI o_Actividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_delete_actividad", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Id_Actividad_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_ACTIVIDAD_OACI, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Item", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ITEM;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Actividad.FLG_ESTADO).ToString();
                    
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
