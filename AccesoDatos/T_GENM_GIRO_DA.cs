using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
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
    public class T_GENM_GIRO_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_GENM_DIRECCION_MTC> prd_pagina_direccion_mtc(string Filtro, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_pagina_direccion_mtc", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro.Trim().ToUpper();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Direccionmtc", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DIRECCION_MTC> l_GENM_DIRECCION_MTC = new List<T_GENM_DIRECCION_MTC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DIRECCION_MTC o_TGENM_DIRECCIONMTC = new T_GENM_DIRECCION_MTC();
                        o_TGENM_DIRECCIONMTC.XDIRECCIONMTC = CShrapEncryption.EncryptString(dr["ID_DIRECCION_MTC"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_DIRECCIONMTC.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_DIRECCIONMTC.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TGENM_DIRECCIONMTC.TotalVirtual = Convert.ToInt32(cmd.Parameters[3].Value.ToString().Trim());
                        l_GENM_DIRECCION_MTC.Add(o_TGENM_DIRECCIONMTC);
                    }

                    cn.Close();
                    return l_GENM_DIRECCION_MTC;
                }
            }
        }

        public List<T_GENM_GIRO> prd_select_giro_mtc()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_select_giro_mtc", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Direccionmtc", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> l_GENM_DIRECCION_MTC = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_TGENM_DIRECCIONMTC = new T_GENM_GIRO();
                        //o_TGENM_DIRECCIONMTC.XDIRECCIONMTC = CShrapEncryption.EncryptString(dr["ID_DIRECCION_MTC"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_DIRECCIONMTC.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_GENM_DIRECCION_MTC.Add(o_TGENM_DIRECCIONMTC);
                    }

                    cn.Close();
                    return l_GENM_DIRECCION_MTC;
                }
            }
        }

        public T_GENM_DIRECCION_MTC prd_detalle_direccion_mtc(T_GENM_DIRECCION_MTC o_TGENM_DIRECCIONMTC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_detalle_direccion_mtc", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdDireccionmtc", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DIRECCIONMTC.XDIRECCIONMTC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Direccionmtc", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_DIRECCION_MTC obj_TGENM_DIRECCIONMTC = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGENM_DIRECCIONMTC = new T_GENM_DIRECCION_MTC();
                        obj_TGENM_DIRECCIONMTC.ID_DIRECCION_MTC = 0;
                        obj_TGENM_DIRECCIONMTC.XDIRECCIONMTC = CShrapEncryption.EncryptString(dr["ID_DIRECCION_MTC"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_DIRECCIONMTC.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TGENM_DIRECCIONMTC.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TGENM_DIRECCIONMTC;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_direccion_mtc(T_GENM_DIRECCION_MTC o_TGENM_DIRECCIONMTC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_inserta_direccion_mtc", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_DIRECCIONMTC.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_DIRECCIONMTC.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DIRECCIONMTC.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DIRECCIONMTC.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DIRECCIONMTC.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DIRECCIONMTC.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[6].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[7].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_actualiza_direccion_mtc(T_GENM_DIRECCION_MTC o_TGENM_DIRECCIONMTC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_actualiza_direccion_mtc", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdDireccionmtc", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DIRECCIONMTC.XDIRECCIONMTC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_DIRECCIONMTC.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_DIRECCIONMTC.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DIRECCIONMTC.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DIRECCIONMTC.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DIRECCIONMTC.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DIRECCIONMTC.FEC_ACT;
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

        public List<T_GENM_GIRO> prd_select_giro()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_select_giro", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> l_T_GENM_GIRO = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_T_GENM_GIRO = new T_GENM_GIRO();
                        o_T_GENM_GIRO.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_T_GENM_GIRO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_GENM_GIRO.XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_GENM_GIRO.Add(o_T_GENM_GIRO);
                    }

                    cn.Close();
                    return l_T_GENM_GIRO;
                }
            }
        }

        public List<T_GENM_GIRO> prd_pagina_giro(string DESCRIPCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_pagina_giro", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DESCRIPCION.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> Giros = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_Giro = new T_GENM_GIRO();
                        o_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_Giro.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Giro.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        Giros.Add(o_Giro);
                    }

                    cn.Close();
                    return Giros;
                }
            }
        }

        public List<T_GENM_COORDINACION_TECNICA> prd_select_coordinacion2()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_select_coordinacion2", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Coordinacion_Tecnica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_COORDINACION_TECNICA> Coordinaciones = new List<T_GENM_COORDINACION_TECNICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_COORDINACION_TECNICA o_Coordinacion = new T_GENM_COORDINACION_TECNICA();
                        o_Coordinacion.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        o_Coordinacion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Coordinacion.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        Coordinaciones.Add(o_Coordinacion);
                    }

                    cn.Close();
                    return Coordinaciones;
                }
            }
        }

        public T_GENM_GIRO prd_get_giro(int ID_GIRO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_detalle_Giro", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = ID_GIRO;
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_GIRO obj_T_GENM_GIRO = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_T_GENM_GIRO = new T_GENM_GIRO();
                        obj_T_GENM_GIRO.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj_T_GENM_GIRO.XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GENM_GIRO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_T_GENM_GIRO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_T_GENM_GIRO;

                }
            }
        }

        public Dictionary<string, object> prd_create_giro(T_GENM_GIRO o_Giro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_inserta_giro", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Giro.DESCRIPCION.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Coordinaciones", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", o_Giro.ID_COORDINACION_TECNICAS.ToArray());
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Giro.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Giro.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[4].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[5].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_update_giro(T_GENM_GIRO o_Giro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_update_giro", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = o_Giro.ID_GIRO;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Giro.DESCRIPCION.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Coordinaciones", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", o_Giro.ID_COORDINACION_TECNICAS.ToArray());
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Giro.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Giro.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Giro.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[6].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[7].Value.ToString().Trim());

                    return result;
                }
            }
        }


        public List<int> prd_select_coordinacion_x_giro(int ID_GIRO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_select_coordinacion_x_giro", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_GIRO;
                    cmd.Parameters.Add("Out_Cur_Coordinacion_Tecnica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<int> ID_COORDINACION_TECNICAS = new List<int>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_COORDINACION_TECNICA o_Coordinacion = new T_GENM_COORDINACION_TECNICA();
                        o_Coordinacion.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        o_Coordinacion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Coordinacion.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        ID_COORDINACION_TECNICAS.Add(o_Coordinacion.ID_COORDINACION_TECNICA);
                    }

                    cn.Close();
                    return ID_COORDINACION_TECNICAS;
                }
            }
        }

        public List<T_GENM_GIRO> prd_select_coord_x_giro_habil(int In_Id_Coordinacion_Tecnica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_select_coord_x_giro_habil", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_T_Genm_Giro = new T_GENM_GIRO();
                        o_T_Genm_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_T_Genm_Giro.DESCRIPCION = dr["DESCRIPCION_GIRO"].ToString();
                        o_T_Genm_Giro.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        o_T_Genm_Giro.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey);
                        o_T_Genm_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_COORDINACIONTEC_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_Genm_Giro.Add(o_T_Genm_Giro);
                    }

                    cn.Close();
                    return l_T_Genm_Giro;
                }
            }
        }
        /**/
        public List<T_MAE_AERODROMO> prd_sel_per_aerodromo_helip_ae(int In_Id_Giro, int In_Id_Habilitacion = 0, int In_Id_Persona_Juridica = 0, string In_Id_Aerodromo = "", string In_Id_Helipuerto = "")
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_sel_per_aerodromo_helip_ae", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Giro;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Habilitacion;
                    cmd.Parameters.Add("In_Id_PersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = In_Id_Aerodromo;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Varchar2, ParameterDirection.Input).Value = In_Id_Helipuerto;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_AERODROMO> l_T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_AERODROMO o_T_Mae_Aerodromo = new T_MAE_AERODROMO();
                        o_T_Mae_Aerodromo.DESCRIPCION =
                            (Convert.ToInt32(dr["ID_AERODROMO"]) == 0 ? (Convert.ToInt32(dr["ID_HELIPUERTO"]) == 0 ? string.Empty : "HELIPUERTO: " + dr["DESCRIPCION"].ToString().Trim() + " OACI: " + dr["OACI_HELIPUERTO"].ToString().Trim()) : "AERODROMO: " + dr["DESCRIPCION"].ToString().Trim() + " OACI: " + dr["OACI"].ToString().Trim())
                            + " - " + dr["DES_CIUDAD"].ToString().Trim()
                            ;

                        o_T_Mae_Aerodromo.XAERODROMO = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HELIPUERTO"].ToString().Trim(), VariablesWeb.AuthKey);

                        l_T_Mae_Aerodromo.Add(o_T_Mae_Aerodromo);
                    }

                    cn.Close();
                    return l_T_Mae_Aerodromo;
                }
            }
        }
        /**/
        public List<T_MAE_AERODROMO> prd_sel_per_aero_helip_ae(int In_Id_Giro, int In_Id_Habilitacion = 0, string In_Id_Persona_Juridica = "")
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_sel_per_aero_helip_ae", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Giro;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Habilitacion;
                    cmd.Parameters.Add("In_Id_PersonaJuridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = In_Id_Persona_Juridica;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_AERODROMO> l_T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        l_T_Mae_Aerodromo.Add(new T_MAE_AERODROMO()
                        {
                            XAERODROMO = CShrapEncryption.EncryptString(In_Id_Persona_Juridica.ToString().Trim(), VariablesWeb.AuthKey)
                                + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey)
                                + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey),
                            DESCRIPCION = "SIN AERODROMO"
                        });
                    }


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_AERODROMO o_T_Mae_Aerodromo = new T_MAE_AERODROMO();
                        o_T_Mae_Aerodromo.DESCRIPCION =
                            (Convert.ToInt32(dr["ID_AERODROMO"]) == 0 ? (Convert.ToInt32(dr["ID_HELIPUERTO"]) == 0 ? string.Empty : "HELIPUERTO: " + dr["DESCRIPCION"].ToString().Trim() + " OACI: " + dr["OACI_HELIPUERTO"].ToString().Trim()) : "AERODROMO: " + dr["DESCRIPCION"].ToString().Trim() + " OACI: " + dr["OACI"].ToString().Trim())
                            + " - " + dr["DES_CIUDAD"].ToString().Trim()
                            ;

                        o_T_Mae_Aerodromo.XAERODROMO = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HELIPUERTO"].ToString().Trim(), VariablesWeb.AuthKey);

                        l_T_Mae_Aerodromo.Add(o_T_Mae_Aerodromo);
                    }

                    cn.Close();
                    return l_T_Mae_Aerodromo;
                }
            }
        }
        /**/
        public List<T_MAE_AERODROMO> prd_sel_per_aerodromo_helip(int In_Id_Giro, int In_Id_Habilitacion = 0, int In_Id_Persona_Juridica = 0)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_sel_per_aerodromo_helip", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Giro;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Habilitacion;
                    cmd.Parameters.Add("In_Id_PersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Persona_Juridica;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_AERODROMO> l_T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        l_T_Mae_Aerodromo.Add(new T_MAE_AERODROMO()
                        {
                            XAERODROMO = CShrapEncryption.EncryptString(In_Id_Persona_Juridica.ToString().Trim(), VariablesWeb.AuthKey)
                                + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey)
                                + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey),
                            DESCRIPCION = "SIN AERODROMO"
                        });
                    }


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_AERODROMO o_T_Mae_Aerodromo = new T_MAE_AERODROMO();
                        o_T_Mae_Aerodromo.DESCRIPCION =
                            (Convert.ToInt32(dr["ID_AERODROMO"]) == 0 ? (Convert.ToInt32(dr["ID_HELIPUERTO"]) == 0 ? string.Empty : "HELIPUERTO: " + dr["DESCRIPCION"].ToString().Trim() + " OACI: " + dr["OACI_HELIPUERTO"].ToString().Trim()) : "AERODROMO: " + dr["DESCRIPCION"].ToString().Trim() + " OACI: " + dr["OACI"].ToString().Trim())
                            + " - " + dr["DES_CIUDAD"].ToString().Trim()
                            ;

                        o_T_Mae_Aerodromo.XAERODROMO = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HELIPUERTO"].ToString().Trim(), VariablesWeb.AuthKey);

                        l_T_Mae_Aerodromo.Add(o_T_Mae_Aerodromo);
                    }

                    cn.Close();
                    return l_T_Mae_Aerodromo;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_aerodromo_helip_Reporte(string In_Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_per_aero_helip_Reporte", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_PersonaJuridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = In_Id_Persona_Juridica;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    l_T_Genm_Persona_Juridica.Add(new T_GENM_PERSONA_JURIDICA()
                    {
                        XPERSONAJURIDICA = "0",
                        RAZON_SOCIAL = "TODOS"
                    });
                    
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(new T_GENM_PERSONA_JURIDICA()
                        {
                            XPERSONAJURIDICA = CShrapEncryption.EncryptString(In_Id_Persona_Juridica.ToString().Trim(), VariablesWeb.AuthKey)
                                + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey)
                                + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey),
                            RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim() + " - "+ "SIN AERODROMO"
                        });
                    }


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim() + " - " +
                            (Convert.ToInt32(dr["ID_AERODROMO"]) == 0 ? (Convert.ToInt32(dr["ID_HELIPUERTO"]) == 0 ? string.Empty : "HELIPUERTO: " + dr["DESCRIPCION"].ToString().Trim() + " OACI: " + dr["OACI_HELIPUERTO"].ToString().Trim()) : "AERODROMO: " + dr["DESCRIPCION"].ToString().Trim() + " OACI: " + dr["OACI"].ToString().Trim())
                            + " - " + dr["DES_CIUDAD"].ToString().Trim()
                            ;

                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA= CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HELIPUERTO"].ToString().Trim(), VariablesWeb.AuthKey);

                        l_T_Genm_Persona_Juridica.Add(o_T_Genm_Persona_Juridica);
                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_aerodromo(int In_Id_Giro, int In_Id_Habilitacion = 0)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_sel_per_cer_giro_aerodromo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Giro;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Habilitacion;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_T_Genm_Persona_Juridica.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["NRO_CERTIFICADO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["FECHA_CERTIFICADO"].ToString().Trim(), VariablesWeb.AuthKey);

                        l_T_Genm_Persona_Juridica.Add(o_T_Genm_Persona_Juridica);
                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_aerodromoReporte(int In_Id_Giro, int In_Id_Habilitacion = 0)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_sel_per_cer_giro_aerodromo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Giro;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Habilitacion;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    l_T_Genm_Persona_Juridica.Add(new T_GENM_PERSONA_JURIDICA()
                    {
                        XPERSONAJURIDICA = "0",
                        ID_PERSONA_JURIDICA = 0,
                        RAZON_SOCIAL = "TODOS"
                    });

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_T_Genm_Persona_Juridica.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["NRO_CERTIFICADO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["FECHA_CERTIFICADO"].ToString().Trim(), VariablesWeb.AuthKey);

                        l_T_Genm_Persona_Juridica.Add(o_T_Genm_Persona_Juridica);
                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_aero(int In_Id_Giro, int In_Id_Habilitacion = 0)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_sel_per_cer_giro_aero", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Giro;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Habilitacion;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString() + (
                            (DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim().Equals(string.Empty)) ?
                            (DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim().Equals(string.Empty) ? string.Empty : (" - HELIPUERTO: " + DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim()))
                            : (" - AERODROMO: " + DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim()));
                        o_T_Genm_Persona_Juridica.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["NRO_CERTIFICADO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["FECHA_CERTIFICADO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]).ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(DataUtil.ObjectToIntTryParse(dr["ID_HELIPUERTO"]).ToString().Trim(), VariablesWeb.AuthKey)
                                            ;

                        l_T_Genm_Persona_Juridica.Add(o_T_Genm_Persona_Juridica);
                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_auto_aerodromo(int In_Id_Giro, int In_Id_Habilitacion = 0, int In_Id_Estado_Vigente = 0, int In_Id_TipoAutorizacion = 0)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_sel_per_cer_giro_auto_ae", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Giro;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Habilitacion;
                    cmd.Parameters.Add("In_Id_Estado_Vigente", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Estado_Vigente;
                    cmd.Parameters.Add("In_Id_TipoAutorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_TipoAutorizacion;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_T_Genm_Persona_Juridica.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["NRO_CERTIFICADO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["FECHA_CERTIFICADO"].ToString().Trim(), VariablesWeb.AuthKey);

                        l_T_Genm_Persona_Juridica.Add(o_T_Genm_Persona_Juridica);
                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }

        public string prd_sel_per_cer_giro_auto_aerodromo_string(int In_Id_Giro, int In_Id_Habilitacion = 0, int In_Id_Estado_Vigente = 0, int In_Id_TipoAutorizacion = 0)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_sel_per_cer_giro_auto_ae", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Giro;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Habilitacion;
                    cmd.Parameters.Add("In_Id_Estado_Vigente", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Estado_Vigente;
                    cmd.Parameters.Add("In_Id_TipoAutorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_TipoAutorizacion;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    string Persona_Juridica_String = "";

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        Persona_Juridica_String = Persona_Juridica_String + dr["ID_PERSONA_JURIDICA"].ToString().Trim() + ",";
                    }

                    Persona_Juridica_String = Persona_Juridica_String.TrimEnd(',');
                    cn.Close();
                    return Persona_Juridica_String;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_auto(int In_Id_Giro, int In_Id_Habilitacion = 0, int In_Id_Estado_Vigente = 0, int In_Id_TipoAutorizacion = 0)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_sel_per_cer_giro_auto", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Giro;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Habilitacion;
                    cmd.Parameters.Add("In_Id_Estado_Vigente", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Estado_Vigente;
                    cmd.Parameters.Add("In_Id_TipoAutorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_TipoAutorizacion;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString() +
                                                                (
                            (DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim().Equals(string.Empty)) ?
                            (DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim().Equals(string.Empty) ? string.Empty : (" - HELIPUERTO: " + DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim()))
                            : (" - AERODROMO: " + DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim()));
                        o_T_Genm_Persona_Juridica.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["NRO_CERTIFICADO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["FECHA_CERTIFICADO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]).ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(DataUtil.ObjectToIntTryParse(dr["ID_HELIPUERTO"]).ToString().Trim(), VariablesWeb.AuthKey);

                        l_T_Genm_Persona_Juridica.Add(o_T_Genm_Persona_Juridica);
                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }
        /**/
        public List<T_GEND_PER_JUR_CIUDA_GIRO_AVSE> prd_sel_asoci_per_jur_avsec_na(int In_Id_Ciudad, int In_Id_Giro, int In_Id_Habilitacion = 0, int In_Id_TipoAutorizacion = 0, int In_Id_Estado_Vigente = 0)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_sel_asoci_per_jur_avsec_na", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Ciudad;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Habilitacion;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_PER_JUR_CIUDA_GIRO_AVSE> l_T_Genm_Persona_Juridica = new List<T_GEND_PER_JUR_CIUDA_GIRO_AVSE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_PER_JUR_CIUDA_GIRO_AVSE o_T_Genm_Persona_Juridica = new T_GEND_PER_JUR_CIUDA_GIRO_AVSE();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_T_Genm_Persona_Juridica.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Persona_Juridica.XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Persona_Juridica.XID_CIUDAD = CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Persona_Juridica.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Persona_Juridica.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString()));
                        o_T_Genm_Persona_Juridica.XID_PER_JUR_CIUDA_GIRO_AVSE = CShrapEncryption.EncryptString(dr["ID_PER_JUR_CIUDA_GIRO_AVSE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Persona_Juridica.XID_AERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Persona_Juridica.XID_HELIPUERTO = CShrapEncryption.EncryptString(dr["ID_HELIPUERTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_Genm_Persona_Juridica.Add(o_T_Genm_Persona_Juridica);
                    }

                    return l_T_Genm_Persona_Juridica;
                }
            }
        }
        /**/
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_navega(int In_Id_Giro, int In_Id_Habilitacion = 0)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_sel_per_cer_giro_navega", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim()
                                                                 + " AERODROMO: " + dr["DESCRIPCION_AERODROMO"].ToString().Trim()
                                                                 + " OACI: " + dr["OACI"].ToString().Trim()
                                                                 + " - " + dr["DESCRIPCION_CIUDAD"].ToString().Trim();
                        o_T_Genm_Persona_Juridica.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["NRO_CERTIFICADO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(DateTime.MinValue.ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey);
                        l_T_Genm_Persona_Juridica.Add(o_T_Genm_Persona_Juridica);
                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }
        /**/
        public List<T_GEND_PER_JUR_CIUDA_GIRO_AVSE> prd_sel_asoci_per_jur_avsec_au(int In_Id_Ciudad, int In_Id_Giro, int In_Id_Habilitacion = 0, int In_Id_TipoAutorizacion = 0, int In_Id_Estado_Vigente = 0)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_sel_asoci_per_jur_avsec_au", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Ciudad;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Habilitacion;
                    cmd.Parameters.Add("In_Id_TipoAutorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_TipoAutorizacion;
                    cmd.Parameters.Add("In_Id_Estado_Vigente", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Estado_Vigente;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_PER_JUR_CIUDA_GIRO_AVSE> l_T_Genm_Persona_Juridica = new List<T_GEND_PER_JUR_CIUDA_GIRO_AVSE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_PER_JUR_CIUDA_GIRO_AVSE o_T_Genm_Persona_Juridica = new T_GEND_PER_JUR_CIUDA_GIRO_AVSE();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_T_Genm_Persona_Juridica.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Persona_Juridica.XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Persona_Juridica.XID_CIUDAD = CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Persona_Juridica.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Persona_Juridica.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString()));
                        o_T_Genm_Persona_Juridica.XID_PER_JUR_CIUDA_GIRO_AVSE = CShrapEncryption.EncryptString(dr["ID_PER_JUR_CIUDA_GIRO_AVSE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Persona_Juridica.XID_AERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Persona_Juridica.XID_HELIPUERTO = CShrapEncryption.EncryptString(dr["ID_HELIPUERTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_Genm_Persona_Juridica.Add(o_T_Genm_Persona_Juridica);
                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }
        /**/
        public List<T_GEND_PER_JUR_CIUDA_GIRO_AVSE> prd_sel_asoci_per_jur_avsec(int In_Id_Ciudad, int In_Id_Giro, int In_Id_Habilitacion = 0)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_sel_asoci_per_jur_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Ciudad;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Habilitacion;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_PER_JUR_CIUDA_GIRO_AVSE> l_T_Genm_Persona_Juridica = new List<T_GEND_PER_JUR_CIUDA_GIRO_AVSE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_PER_JUR_CIUDA_GIRO_AVSE o_T_Genm_Persona_Juridica = new T_GEND_PER_JUR_CIUDA_GIRO_AVSE();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_T_Genm_Persona_Juridica.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Persona_Juridica.XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Persona_Juridica.XID_CIUDAD = CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Persona_Juridica.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Persona_Juridica.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString()));
                        o_T_Genm_Persona_Juridica.XID_PER_JUR_CIUDA_GIRO_AVSE = CShrapEncryption.EncryptString(dr["ID_PER_JUR_CIUDA_GIRO_AVSE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Persona_Juridica.XID_AERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Persona_Juridica.XID_HELIPUERTO = CShrapEncryption.EncryptString(dr["ID_HELIPUERTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_Genm_Persona_Juridica.Add(o_T_Genm_Persona_Juridica);
                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }
        /**/
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro(int In_Id_Giro, int In_Id_Habilitacion = 0)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_sel_per_cer_giro", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Giro;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Habilitacion;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_T_Genm_Persona_Juridica.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["NRO_CERTIFICADO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["FECHA_CERTIFICADO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey);
                        l_T_Genm_Persona_Juridica.Add(o_T_Genm_Persona_Juridica);
                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_valid_per_fec_inspec(string In_Id_Inspector, string In_Ano, string In_Id_Mes, string In_Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_valid_per_fec_inspec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Inspector;
                    cmd.Parameters.Add("In_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = In_Ano;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(In_Id_Mes, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(In_Id_Persona_Juridica, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_Genm_Persona_Juridica.Add(o_T_Genm_Persona_Juridica);
                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_auto_ae_i(string In_Id_Giro, string In_Id_Inspector, string In_Ano, string In_Id_Habilitacion, int In_Id_Estado_Vigente, int In_Id_TipoAutorizacion = 0)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_sel_per_cer_giro_auto_ae_i", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(In_Id_Giro, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Inspector;
                    cmd.Parameters.Add("In_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = In_Ano;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(In_Id_Habilitacion, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estado_Vigente", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Estado_Vigente;
                    cmd.Parameters.Add("In_Id_TipoAutorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_TipoAutorizacion;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_T_Genm_Persona_Juridica.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["NRO_CERTIFICADO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(DateTime.MinValue.ToString(), VariablesWeb.AuthKey)
                                            ;

                        l_T_Genm_Persona_Juridica.Add(o_T_Genm_Persona_Juridica);
                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_auto_ins(string In_Id_Giro, string In_Id_Inspector, string In_Ano, string In_Id_Habilitacion, int In_Id_Estado_Vigente, int In_Id_TipoAutorizacion = 0)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_sel_per_cer_giro_auto_ins", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(In_Id_Giro, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Inspector;
                    cmd.Parameters.Add("In_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = In_Ano;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(In_Id_Habilitacion, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estado_Vigente", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Estado_Vigente;
                    cmd.Parameters.Add("In_Id_TipoAutorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_TipoAutorizacion;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString() +
                                                                (
                            (DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim().Equals(string.Empty)) ?
                            (DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim().Equals(string.Empty) ? string.Empty : (" - HELIPUERTO: " + DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim()))
                            : (" - AERODROMO: " + DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim()));
                        o_T_Genm_Persona_Juridica.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["NRO_CERTIFICADO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["FECHA_CERTIFICADO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HELIPUERTO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            ;

                        l_T_Genm_Persona_Juridica.Add(o_T_Genm_Persona_Juridica);
                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }
        /**/
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_aero_ins(string In_Id_Giro, string In_Id_Inspector, string In_Ano, string In_Id_Habilitacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_sel_per_cer_giro_aero_ins", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(In_Id_Giro, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Inspector;
                    cmd.Parameters.Add("In_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = In_Ano;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(In_Id_Habilitacion, VariablesWeb.AuthKey);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_T_Genm_Persona_Juridica.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["NRO_CERTIFICADO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["FECHA_CERTIFICADO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            ;

                        l_T_Genm_Persona_Juridica.Add(o_T_Genm_Persona_Juridica);
                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }
        /**/
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_ae_inspec(string In_Id_Giro, string In_Id_Inspector, string In_Ano, string In_Id_Habilitacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_sel_per_cer_giro_ae_inspec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(In_Id_Giro, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Inspector;
                    cmd.Parameters.Add("In_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = In_Ano;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(In_Id_Habilitacion, VariablesWeb.AuthKey);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString() +
                                                                (
                            (DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim().Equals(string.Empty)) ?
                            (DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim().Equals(string.Empty) ? string.Empty : (" - HELIPUERTO: " + DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim()))
                            : (" - AERODROMO: " + DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim()));
                        o_T_Genm_Persona_Juridica.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["NRO_CERTIFICADO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["FECHA_CERTIFICADO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HELIPUERTO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            ;

                        l_T_Genm_Persona_Juridica.Add(o_T_Genm_Persona_Juridica);
                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }
        /**/
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_nav_insp(string In_Id_Giro, string In_Id_Inspector, string In_Ano, string In_Id_Habilitacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_sel_per_cer_giro_nav_insp", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Inspector;
                    cmd.Parameters.Add("In_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = In_Ano;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim()
                                                                 + " AERODROMO: " + dr["DESCRIPCION_AERODROMO"].ToString().Trim()
                                                                 + " OACI: " + dr["OACI"].ToString().Trim()
                                                                 + " - " + dr["DESCRIPCION_CIUDAD"].ToString().Trim();
                        o_T_Genm_Persona_Juridica.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["NRO_CERTIFICADO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(DateTime.MinValue.ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey);
                        l_T_Genm_Persona_Juridica.Add(o_T_Genm_Persona_Juridica);
                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }
        /**/
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_inspec(string In_Id_Giro, string In_Id_Inspector, string In_Ano, string In_Id_Habilitacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_sel_per_cer_giro_inspec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(In_Id_Giro, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Inspector;
                    cmd.Parameters.Add("In_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = In_Ano;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(In_Id_Habilitacion, VariablesWeb.AuthKey);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_T_Genm_Persona_Juridica.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["NRO_CERTIFICADO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["FECHA_CERTIFICADO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey);
                        l_T_Genm_Persona_Juridica.Add(o_T_Genm_Persona_Juridica);
                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }
        public List<T_GENM_GIRO> prd_select_giro_x_coordinacion(int ID_COORDINACION_TECNICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_select_giro_x_coordinacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> Giros = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_Giro = new T_GENM_GIRO();
                        o_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_Giro.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Giro.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        Giros.Add(o_Giro);
                    }

                    cn.Close();
                    return Giros;
                }
            }
        }

        public List<T_GENM_GIRO> prd_sel_giro_habi_perj(int ID_COORDINACION_TECNICA, string XID_PERSONA_JURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_giro_habi_perj", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Giro_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> Giros = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_Giro = new T_GENM_GIRO();
                        o_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_COORDINACIONTEC_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Giro.DESCRIPCION = dr["DESCRIPCION_GIRO"].ToString();
                        Giros.Add(o_Giro);
                    }

                    cn.Close();
                    return Giros;
                }
            }
        }

        public List<string> prd_sel_giro_habil_coord(int ID_COORDINACION_TECNICA, string XID_PERSONA_JURIDICA, string XID_TIPO_INSPECTOR_DS, string XID_INSPECTOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_giro_habil_coord", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Inspector_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_TIPO_INSPECTOR_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_INSPECTOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Giro_Habili_Coord", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<string> XIDGIRO = new List<string>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_TGENM_GIRO = new T_GENM_GIRO();
                        o_TGENM_GIRO.XGIRO = CShrapEncryption.EncryptString(dr["ID_COORDINACIONTEC_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        XIDGIRO.Add(o_TGENM_GIRO.XGIRO);
                    }

                    cn.Close();
                    return XIDGIRO;
                }
            }
        }

        public List<T_GENM_GIRO> prd_sel_giro_habi_per_j(int ID_COORDINACION_TECNICA, string XID_PERSONA_JURIDICA, string Anio)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_giro_habi_per_j", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Giro_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Anio", OracleDbType.Varchar2, ParameterDirection.Input).Value = Anio;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> Giros = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_Giro = new T_GENM_GIRO();
                        o_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_COORDINACIONTEC_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["NRO_CERTIFICADO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["FECHA_CERTIFICADO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["IPO_IPM"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Giro.DESCRIPCION = dr["DESCRIPCION_GIRO"].ToString();
                        o_Giro.ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]);
                        o_Giro.ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]);
                        Giros.Add(o_Giro);
                    }

                    cn.Close();
                    return Giros;
                }
            }
        }

        public List<T_GENM_GIRO> prd_sel_gir_hab_per_insp(string XID_PERSONA_JURIDICA, int ID_COORDINACION_TECNICA, string ID_INSPECTOR, string ANO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_gir_hab_per_insp", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(ID_INSPECTOR);
                    cmd.Parameters.Add("In_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(ANO);
                    cmd.Parameters.Add("Out_Cur_Giro_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> Giros = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_Giro = new T_GENM_GIRO();
                        o_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_COORDINACIONTEC_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["NRO_CERTIFICADO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["FECHA_CERTIFICADO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["IPO_IPM"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Giro.DESCRIPCION = dr["DESCRIPCION_GIRO"].ToString();
                        Giros.Add(o_Giro);
                    }

                    cn.Close();
                    return Giros;
                }
            }
        }

        public List<T_GENM_GIRO> prd_sel_coor_x_gir_hab_aero(int Id_Coordinacion_Tecnica, int Id_Inspector, List<int> ID_TIPO_AUTORIZACION, string Id_Ano)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_coor_x_gir_hab_aero", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Inspector;
                    cmd.Parameters.Add("In_Id_Tipo_Autorizacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", ID_TIPO_AUTORIZACION);
                    cmd.Parameters.Add("In_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(Id_Ano);                    
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_T_Genm_Giro = new T_GENM_GIRO();
                        o_T_Genm_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_T_Genm_Giro.DESCRIPCION = dr["DESCRIPCION_GIRO"].ToString();
                        o_T_Genm_Giro.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        o_T_Genm_Giro.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey);
                        o_T_Genm_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_COORDINACIONTEC_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_Genm_Giro.Add(o_T_Genm_Giro);
                    }

                    cn.Close();
                    return l_T_Genm_Giro;
                }
            }
        }

        public List<T_MAE_AERODROMO> prd_sel_per_aerodromo_helip_ae( int In_Id_Persona_Juridica, string XID_AERODROMO, string XID_HELIPUERTO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_per_aerodromo_helip_ae", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_HELIPUERTO;
                    cmd.Parameters.Add("In_Id_PersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Persona_Juridica;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_AERODROMO> l_T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        l_T_Mae_Aerodromo.Add(new T_MAE_AERODROMO()
                        {
                            XAERODROMO = CShrapEncryption.EncryptString(In_Id_Persona_Juridica.ToString().Trim(), VariablesWeb.AuthKey)
                                + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey)
                                + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey),
                            DESCRIPCION = "SIN AERODROMO"
                        });
                    }


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_AERODROMO o_T_Mae_Aerodromo = new T_MAE_AERODROMO();
                        o_T_Mae_Aerodromo.DESCRIPCION =
                            (Convert.ToInt32(dr["ID_AERODROMO"]) == 0 ? (Convert.ToInt32(dr["ID_HELIPUERTO"]) == 0 ? string.Empty : "HELIPUERTO: " + dr["DESCRIPCION"].ToString().Trim() + " OACI: " + dr["OACI_HELIPUERTO"].ToString().Trim()) : "AERODROMO: " + dr["DESCRIPCION"].ToString().Trim() + " OACI: " + dr["OACI"].ToString().Trim())
                            + " - " + dr["DES_CIUDAD"].ToString().Trim()
                            ;

                        o_T_Mae_Aerodromo.XAERODROMO = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HELIPUERTO"].ToString().Trim(), VariablesWeb.AuthKey);

                        l_T_Mae_Aerodromo.Add(o_T_Mae_Aerodromo);
                    }

                    cn.Close();
                    return l_T_Mae_Aerodromo;
                }
            }
        }

        public List<T_GENM_GIRO> prd_sel_giro_plan_vigi_cumpl(int In_Id_Plan_Vigilancia, int In_Id_Coordinacion_Tecnica, int Id_Inspector)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_giro_plan_vigi_cumpl", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Plan_Vigilancia;                    
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Inspector;                    
                    cmd.Parameters.Add("Out_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_T_Genm_Giro = new T_GENM_GIRO();
                        o_T_Genm_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_T_Genm_Giro.DESCRIPCION = dr["DESCRIPCION_GIRO"].ToString();
                        o_T_Genm_Giro.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        o_T_Genm_Giro.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey);
                        o_T_Genm_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_COORDINACIONTEC_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_Genm_Giro.Add(o_T_Genm_Giro);
                    }

                    cn.Close();
                    return l_T_Genm_Giro;
                }
            }
        }

        public List<T_GENM_GIRO> prd_sel_giro_plan_vigi_cumpl_Aerodro_Navegac(int In_Id_Plan_Vigilancia, int In_Id_Coordinacion_Tecnica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_sel_giro_plan_vigi_cumpl", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Plan_Vigilancia;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("Out_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_T_Genm_Giro = new T_GENM_GIRO();
                        o_T_Genm_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_T_Genm_Giro.DESCRIPCION = dr["DESCRIPCION_GIRO"].ToString();
                        o_T_Genm_Giro.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        o_T_Genm_Giro.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey);
                        o_T_Genm_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_COORDINACIONTEC_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_Genm_Giro.Add(o_T_Genm_Giro);
                    }

                    cn.Close();
                    return l_T_Genm_Giro;
                }
            }
        }

        public List<T_GENM_GIRO> prd_sel_giro_plan_vigi_cumpl_Aerodro_Navegac_Inspector(int In_Id_Plan_Vigilancia, int In_Id_Coordinacion_Tecnica, int In_Id_Inspector)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_sel_giro_PlanVigCumplInspe", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Plan_Vigilancia;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Inspector;
                    cmd.Parameters.Add("Out_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_T_Genm_Giro = new T_GENM_GIRO();
                        o_T_Genm_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_T_Genm_Giro.DESCRIPCION = dr["DESCRIPCION_GIRO"].ToString();
                        o_T_Genm_Giro.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        o_T_Genm_Giro.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey);
                        o_T_Genm_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_COORDINACIONTEC_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_Genm_Giro.Add(o_T_Genm_Giro);
                    }

                    cn.Close();
                    return l_T_Genm_Giro;
                }
            }
        }

        public List<T_GENM_GIRO> prd_get_Giro_Plan_Vig(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia, string Id_Mes, string Id_Inspector)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_Giro_Plan_Vig", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Inspector;
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_T_Genm_Giro = new T_GENM_GIRO();
                        o_T_Genm_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_T_Genm_Giro.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_T_Genm_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);                                            
                        l_T_Genm_Giro.Add(o_T_Genm_Giro);
                    }

                    cn.Close();
                    return l_T_Genm_Giro;
                }
            }
        }

        public List<T_GENM_GIRO> prd_sel_girhab_per_int(int ID_COORDINACION_TECNICA, string XID_PERSONA_JURIDICA, string Anio)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_girhab_per_int", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Giro_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Anio", OracleDbType.Varchar2, ParameterDirection.Input).Value = Anio;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> Giros = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_Giro = new T_GENM_GIRO();
                        o_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_COORDINACIONTEC_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["NRO_CERTIFICADO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["FECHA_CERTIFICADO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["IPO_IPM"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Giro.DESCRIPCION = dr["DESCRIPCION_GIRO"].ToString();
                        Giros.Add(o_Giro);
                    }

                    cn.Close();
                    return Giros;
                }
            }
        }

        public List<T_GENM_GIRO> prd_sel_girhab_perj_int(int ID_COORDINACION_TECNICA, string XID_PERSONA_JURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_get_girhab_per_int", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Giro_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> Giros = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_Giro = new T_GENM_GIRO();
                        o_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_COORDINACIONTEC_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Giro.DESCRIPCION = dr["DESCRIPCION_GIRO"].ToString();
                        Giros.Add(o_Giro);
                    }

                    cn.Close();
                    return Giros;
                }
            }
        }

        public List<T_GENM_GIRO> prd_sel_gi_ha_pj_ins_int(string XID_PERSONA_JURIDICA, int ID_COORDINACION_TECNICA, string ID_INSPECTOR, string ANO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_gi_ha_pj_ins_int", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(ID_INSPECTOR);
                    cmd.Parameters.Add("In_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(ANO);
                    cmd.Parameters.Add("Out_Cur_Giro_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> Giros = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_Giro = new T_GENM_GIRO();
                        o_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_COORDINACIONTEC_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["NRO_CERTIFICADO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["FECHA_CERTIFICADO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["IPO_IPM"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Giro.DESCRIPCION = dr["DESCRIPCION_GIRO"].ToString();
                        Giros.Add(o_Giro);
                    }

                    cn.Close();
                    return Giros;
                }
            }
        }

        public List<T_GEND_PER_JUR_CIUDA_GIRO_AVSE> prd_sel_pj_avsec_inter(int ID_COORDINACION_TECNICA, int In_Id_Ciudad, int In_Id_Giro, int In_Id_Habilitacion = 0)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_pj_avsec_inter", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Ciudad;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Habilitacion;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_PER_JUR_CIUDA_GIRO_AVSE> l_T_Genm_Persona_Juridica = new List<T_GEND_PER_JUR_CIUDA_GIRO_AVSE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_PER_JUR_CIUDA_GIRO_AVSE o_T_Genm_Persona_Juridica = new T_GEND_PER_JUR_CIUDA_GIRO_AVSE();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_T_Genm_Persona_Juridica.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Persona_Juridica.XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Persona_Juridica.XID_CIUDAD = CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Persona_Juridica.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Persona_Juridica.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString()));
                        o_T_Genm_Persona_Juridica.XID_PER_JUR_CIUDA_GIRO_AVSE = CShrapEncryption.EncryptString(dr["ID_PER_JUR_CIUDA_GIRO_AVSE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Persona_Juridica.XID_AERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Persona_Juridica.XID_HELIPUERTO = CShrapEncryption.EncryptString(dr["ID_HELIPUERTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_Genm_Persona_Juridica.Add(o_T_Genm_Persona_Juridica);
                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }

        public List<T_GENM_GIRO> prd_get_giro_vig_baja(string Id_Plan_Vigilancia, string Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_giro_vig_baja", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Persona_Juridica, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_T_Genm_Giro = new T_GENM_GIRO();
                        o_T_Genm_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_T_Genm_Giro.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_T_Genm_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_Genm_Giro.Add(o_T_Genm_Giro);
                    }

                    cn.Close();
                    return l_T_Genm_Giro;
                }
            }
        }

        public List<T_GENM_GIRO> prd_sel_gir_sus_pv(string Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_gir_sus_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Persona_Juridica.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Giro_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> Giros = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_Giro = new T_GENM_GIRO();
                        o_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);                                       
                        o_Giro.DESCRIPCION = dr["DESCRIPCION_GIRO"].ToString();
                        Giros.Add(o_Giro);
                    }

                    cn.Close();
                    return Giros;
                }
            }
        }

        public List<T_GENM_GIRO> prd_sel_giro_cert()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_CERTIFICACIONES.prd_sel_giro_cert", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> l_T_GENM_GIRO = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    l_T_GENM_GIRO.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = 0,
                                DESCRIPCION = "TODOS"
                            }
                        );

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        l_T_GENM_GIRO.Add(
                            new T_GENM_GIRO()
                            {                                
                                ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]),
                                DESCRIPCION = dr["DESCRIPCION"].ToString().Trim(),
                                XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );                        
                    }

                    cn.Close();
                    return l_T_GENM_GIRO;
                }
            }
        }

        public List<T_GENM_GIRO> prd_get_Giro_PV_Total(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia, string Id_Mes)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_Giro_PV_Total", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_T_Genm_Giro = new T_GENM_GIRO();
                        o_T_Genm_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_T_Genm_Giro.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_T_Genm_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_Genm_Giro.Add(o_T_Genm_Giro);
                    }

                    cn.Close();
                    return l_T_Genm_Giro;
                }
            }
        }

        public List<T_GENM_GIRO> prd_sel_coor_x_gir_hab_aero_insp(int Id_Coordinacion_Tecnica, int Id_Inspector, List<int> ID_TIPO_AUTORIZACION, string Id_Ano)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_coor_x_gir_hab_aero", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Inspector;
                    cmd.Parameters.Add("In_Id_Tipo_Autorizacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", ID_TIPO_AUTORIZACION);
                    cmd.Parameters.Add("In_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(Id_Ano);
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_T_Genm_Giro = new T_GENM_GIRO();
                        o_T_Genm_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_T_Genm_Giro.DESCRIPCION = dr["DESCRIPCION_GIRO"].ToString();
                        o_T_Genm_Giro.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        o_T_Genm_Giro.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey);
                        o_T_Genm_Giro.XGIRO = CShrapEncryption.EncryptString(dr["DESCRIPCION_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_Genm_Giro.Add(o_T_Genm_Giro);
                    }

                    cn.Close();
                    return l_T_Genm_Giro;
                }
            }
        }

        public List<T_GENM_GIRO> prd_get_Giro_PV(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_Giro_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_T_Genm_Giro = new T_GENM_GIRO();
                        o_T_Genm_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_T_Genm_Giro.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_T_Genm_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_Genm_Giro.Add(o_T_Genm_Giro);
                    }

                    cn.Close();
                    return l_T_Genm_Giro;
                }
            }
        }

        public List<T_GENM_GIRO> prd_get_Giro_Avsec_PV(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Ciudad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_ciu_giro_pv_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ciudad;                    
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_T_Genm_Giro = new T_GENM_GIRO();
                        o_T_Genm_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_T_Genm_Giro.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_T_Genm_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_Genm_Giro.Add(o_T_Genm_Giro);
                    }

                    cn.Close();
                    return l_T_Genm_Giro;
                }
            }
        }

        public List<T_GENM_GIRO> prd_get_giro_nav_ds(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_giro_nav_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("Out_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_T_Genm_Giro = new T_GENM_GIRO();
                        o_T_Genm_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_T_Genm_Giro.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_T_Genm_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_Genm_Giro.Add(o_T_Genm_Giro);
                    }

                    cn.Close();
                    return l_T_Genm_Giro;
                }
            }
        }

        public List<T_GENM_GIRO> prd_get_Giro_Planifi_Vig(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia, string Id_Mes)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_Giro_Planifi_Vig", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;                    
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_T_Genm_Giro = new T_GENM_GIRO();
                        o_T_Genm_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_T_Genm_Giro.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_T_Genm_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_Genm_Giro.Add(o_T_Genm_Giro);
                    }

                    cn.Close();
                    return l_T_Genm_Giro;
                }
            }
        }

        public List<T_GENM_GIRO> prd_get_giro_nav_cumpl_pv(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_giro_nav_cumpl_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("Out_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_T_Genm_Giro = new T_GENM_GIRO();
                        o_T_Genm_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_T_Genm_Giro.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_T_Genm_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_Genm_Giro.Add(o_T_Genm_Giro);
                    }

                    cn.Close();
                    return l_T_Genm_Giro;
                }
            }
        }

        public List<T_GENM_GIRO> prd_get_giro_nav_prog_pv(string Id_Plan_Vigilancia, string Id_Mes)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_giro_nav_prog_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("Out_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_T_Genm_Giro = new T_GENM_GIRO();
                        o_T_Genm_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_T_Genm_Giro.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_T_Genm_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_Genm_Giro.Add(o_T_Genm_Giro);
                    }

                    cn.Close();
                    return l_T_Genm_Giro;
                }
            }
        }

        public List<T_GENM_GIRO> prd_Select_Giro_Area(string DESCRIPCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_pagina_giro", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DESCRIPCION.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> Giros = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_Giro = new T_GENM_GIRO();
                        o_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString(), VariablesWeb.AuthKey);
                        o_Giro.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Giro.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        Giros.Add(o_Giro);
                    }

                    cn.Close();
                    return Giros;
                }
            }
        }

        public List<T_GENM_GIRO> prd_rpt_giro_discrepancia(string Id_Plan_Vigilancia, string Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_rpt_giro_discrepancia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Persona_Juridica, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_T_Genm_Giro = new T_GENM_GIRO();
                        o_T_Genm_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_T_Genm_Giro.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_T_Genm_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_Genm_Giro.Add(o_T_Genm_Giro);
                    }

                    cn.Close();
                    return l_T_Genm_Giro;
                }
            }
        }

        public List<T_GENM_GIRO> prd_lista_giro_pj(string Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_lista_giro_pj", cn))
                {

                    string Persona_Juridica = Id_Persona_Juridica.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(Id_Persona_Juridica.ToString().Trim(), VariablesWeb.AuthKey);                    
                    
                    
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(Persona_Juridica);
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_T_Genm_Giro = new T_GENM_GIRO();
                        o_T_Genm_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_T_Genm_Giro.DESCRIPCION = dr["DESC_GIRO"].ToString();
                        o_T_Genm_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_Genm_Giro.Add(o_T_Genm_Giro);
                    }

                    cn.Close();
                    return l_T_Genm_Giro;
                }
            }
        }

        public List<T_GENM_GIRO> prd_lista_giro_pjE(string Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_SelectGiroXEmpresa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_PersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Persona_Juridica, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_T_Genm_Giro = new T_GENM_GIRO();
                        o_T_Genm_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_T_Genm_Giro.DESCRIPCION = dr["DESCRIPCION_GIRO"].ToString();
                        o_T_Genm_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_Genm_Giro.Add(o_T_Genm_Giro);
                    }

                    cn.Close();
                    return l_T_Genm_Giro;
                }
            }
        }

        public List<T_GENM_GIRO> prd_get_giro_ic(string Id_Plan_Vigilancia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_VIGILANCIA_BI.prd_get_giro_ic", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_T_Genm_Giro = new T_GENM_GIRO();
                        o_T_Genm_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_T_Genm_Giro.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_T_Genm_Giro.ABREVIATURA = dr["ABREVIATURA"].ToString();
                        o_T_Genm_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_Genm_Giro.Add(o_T_Genm_Giro);
                    }

                    cn.Close();
                    return l_T_Genm_Giro;
                }
            }
        }

        public List<T_GENM_GIRO> prd_get_giro_ct(string Id_Coordinacion_Tecnica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_VIGILANCIA_BI.prd_get_giro_ct", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_T_Genm_Giro = new T_GENM_GIRO();
                        o_T_Genm_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_T_Genm_Giro.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_T_Genm_Giro.ABREVIATURA = dr["ABREVIATURA"].ToString();
                        o_T_Genm_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_Genm_Giro.Add(o_T_Genm_Giro);
                    }

                    cn.Close();
                    return l_T_Genm_Giro;
                }
            }
        }

        public List<T_GENM_GIRO> prd_giro_avsec(int Id_Coordinacion_Tecnica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_giro_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> l_T_GENM_GIRO = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_T_GENM_GIRO = new T_GENM_GIRO();
                        o_T_GENM_GIRO.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_T_GENM_GIRO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_GENM_GIRO.XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_GENM_GIRO.Add(o_T_GENM_GIRO);
                    }

                    cn.Close();
                    return l_T_GENM_GIRO;
                }
            }
        }

        public List<T_GENM_GIRO> prd_get_giro_masivo(string Id_Plan_Vigilancia, string Id_Mes, int Id_Estado_Planificado, int Id_Estado_Programado)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_giro_masivo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Estado_Planficiado", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Estado_Planificado;
                    cmd.Parameters.Add("In_Id_Estado_Programado", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Estado_Programado;
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_T_Genm_Giro = new T_GENM_GIRO();
                        o_T_Genm_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_T_Genm_Giro.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_T_Genm_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_Genm_Giro.Add(o_T_Genm_Giro);
                    }

                    cn.Close();
                    return l_T_Genm_Giro;
                }
            }
        }

        public List<T_GENM_GIRO> prd_get_giro_aprobado(string Id_Plan_Vigilancia, string Id_Mes, int Id_Estado_Aprobado, int Id_Estado_Programado)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_giro_aprobado", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Estado_Aprobado", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Estado_Aprobado;
                    cmd.Parameters.Add("In_Id_Estado_Programado", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Estado_Programado;
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_T_Genm_Giro = new T_GENM_GIRO();
                        o_T_Genm_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_T_Genm_Giro.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_T_Genm_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_Genm_Giro.Add(o_T_Genm_Giro);
                    }

                    cn.Close();
                    return l_T_Genm_Giro;
                }
            }
        }

        public List<T_MAE_AERODROMO> prd_sel_insp_aero_helip_ae(int Id_Inspector = 0, string Id_Plan_Vigilancia = "", string Id_Persona_Juridica = "")
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_insp_aero_helip_ae", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_PersonaJuridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Inspector;                    
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_AERODROMO> l_T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        l_T_Mae_Aerodromo.Add(new T_MAE_AERODROMO()
                        {
                            XAERODROMO = CShrapEncryption.EncryptString(Id_Persona_Juridica.ToString().Trim(), VariablesWeb.AuthKey)
                                + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey)
                                + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey),
                            DESCRIPCION = "SIN AERODROMO"
                        });
                    }


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_AERODROMO o_T_Mae_Aerodromo = new T_MAE_AERODROMO();
                        o_T_Mae_Aerodromo.DESCRIPCION =
                            (Convert.ToInt32(dr["ID_AERODROMO"]) == 0 ? (Convert.ToInt32(dr["ID_HELIPUERTO"]) == 0 ? string.Empty : "HELIPUERTO: " + dr["DESCRIPCION"].ToString().Trim() + " OACI: " + dr["OACI_HELIPUERTO"].ToString().Trim()) : "AERODROMO: " + dr["DESCRIPCION"].ToString().Trim() + " OACI: " + dr["OACI"].ToString().Trim())
                            + " - " + dr["DES_CIUDAD"].ToString().Trim()
                            ;

                        o_T_Mae_Aerodromo.XAERODROMO = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HELIPUERTO"].ToString().Trim(), VariablesWeb.AuthKey);

                        l_T_Mae_Aerodromo.Add(o_T_Mae_Aerodromo);
                    }

                    cn.Close();
                    return l_T_Mae_Aerodromo;
                }
            }
        }
        public List<T_GENM_GIRO> prd_get_emp_giro_ds(int Id_Inspector, string Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_get_emp_giro_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Inspector;
                    cmd.Parameters.Add("In_Id_PJ", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Persona_Juridica, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_T_Genm_Giro = new T_GENM_GIRO();
                        o_T_Genm_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_T_Genm_Giro.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_T_Genm_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_Genm_Giro.Add(o_T_Genm_Giro);
                    }

                    cn.Close();
                    return l_T_Genm_Giro;
                }
            }
        }

        public List<T_GENM_GIRO> prd_get_giro_ide(int In_Lista_Verificacion, int In_Tipo_Actividad, int In_Tipo_Inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_get_giro_ide", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Lista_Verificacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(In_Lista_Verificacion);
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(In_Tipo_Actividad);
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(In_Tipo_Inspeccion);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_T_Genm_Giro = new T_GENM_GIRO();
                        o_T_Genm_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_T_Genm_Giro.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_T_Genm_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_Genm_Giro.Add(o_T_Genm_Giro);
                    }

                    cn.Close();
                    return l_T_Genm_Giro;
                }
            }
        }

        public List<T_GENM_GIRO> prd_get_coord_x_giro_habil(int ID_COORDINACION_TECNICA, string XID_PERSONA_JURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_get_coord_x_giro_habil", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> Giros = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                                       
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_Giro = new T_GENM_GIRO();
                        o_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                       + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Giro.DESCRIPCION = dr["DESCRIPCION_GIRO"].ToString();
                        Giros.Add(o_Giro);
                    }

                    cn.Close();
                    return Giros;
                }
            }
        }

        public List<T_GENM_GIRO> prd_get_autorizacion_giro(string XID_PERSONA_JURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_get_autorizacion_giro", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cantidad", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> Giros = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    int cantidad = DataUtil.ObjectToIntTryParse(cmd.Parameters[0].Value.ToString());

                    if (cantidad != 0)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            T_GENM_GIRO o_Giro = new T_GENM_GIRO();
                            o_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                           + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);                                            
                            o_Giro.DESCRIPCION = dr["DESCRIPCION"].ToString();
                            Giros.Add(o_Giro);
                        }

                    }


                    cn.Close();
                    return Giros;
                }
            }
        }

        public List<T_MAE_AERODROMO> prd_sel_aerodromo_medico(int In_Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_sel_aerodromo_medico", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = In_Id_Persona_Juridica;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_AERODROMO> l_T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_AERODROMO o_T_Mae_Aerodromo = new T_MAE_AERODROMO();
                        o_T_Mae_Aerodromo.DESCRIPCION =
                            (Convert.ToInt32(dr["ID_AERODROMO"]) == 0 ? (Convert.ToInt32(dr["ID_HELIPUERTO"]) == 0 ? string.Empty : "HELIPUERTO: " + dr["DESCRIPCION"].ToString().Trim() + " OACI: " + dr["OACI_HELIPUERTO"].ToString().Trim()) : "AERODROMO: " + dr["DESCRIPCION"].ToString().Trim() + " OACI: " + dr["OACI"].ToString().Trim())
                            + " - " + dr["DES_CIUDAD"].ToString().Trim()
                            ;

                        o_T_Mae_Aerodromo.XAERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Mae_Aerodromo.ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]);

                        l_T_Mae_Aerodromo.Add(o_T_Mae_Aerodromo);
                    }

                    cn.Close();
                    return l_T_Mae_Aerodromo;
                }
            }
        }

        public List<T_GENM_GIRO> prd_list_coord_x_giro_habil(int ID_COORDINACION_TECNICA, List<int> Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_list_coord_x_giro_habil", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", Id_Persona_Juridica.ToArray());
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> Giros = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_Giro = new T_GENM_GIRO();
                        o_Giro.ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]);
                        o_Giro.ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]);
                        o_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                       + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Giro.DESCRIPCION = dr["DESCRIPCION_GIRO"].ToString();
                        Giros.Add(o_Giro);
                    }

                    cn.Close();
                    return Giros;
                }
            }
        }

        public List<T_GENM_GIRO> prd_lista_autorizacion_giro(List<int> Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_lista_autorizacion_giro", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cantidad", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", Id_Persona_Juridica.ToArray());
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> Giros = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    int cantidad = DataUtil.ObjectToIntTryParse(cmd.Parameters[0].Value.ToString());

                    if (cantidad != 0)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            T_GENM_GIRO o_Giro = new T_GENM_GIRO();
                            o_Giro.ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]);
                            o_Giro.ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]);
                            o_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                           + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Giro.DESCRIPCION = dr["DESCRIPCION"].ToString();
                            Giros.Add(o_Giro);
                        }

                    }


                    cn.Close();
                    return Giros;
                }
            }
        }

        public List<T_MAE_AERODROMO> prd_lista_aerodromo_medico(List<int> Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_lista_aerodromo_medico", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", Id_Persona_Juridica.ToArray());
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_AERODROMO> l_T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        l_T_Mae_Aerodromo.Add(new T_MAE_AERODROMO()
                        {
                            ID_AERODROMO = 0,
                            XAERODROMO = CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey),
                            DESCRIPCION = "SIN AERODROMO"
                        });
                    }

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_AERODROMO o_T_Mae_Aerodromo = new T_MAE_AERODROMO();
                        o_T_Mae_Aerodromo.ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]);
                        o_T_Mae_Aerodromo.DESCRIPCION =
                            (Convert.ToInt32(dr["ID_AERODROMO"]) == 0 ? (Convert.ToInt32(dr["ID_HELIPUERTO"]) == 0 ? string.Empty : "HELIPUERTO: " + dr["DESCRIPCION"].ToString().Trim() + " OACI: " + dr["OACI_HELIPUERTO"].ToString().Trim()) : "AERODROMO: " + dr["DESCRIPCION"].ToString().Trim() + " OACI: " + dr["OACI"].ToString().Trim())
                            + " - " + dr["DES_CIUDAD"].ToString().Trim()
                            ;

                        o_T_Mae_Aerodromo.XAERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);

                        l_T_Mae_Aerodromo.Add(o_T_Mae_Aerodromo);
                    }

                    cn.Close();
                    return l_T_Mae_Aerodromo;
                }
            }
        }

    }
}
