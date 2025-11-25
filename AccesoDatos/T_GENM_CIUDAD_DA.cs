using AccesoDatos.Base;
using Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_CIUDAD_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_GENM_CIUDAD> prd_sel_pag_ciudad(string txtDescripcion, string txtPais, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_pag_ciudad", cn))
                {
                    string PAIS = txtPais.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtPais.ToString().Trim(), VariablesWeb.AuthKey);
                    
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtDescripcion.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(PAIS);
                    cmd.Parameters.Add("Out_Cur_Ciudad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CIUDAD> l_GENM_CIUDAD = new List<T_GENM_CIUDAD>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CIUDAD o_GENM_CIUDAD = new T_GENM_CIUDAD();
                        o_GENM_CIUDAD.XCIUDAD = CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_CIUDAD.XID_PAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_CIUDAD.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_GENM_CIUDAD.DESPAIS = dr["DESPAIS"].ToString().Trim();
                        o_GENM_CIUDAD.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_GENM_CIUDAD.TotalVirtual = Convert.ToInt32(cmd.Parameters[5].Value.ToString().Trim());
                        l_GENM_CIUDAD.Add(o_GENM_CIUDAD);
                    }

                    cn.Close();
                    return l_GENM_CIUDAD;
                }
            }
        }

        public T_GENM_CIUDAD prd_select_ciudad(T_GENM_CIUDAD o_T_Genm_Ciudad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_ciudad", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = (o_T_Genm_Ciudad.XCIUDAD.Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Ciudad.XCIUDAD, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Ciudad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Pais", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_Genm_Ciudad.ID_CIUDAD = 0;
                        o_T_Genm_Ciudad.XCIUDAD = CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Ciudad.XID_PAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Ciudad.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Ciudad.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    List<T_GENM_PAIS> l_T_Genm_Pais = new List<T_GENM_PAIS>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_PAIS o_T_Genm_Pais = new T_GENM_PAIS();
                        o_T_Genm_Pais.XPAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Pais.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_T_Genm_Pais.Add(o_T_Genm_Pais);
                    }
                    o_T_Genm_Ciudad.l_T_Genm_Pais = l_T_Genm_Pais;

                    cn.Close();
                    return o_T_Genm_Ciudad;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_ciudad(T_GENM_CIUDAD o_T_Genm_Ciudad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_inserta_ciudad", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Ciudad.XID_PAIS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Genm_Ciudad.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Genm_Ciudad.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Ciudad.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Ciudad.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Ciudad.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Ciudad.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[7].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[8].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_actualiza_ciudad(T_GENM_CIUDAD o_T_Genm_Ciudad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_actualiza_ciudad", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Ciudad.XCIUDAD, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Ciudad.XID_PAIS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Genm_Ciudad.DESCRIPCION.ToUpper();

                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Genm_Ciudad.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Ciudad.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Ciudad.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Ciudad.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Ciudad.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[8].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[9].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public List<T_GENM_CIUDAD> prd_select_cb_ciudad(string id_pais)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_select_cb_ciudad", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(id_pais, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Ciudad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CIUDAD> l_GENM_CIUDAD = new List<T_GENM_CIUDAD>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CIUDAD o_TGENM_CIUDAD = new T_GENM_CIUDAD();
                        o_TGENM_CIUDAD.ID_CIUDAD = 0;
                        o_TGENM_CIUDAD.XCIUDAD = CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CIUDAD.XID_PAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CIUDAD.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_CIUDAD.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        l_GENM_CIUDAD.Add(o_TGENM_CIUDAD);
                    }


                    cn.Close();
                    return l_GENM_CIUDAD;

                }
            }
        }

        public List<T_GENM_CIUDAD> prd_select_pais_ciudad_ds()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_pais_ciudad_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Pais", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CIUDAD> l_GENM_CIUDAD = new List<T_GENM_CIUDAD>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CIUDAD o_TGENM_CIUDAD = new T_GENM_CIUDAD();
                        o_TGENM_CIUDAD.ID_CIUDAD = 0;
                        o_TGENM_CIUDAD.XID_CIUDAD = Convert.ToInt32(dr["ID_CIUDAD"].ToString().Trim());
                        o_TGENM_CIUDAD.XCIUDAD = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey) +
                                                "^" + CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CIUDAD.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_GENM_CIUDAD.Add(o_TGENM_CIUDAD);
                    }
                    
                    cn.Close();
                    return l_GENM_CIUDAD;

                }
            }
        }

        public List<T_GENM_CIUDAD> prd_select_pais_ciudad_Cumplimiento(int In_Id_Plan_Vigilancia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_select_Ciudad_Reporte", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Plan_Vigilancia;
                    cmd.Parameters.Add("Out_Cur_Ciudad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CIUDAD> l_GENM_CIUDAD = new List<T_GENM_CIUDAD>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CIUDAD o_TGENM_CIUDAD = new T_GENM_CIUDAD();
                        o_TGENM_CIUDAD.ID_CIUDAD = 0;
                        o_TGENM_CIUDAD.XID_CIUDAD = Convert.ToInt32(dr["ID_CIUDAD"].ToString().Trim());
                        o_TGENM_CIUDAD.XCIUDAD = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey) +
                                                "^" + CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CIUDAD.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_GENM_CIUDAD.Add(o_TGENM_CIUDAD);
                    }

                    cn.Close();
                    return l_GENM_CIUDAD;

                }
            }
        }

        public List<T_GENM_CIUDAD> prd_select_pais_ciudad_Cumplimiento_Inspector(int In_Id_Plan_Vigilancia, int In_Id_Inspector)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_select_Ciudad_Reporte_Insp", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Plan_Vigilancia;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Inspector;
                    cmd.Parameters.Add("Out_Cur_Ciudad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CIUDAD> l_GENM_CIUDAD = new List<T_GENM_CIUDAD>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CIUDAD o_TGENM_CIUDAD = new T_GENM_CIUDAD();
                        o_TGENM_CIUDAD.ID_CIUDAD = 0;
                        o_TGENM_CIUDAD.XID_CIUDAD = Convert.ToInt32(dr["ID_CIUDAD"].ToString().Trim());
                        o_TGENM_CIUDAD.XCIUDAD = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey) +
                                                "^" + CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CIUDAD.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_GENM_CIUDAD.Add(o_TGENM_CIUDAD);
                    }

                    cn.Close();
                    return l_GENM_CIUDAD;

                }
            }
        }

        public List<T_GENM_CIUDAD> prd_select_pais_ciudad_ds_insp(string XMES, int DESCRIPCION_ANO, string XID_INSPECTOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_pais_ciudad_ds_insp", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = XID_INSPECTOR;                    
                    cmd.Parameters.Add("Out_Pais", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = DESCRIPCION_ANO;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(XMES.Trim());

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CIUDAD> l_GENM_CIUDAD = new List<T_GENM_CIUDAD>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CIUDAD o_TGENM_CIUDAD = new T_GENM_CIUDAD();
                        o_TGENM_CIUDAD.ID_CIUDAD = 0;
                        o_TGENM_CIUDAD.XCIUDAD = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey) +
                                                "^" + CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CIUDAD.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_GENM_CIUDAD.Add(o_TGENM_CIUDAD);
                    }

                    cn.Close();
                    return l_GENM_CIUDAD;

                }
            }
        }

        public List<T_GENM_CIUDAD> prd_select_pais_ciudad_X_insp(string XID_INSPECTOR, string XANO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_pais_ciudad_X_insp", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = XID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XANO.Trim(), VariablesWeb.AuthKey)); 
                    cmd.Parameters.Add("Out_Pais", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CIUDAD> l_GENM_CIUDAD = new List<T_GENM_CIUDAD>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CIUDAD o_TGENM_CIUDAD = new T_GENM_CIUDAD();
                        o_TGENM_CIUDAD.ID_CIUDAD = 0;
                        o_TGENM_CIUDAD.XCIUDAD = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey) +
                                                "^" + CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CIUDAD.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_GENM_CIUDAD.Add(o_TGENM_CIUDAD);
                    }

                    cn.Close();
                    return l_GENM_CIUDAD;

                }
            }
        }

        public List<T_GENM_CIUDAD> prd_get_pais_ciudad_ds(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_pais_ciudad_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("Out_Pais", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CIUDAD> l_GENM_CIUDAD = new List<T_GENM_CIUDAD>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CIUDAD o_TGENM_CIUDAD = new T_GENM_CIUDAD();
                        o_TGENM_CIUDAD.ID_CIUDAD = Convert.ToInt32(dr["ID_CIUDAD"].ToString().Trim());                        
                        o_TGENM_CIUDAD.XCIUDAD = CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CIUDAD.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_GENM_CIUDAD.Add(o_TGENM_CIUDAD);
                    }

                    cn.Close();
                    return l_GENM_CIUDAD;

                }
            }
        }

        public List<T_GENM_CIUDAD> prd_get_ciudad_discrep(string Id_Plan_Vigilancia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_ciudad_discrep", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Pais", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CIUDAD> l_GENM_CIUDAD = new List<T_GENM_CIUDAD>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CIUDAD o_TGENM_CIUDAD = new T_GENM_CIUDAD();
                        o_TGENM_CIUDAD.ID_CIUDAD = Convert.ToInt32(dr["ID_CIUDAD"].ToString().Trim());
                        o_TGENM_CIUDAD.XCIUDAD = CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CIUDAD.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_GENM_CIUDAD.Add(o_TGENM_CIUDAD);
                    }

                    cn.Close();
                    return l_GENM_CIUDAD;

                }
            }
        }
        public List<T_GENM_CIUDAD> prd_get_ciudad_aprobado(string Id_Plan_Vigilancia, string Id_Mes, int Id_Estado_Aprobado, int Id_Estado_Programado)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_ciudad_aprobado", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Estado_Aprobado", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Estado_Aprobado;
                    cmd.Parameters.Add("In_Id_Estado_Programado", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Estado_Programado;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CIUDAD> l_GENM_CIUDAD = new List<T_GENM_CIUDAD>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CIUDAD o_TGENM_CIUDAD = new T_GENM_CIUDAD();
                        o_TGENM_CIUDAD.ID_CIUDAD = Convert.ToInt32(dr["ID_CIUDAD"].ToString().Trim());
                        o_TGENM_CIUDAD.XCIUDAD = CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CIUDAD.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_GENM_CIUDAD.Add(o_TGENM_CIUDAD);
                    }

                    cn.Close();
                    return l_GENM_CIUDAD;

                }
            }
        }


    }
}
