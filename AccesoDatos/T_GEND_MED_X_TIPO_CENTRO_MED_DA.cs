using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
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
    public class T_GEND_MED_X_TIPO_CENTRO_MED_DA : BaseConexion
    {
        public List<T_GEND_MED_X_TIPO_CENTRO_MED> Prd_Pag_Medico_X_Tipo_Centro_Medico(string descripcion, int idTipoCentroMedico, int idTipoMedico, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FICHA_EXAMEN.PRD_PAG_MED_X_TIPO_CENTRO_MED", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Tipo_Centro_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = idTipoCentroMedico;
                    cmd.Parameters.Add("In_Id_Tipo_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = idTipoMedico;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                  
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_MED_X_TIPO_CENTRO_MED> l_GEND_MED_X_TIPO_CENTRO_MED = new List<T_GEND_MED_X_TIPO_CENTRO_MED>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_MED_X_TIPO_CENTRO_MED o_GEND_MED_X_TIPO_CENTRO_MED = new T_GEND_MED_X_TIPO_CENTRO_MED();
                        o_GEND_MED_X_TIPO_CENTRO_MED.ID_MED_X_TIPO_CENTRO_MED = DataUtil.ObjectToInt32(dr["ID_MED_X_TIPO_CENTRO_MED"]);
                        o_GEND_MED_X_TIPO_CENTRO_MED.XID_MED_X_TIPO_CENTRO_MED = CShrapEncryption.EncryptString(dr["ID_MED_X_TIPO_CENTRO_MED"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_MED_X_TIPO_CENTRO_MED.XID_MEDICO = CShrapEncryption.EncryptString(dr["ID_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_MED_X_TIPO_CENTRO_MED.NOMBRE_MEDICO = dr["NOMBRE_MEDICO"].ToString().Trim();
                        o_GEND_MED_X_TIPO_CENTRO_MED.ESPECIALIDAD = dr["ESPECIALIDAD"].ToString().Trim();
                        o_GEND_MED_X_TIPO_CENTRO_MED.XID_TIPO_CENTRO_MEDICO = CShrapEncryption.EncryptString(dr["ID_TIPO_CENTRO_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_MED_X_TIPO_CENTRO_MED.NOMBRE_CENTRO_MEDICO = dr["NOMBRE_CENTRO_MEDICO"].ToString().Trim();
                        o_GEND_MED_X_TIPO_CENTRO_MED.XID_TIPO_MEDICO = CShrapEncryption.EncryptString(dr["ID_TIPO_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_MED_X_TIPO_CENTRO_MED.TIPO_MEDICO = dr["TIPO_MEDICO"].ToString().Trim();
                        o_GEND_MED_X_TIPO_CENTRO_MED.RANGO = DataUtil.ObjectToString(dr["RANGO"]);
                        o_GEND_MED_X_TIPO_CENTRO_MED.FECHA_INICIO_VIGENCIA = DataUtil.DateToStrDMY(dr["FECHA_INICIO_VIGENCIA"]);
                        o_GEND_MED_X_TIPO_CENTRO_MED.FECHA_FIN_VIGENCIA = DataUtil.DateToStrDMY(dr["FECHA_FIN_VIGENCIA"]);
                        o_GEND_MED_X_TIPO_CENTRO_MED.RESOLUCION = DataUtil.ObjectToString(dr["RESOLUCION"]);
                        o_GEND_MED_X_TIPO_CENTRO_MED.CODIGO = DataUtil.ObjectToString(dr["CODIGO"]);
                        o_GEND_MED_X_TIPO_CENTRO_MED.ID_USUARIO_SIIDGAC = DataUtil.ObjectToInt32(dr["ID_USUARIO_SIIDGAC"]);
                        o_GEND_MED_X_TIPO_CENTRO_MED.XID_USUARIO_SIIDGAC = CShrapEncryption.EncryptString(dr["ID_USUARIO_SIIDGAC"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_MED_X_TIPO_CENTRO_MED.USUARIO_SIIDGAC = DataUtil.ObjectToString(dr["USUARIO_SIIDGAC"]);
                        o_GEND_MED_X_TIPO_CENTRO_MED.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_GEND_MED_X_TIPO_CENTRO_MED.TotalVirtual = Convert.ToInt32(cmd.Parameters[5].Value.ToString().Trim());
                        l_GEND_MED_X_TIPO_CENTRO_MED.Add(o_GEND_MED_X_TIPO_CENTRO_MED);
                    }

                    cn.Close();
                    return l_GEND_MED_X_TIPO_CENTRO_MED;
                }
            }
        }

        public T_GEND_MED_X_TIPO_CENTRO_MED Prd_Det_Medico_X_Tipo_Centro_Medico(T_GEND_MED_X_TIPO_CENTRO_MED o_GEND_MED_X_TIPO_CENTRO_MED)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FICHA_EXAMEN.PRD_DET_MED_X_TIPO_CENTRO_MED", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Med_X_Tipo_Centro_Med", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GEND_MED_X_TIPO_CENTRO_MED.XID_MED_X_TIPO_CENTRO_MED.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_MED_X_TIPO_CENTRO_MED obj_GEND_MED_X_TIPO_CENTRO_MED = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_GEND_MED_X_TIPO_CENTRO_MED = new T_GEND_MED_X_TIPO_CENTRO_MED();
                        obj_GEND_MED_X_TIPO_CENTRO_MED.ID_MED_X_TIPO_CENTRO_MED = DataUtil.ObjectToInt32(dr["ID_MED_X_TIPO_CENTRO_MED"]);
                        obj_GEND_MED_X_TIPO_CENTRO_MED.XID_MED_X_TIPO_CENTRO_MED = CShrapEncryption.EncryptString(dr["ID_MED_X_TIPO_CENTRO_MED"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GEND_MED_X_TIPO_CENTRO_MED.XID_MEDICO = CShrapEncryption.EncryptString(dr["ID_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GEND_MED_X_TIPO_CENTRO_MED.NOMBRE_MEDICO = dr["NOMBRE_MEDICO"].ToString().Trim();
                        obj_GEND_MED_X_TIPO_CENTRO_MED.ESPECIALIDAD = dr["ESPECIALIDAD"].ToString().Trim();
                        obj_GEND_MED_X_TIPO_CENTRO_MED.XID_TIPO_CENTRO_MEDICO = CShrapEncryption.EncryptString(dr["ID_TIPO_CENTRO_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GEND_MED_X_TIPO_CENTRO_MED.NOMBRE_CENTRO_MEDICO = dr["NOMBRE_CENTRO_MEDICO"].ToString().Trim();
                        obj_GEND_MED_X_TIPO_CENTRO_MED.XID_TIPO_MEDICO = CShrapEncryption.EncryptString(dr["ID_TIPO_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GEND_MED_X_TIPO_CENTRO_MED.TIPO_MEDICO = dr["TIPO_MEDICO"].ToString().Trim();
                        obj_GEND_MED_X_TIPO_CENTRO_MED.RANGO = DataUtil.ObjectToString(dr["RANGO"]);
                        obj_GEND_MED_X_TIPO_CENTRO_MED.FECHA_INICIO_VIGENCIA = DataUtil.DateToStrDMY(dr["FECHA_INICIO_VIGENCIA"]);
                        obj_GEND_MED_X_TIPO_CENTRO_MED.FECHA_FIN_VIGENCIA = DataUtil.DateToStrDMY(dr["FECHA_FIN_VIGENCIA"]);
                        obj_GEND_MED_X_TIPO_CENTRO_MED.RESOLUCION = DataUtil.ObjectToString(dr["RESOLUCION"]);
                        obj_GEND_MED_X_TIPO_CENTRO_MED.CODIGO = DataUtil.ObjectToString(dr["CODIGO"]);
                        obj_GEND_MED_X_TIPO_CENTRO_MED.ID_USUARIO_SIIDGAC = DataUtil.ObjectToInt32(dr["ID_USUARIO_SIIDGAC"]);
                        obj_GEND_MED_X_TIPO_CENTRO_MED.XID_USUARIO_SIIDGAC = CShrapEncryption.EncryptString(dr["ID_USUARIO_SIIDGAC"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GEND_MED_X_TIPO_CENTRO_MED.USUARIO_SIIDGAC = DataUtil.ObjectToString(dr["USUARIO_SIIDGAC"]);
                        obj_GEND_MED_X_TIPO_CENTRO_MED.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_GEND_MED_X_TIPO_CENTRO_MED;
                }
            }
        }

        public Dictionary<string, object> Prd_Insertar_Medico_X_Tipo_Centro_Medico(T_GEND_MED_X_TIPO_CENTRO_MED o_GEND_MED_X_TIPO_CENTRO_MED)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FICHA_EXAMEN.PRD_INSERT_MED_X_TIPO_CENT_MED", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Medico_Evaluador", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Firma", OracleDbType.Blob).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GEND_MED_X_TIPO_CENTRO_MED.XID_MEDICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Centro_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GEND_MED_X_TIPO_CENTRO_MED.XID_TIPO_CENTRO_MEDICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GEND_MED_X_TIPO_CENTRO_MED.XID_TIPO_MEDICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Siidgac", OracleDbType.Int32, ParameterDirection.Input).Value = (o_GEND_MED_X_TIPO_CENTRO_MED.XID_USUARIO_SIIDGAC == null || DataUtil.NullString(o_GEND_MED_X_TIPO_CENTRO_MED.XID_USUARIO_SIIDGAC).Trim().Equals(string.Empty)) ? null : CShrapEncryption.DecryptString(o_GEND_MED_X_TIPO_CENTRO_MED.XID_USUARIO_SIIDGAC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Rango", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_GEND_MED_X_TIPO_CENTRO_MED.RANGO);
                    cmd.Parameters.Add("In_Fecha_Inicio_Vigencia", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_GEND_MED_X_TIPO_CENTRO_MED.FECHA_INICIO_VIGENCIA);
                    cmd.Parameters.Add("In_Fecha_Fin_Vigencia", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_GEND_MED_X_TIPO_CENTRO_MED.FECHA_FIN_VIGENCIA);
                    cmd.Parameters.Add("In_Resolucion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_GEND_MED_X_TIPO_CENTRO_MED.RESOLUCION).ToUpper();
                    cmd.Parameters.Add("In_Codigo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_GEND_MED_X_TIPO_CENTRO_MED.CODIGO).ToUpper();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GEND_MED_X_TIPO_CENTRO_MED.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GEND_MED_X_TIPO_CENTRO_MED.FEC_REG;                   

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    
                    Dictionary<string, object> result = new Dictionary<string, object>();
                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Medico_Evaluador", Convert.ToInt32(cmd.Parameters[2].Value.ToString().Trim()));

                    if (Convert.ToInt32(result["Id_Medico_Evaluador"]) != 0)
                    {
                        object firmaValue = cmd.Parameters[3].Value;

                        if (firmaValue != DBNull.Value && firmaValue != null)
                        {
                            byte[] firmaBytes = ((OracleBlob)firmaValue).Value;
                            result.Add("Firma", firmaBytes);
                        }
                    }   
                    else
                    {
                        result.Add("Firma", null);
                    }
                    cn.Close();
                    return result;
                }
            }
        }

        public Dictionary<string, object> Prd_Actualizar_Medico_X_Tipo_Centro_Medico(T_GEND_MED_X_TIPO_CENTRO_MED o_GEND_MED_X_TIPO_CENTRO_MED)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FICHA_EXAMEN.PRD_UPDATE_MED_X_TIPO_CENT_MED", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Medico_Evaluador", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Firma", OracleDbType.Blob).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Med_X_Tipo_Centro_Med", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GEND_MED_X_TIPO_CENTRO_MED.XID_MED_X_TIPO_CENTRO_MED, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GEND_MED_X_TIPO_CENTRO_MED.XID_MEDICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Centro_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GEND_MED_X_TIPO_CENTRO_MED.XID_TIPO_CENTRO_MEDICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GEND_MED_X_TIPO_CENTRO_MED.XID_TIPO_MEDICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Siidgac", OracleDbType.Int32, ParameterDirection.Input).Value = (o_GEND_MED_X_TIPO_CENTRO_MED.XID_USUARIO_SIIDGAC == null || DataUtil.NullString(o_GEND_MED_X_TIPO_CENTRO_MED.XID_USUARIO_SIIDGAC).Trim().Equals(string.Empty)) ? null : CShrapEncryption.DecryptString(o_GEND_MED_X_TIPO_CENTRO_MED.XID_USUARIO_SIIDGAC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Rango", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_GEND_MED_X_TIPO_CENTRO_MED.RANGO).ToUpper();
                    cmd.Parameters.Add("In_Fecha_Inicio_Vigencia", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_GEND_MED_X_TIPO_CENTRO_MED.FECHA_INICIO_VIGENCIA);
                    cmd.Parameters.Add("In_Fecha_Fin_Vigencia", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_GEND_MED_X_TIPO_CENTRO_MED.FECHA_FIN_VIGENCIA);
                    cmd.Parameters.Add("In_Resolucion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_GEND_MED_X_TIPO_CENTRO_MED.RESOLUCION).ToUpper();
                    cmd.Parameters.Add("In_Codigo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_GEND_MED_X_TIPO_CENTRO_MED.CODIGO).ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GEND_MED_X_TIPO_CENTRO_MED.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_GEND_MED_X_TIPO_CENTRO_MED.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_GEND_MED_X_TIPO_CENTRO_MED.FEC_ACT;                    

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    Dictionary<string, object> result = new Dictionary<string, object>();
                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Medico_Evaluador", Convert.ToInt32(cmd.Parameters[2].Value.ToString().Trim()));
                    
                    if (Convert.ToInt32(result["Id_Medico_Evaluador"]) != 0)
                    {
                        object firmaValue = cmd.Parameters[3].Value;

                        if (firmaValue != DBNull.Value && firmaValue != null)
                        {
                            byte[] firmaBytes = ((OracleBlob)firmaValue).Value;
                            result.Add("Firma", firmaBytes);
                        }
                    }
                    else
                    {
                        result.Add("Firma", null);
                    }
                    cn.Close();
                    return result;
                }
            }
        }
    }
}
