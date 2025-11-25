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
    public class T_MAE_TIPO_INSPECCION_MEDICO_DA : BaseConexion
    {
        public List<T_MAE_TIPO_INSPECCION_MEDICO> prd_get_tipo_insp_med()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_get_tipo_insp_med", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_INSPECCION_MEDICO> l_MAE_TIPO_PRUEBA_SEGURIDAD = new List<T_MAE_TIPO_INSPECCION_MEDICO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_INSPECCION_MEDICO o_MAE_TIPO_PRUEBA_SEGURIDAD = new T_MAE_TIPO_INSPECCION_MEDICO();
                        o_MAE_TIPO_PRUEBA_SEGURIDAD.ID_TIPO_INSPECCION_MEDICO = Convert.ToInt32(dr["ID_TIPO_INSPECCION_MEDICO"].ToString().Trim());
                        o_MAE_TIPO_PRUEBA_SEGURIDAD.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_MAE_TIPO_PRUEBA_SEGURIDAD.XID_TIPO_INSPECCION_MEDICO = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECCION_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_MAE_TIPO_PRUEBA_SEGURIDAD.Add(o_MAE_TIPO_PRUEBA_SEGURIDAD);
                    }

                    cn.Close();
                    return l_MAE_TIPO_PRUEBA_SEGURIDAD;
                }
            }
        }

        public List<T_MAE_TIPO_INSPECCION_MEDICO> prd_pagina_tipo_insp_med(string DESCRIPCION, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_pagina_tipo_insp_med", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DESCRIPCION.Trim().ToUpper();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_PS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_INSPECCION_MEDICO> Tipos = new List<T_MAE_TIPO_INSPECCION_MEDICO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_INSPECCION_MEDICO o_TipoInspeccion = new T_MAE_TIPO_INSPECCION_MEDICO();
                        o_TipoInspeccion.XID_TIPO_INSPECCION_MEDICO = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECCION_MEDICO"].ToString(), VariablesWeb.AuthKey);
                        o_TipoInspeccion.ID_TIPO_INSPECCION_MEDICO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION_MEDICO"]);
                        o_TipoInspeccion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_TipoInspeccion.COLOR = dr["COLOR"].ToString();
                        o_TipoInspeccion.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_TipoInspeccion.TotalVirtual = Convert.ToInt32(cmd.Parameters[3].Value.ToString().Trim());
                        Tipos.Add(o_TipoInspeccion);
                    }

                    cn.Close();
                    return Tipos;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_tipo_insp_med(T_MAE_TIPO_INSPECCION_MEDICO objTipoInspMedico)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_inserta_tipo_insp_med", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(objTipoInspMedico.DESCRIPCION);
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(objTipoInspMedico.XID_GIRO);
                    cmd.Parameters.Add("In_Color", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(objTipoInspMedico.COLOR);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objTipoInspMedico.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objTipoInspMedico.FEC_REG;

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

        public Dictionary<string, object> prd_update_tipo_insp_med(T_MAE_TIPO_INSPECCION_MEDICO objTipoInspMedico)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_update_tipo_insp_med", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Tipo_Insp_Med", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objTipoInspMedico.XID_TIPO_INSPECCION_MEDICO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(objTipoInspMedico.DESCRIPCION);
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(objTipoInspMedico.XID_GIRO);
                    cmd.Parameters.Add("In_Color", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(objTipoInspMedico.COLOR);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(objTipoInspMedico.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objTipoInspMedico.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objTipoInspMedico.FEC_ACT;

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

        public T_MAE_TIPO_INSPECCION_MEDICO prd_detalle_tipo_insp_med(T_MAE_TIPO_INSPECCION_MEDICO objTipoInspMedico)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_detalle_tipo_insp_med", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Insp_Med", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objTipoInspMedico.XID_TIPO_INSPECCION_MEDICO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Tipo_Prueba", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giro_Prueba", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_TIPO_INSPECCION_MEDICO o_Tipo_Prueba = new T_MAE_TIPO_INSPECCION_MEDICO();


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Tipo_Prueba.XID_TIPO_INSPECCION_MEDICO = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECCION_MEDICO"].ToString(), VariablesWeb.AuthKey);
                        o_Tipo_Prueba.ID_TIPO_INSPECCION_MEDICO = Convert.ToInt32(dr["ID_TIPO_INSPECCION_MEDICO"]);
                        o_Tipo_Prueba.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Tipo_Prueba.COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"]);
                        o_Tipo_Prueba.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));

                    }

                    List<T_GENM_GIRO> l_Giro = new List<T_GENM_GIRO>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_GIRO o_Giro = new T_GENM_GIRO();
                        o_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_Giro.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Giro.Add(o_Giro);
                    }

                    List<int> l_Giro_Prueba = new List<int>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_GIRO o_Giro = new T_GENM_GIRO();
                        o_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        l_Giro_Prueba.Add(o_Giro.ID_GIRO);
                    }

                    o_Tipo_Prueba.l_T_GENM_GIRO = l_Giro;
                    o_Tipo_Prueba.ID_GIROS = l_Giro_Prueba;

                    cn.Close();

                    return o_Tipo_Prueba;
                }
            }
        }

        public List<T_MAE_TIPO_INSPECCION_MEDICO> prd_get_tipo_insp_giro(int Id_Giro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_get_tipo_insp_giro", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_INSPECCION_MEDICO> l_MAE_TIPO_PRUEBA_SEGURIDAD = new List<T_MAE_TIPO_INSPECCION_MEDICO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_INSPECCION_MEDICO o_MAE_TIPO_PRUEBA_SEGURIDAD = new T_MAE_TIPO_INSPECCION_MEDICO();
                        o_MAE_TIPO_PRUEBA_SEGURIDAD.ID_TIPO_INSPECCION_MEDICO = Convert.ToInt32(dr["ID_TIPO_INSPECCION_MEDICO"].ToString().Trim());
                        o_MAE_TIPO_PRUEBA_SEGURIDAD.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_MAE_TIPO_PRUEBA_SEGURIDAD.XID_TIPO_INSPECCION_MEDICO = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECCION_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_MAE_TIPO_PRUEBA_SEGURIDAD.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"].ToString().Trim());
                        l_MAE_TIPO_PRUEBA_SEGURIDAD.Add(o_MAE_TIPO_PRUEBA_SEGURIDAD);
                    }

                    cn.Close();
                    return l_MAE_TIPO_PRUEBA_SEGURIDAD;
                }
            }
        }

        public List<T_MAE_TIPO_INSPECCION_MEDICO> prd_tip_insp_x_planif(string XID_PLAN_MEDICO, int ID_GIRO, int ID_PERSONA_JURIDICA, string XID_ANO, int ID_MES, int ID_HABILITACION = 0, int ID_PERSONA_NATRUAL = 0, int IdAerodromo = 0)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_tip_insp_x_planif", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PLAN_MEDICO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = ID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = IdAerodromo;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = ID_MES;
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PERSONA_NATRUAL;
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_INSPECCION_MEDICO> TiposInsp = new List<T_MAE_TIPO_INSPECCION_MEDICO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_INSPECCION_MEDICO o_TipoInspeccion = new T_MAE_TIPO_INSPECCION_MEDICO();
                        o_TipoInspeccion.ID_TIPO_INSPECCION_MEDICO = Convert.ToInt32(dr["ID_TIPO_INSPECCION_MEDICO"]);
                        o_TipoInspeccion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        TiposInsp.Add(o_TipoInspeccion);
                    }

                    cn.Close();
                    return TiposInsp;
                }
            }
        }

        public List<T_MAE_TIPO_INSPECCION_MEDICO> prd_get_tip_insp_pv(T_GENM_PROGRAMACION_MEDICO o_Programacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_get_tip_insp_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Programacion.XID_PLAN_MEDICO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = o_Programacion.ID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Programacion.ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Programacion.ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Programacion.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Programacion.XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_Programacion.ID_MES;
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = o_Programacion.ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_INSPECCION_MEDICO> TiposInsp = new List<T_MAE_TIPO_INSPECCION_MEDICO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_INSPECCION_MEDICO o_TipoInspeccion = new T_MAE_TIPO_INSPECCION_MEDICO();
                        o_TipoInspeccion.ID_TIPO_INSPECCION_MEDICO = Convert.ToInt32(dr["ID_TIPO_INSPECCION_MEDICO"]);
                        o_TipoInspeccion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_TipoInspeccion.COLOR = dr["COLOR"].ToString();
                        o_TipoInspeccion.T_PROGRAMADO = Convert.ToInt32(dr["PROGRAMADO"]);
                        o_TipoInspeccion.T_PLANIFICADO = Convert.ToInt32(dr["PLANIFICADO"]);
                        o_TipoInspeccion.T_CUMPLIDO = Convert.ToInt32(dr["CUMPLIDO"]);
                        TiposInsp.Add(o_TipoInspeccion);
                    }

                    cn.Close();
                    return TiposInsp;
                }
            }
        }

        public List<T_MAE_TIPO_INSPECCION_MEDICO> prd_get_tipo_insp_medico(int Id_Giro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_get_tipo_insp_medico", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_INSPECCION_MEDICO> Tipos = new List<T_MAE_TIPO_INSPECCION_MEDICO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_INSPECCION_MEDICO o_TipoInspeccion = new T_MAE_TIPO_INSPECCION_MEDICO();
                        o_TipoInspeccion.XID_TIPO_INSPECCION_MEDICO = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECCION_MEDICO"].ToString(), VariablesWeb.AuthKey);
                        o_TipoInspeccion.ID_TIPO_INSPECCION_MEDICO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION_MEDICO"]);
                        o_TipoInspeccion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_TipoInspeccion.COLOR = dr["COLOR"].ToString();
                        Tipos.Add(o_TipoInspeccion);
                    }

                    cn.Close();
                    return Tipos;
                }
            }
        }

    }
}
