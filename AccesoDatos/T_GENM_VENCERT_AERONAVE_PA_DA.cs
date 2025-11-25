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
    public class T_GENM_VENCERT_AERONAVE_PA_DA:BaseConexion
    {
        public List<T_GENM_VENCERT_AERONAVE_PA> prd_sel_pag_Notificacion(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PARQUE_AEREO.Prd__SelectNotif_Venc_Aeronav", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Fec_Notificacion", OracleDbType.Date, ParameterDirection.Input).Value = descripcion==null ? DateTime.Now: Convert.ToDateTime(descripcion.Trim());
                    cmd.Parameters.Add("Out_Cur_Venc_Notif", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_VENCERT_AERONAVE_PA> l_GENM_VENCERT_AERONAVE_PA = new List<T_GENM_VENCERT_AERONAVE_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_VENCERT_AERONAVE_PA o_GENM_VENCERT_AERONAVE_PA = new T_GENM_VENCERT_AERONAVE_PA();
                        o_GENM_VENCERT_AERONAVE_PA.XID_VENCERT_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_VENCERT_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_VENCERT_AERONAVE_PA.RNUM = Convert.ToInt16(dr["RNUM"].ToString().Trim());
                        o_GENM_VENCERT_AERONAVE_PA.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_GENM_VENCERT_AERONAVE_PA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_GENM_VENCERT_AERONAVE_PA.DESC_SERVICIO = dr["DESC_SERVICIO"].ToString().Trim();
                        o_GENM_VENCERT_AERONAVE_PA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_GENM_VENCERT_AERONAVE_PA.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_GENM_VENCERT_AERONAVE_PA.Add(o_GENM_VENCERT_AERONAVE_PA);
                    }

                    cn.Close();
                    return l_GENM_VENCERT_AERONAVE_PA;
                }
            }
        }

        public T_GENM_VENCERT_AERONAVE_PA prd_det_Notificacion(T_GENM_VENCERT_AERONAVE_PA o_GENM_VENCERT_AERONAVE_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PARQUE_AEREO.Prd_det_Notif_Aeronav", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Notif", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_VENCERT_AERONAVE_PA.XID_VENCERT_AERONAVE_PA.ToString().Trim(),VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Venc_Notif", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_VENCERT_AERONAVE_PA obj_TGENM_VENCERT_AERONAVE_PA = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGENM_VENCERT_AERONAVE_PA = new T_GENM_VENCERT_AERONAVE_PA();

                        obj_TGENM_VENCERT_AERONAVE_PA.XID_VENCERT_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_VENCERT_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_VENCERT_AERONAVE_PA.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        obj_TGENM_VENCERT_AERONAVE_PA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        obj_TGENM_VENCERT_AERONAVE_PA.STR_FECHA_CERT_VENC = dr["FECHA_CERT_VENC"].ToString().Trim();
                        obj_TGENM_VENCERT_AERONAVE_PA.STR_APARTIR = dr["FEC_PARTIR"].ToString() + " " + dr["STR_PARTIR"].ToString();
                        obj_TGENM_VENCERT_AERONAVE_PA.STR_AERONAVE = dr["DES_FABRICANTE"].ToString() + " " + dr["DESC_MODELO"].ToString();
                        obj_TGENM_VENCERT_AERONAVE_PA.DESC_SERVICIO = dr["DESC_SERVICIO"].ToString().Trim();
                        obj_TGENM_VENCERT_AERONAVE_PA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TGENM_VENCERT_AERONAVE_PA;
                }
            }
        }


        public List<T_GENM_VENCERT_AERONAVE_PA> prd_sel_Notifif_Vencert(string XID_ANO, string XID_MES)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PARQUE_AEREO.Prd_Select_Notif_VenCert", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_ANO.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_MES.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Venc_Notif", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_VENCERT_AERONAVE_PA> l_GENM_VENCERT_AERONAVE_PA = new List<T_GENM_VENCERT_AERONAVE_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_VENCERT_AERONAVE_PA o_GENM_VENCERT_AERONAVE_PA = new T_GENM_VENCERT_AERONAVE_PA();
                        o_GENM_VENCERT_AERONAVE_PA.XID_VENCERT_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_VENCERT_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_VENCERT_AERONAVE_PA.ID_VENCERT_AERONAVE_PA = Convert.ToInt32(dr["ID_VENCERT_AERONAVE_PA"]);
                        o_GENM_VENCERT_AERONAVE_PA.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_GENM_VENCERT_AERONAVE_PA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_GENM_VENCERT_AERONAVE_PA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_GENM_VENCERT_AERONAVE_PA.FECHA_CERT_VENC = Convert.ToDateTime(dr["FECHA_CERT_VENC"]);

                        o_GENM_VENCERT_AERONAVE_PA.id = o_GENM_VENCERT_AERONAVE_PA.XID_VENCERT_AERONAVE_PA;
                        o_GENM_VENCERT_AERONAVE_PA.title = o_GENM_VENCERT_AERONAVE_PA.MATRICULA + " - " + o_GENM_VENCERT_AERONAVE_PA.RAZON_SOCIAL;
                        o_GENM_VENCERT_AERONAVE_PA.start = o_GENM_VENCERT_AERONAVE_PA.FECHA_CERT_VENC.ToString("yyyy-MM-dd");
                        o_GENM_VENCERT_AERONAVE_PA.end = o_GENM_VENCERT_AERONAVE_PA.FECHA_CERT_VENC.ToString("yyyy-MM-dd");
                        o_GENM_VENCERT_AERONAVE_PA.color = o_GENM_VENCERT_AERONAVE_PA.MATRICULA.Substring(0, 2).ToString().Trim() == "OB" ? "#777" : "#5499C7";
                        o_GENM_VENCERT_AERONAVE_PA.data_toogle = "prueba";
                        l_GENM_VENCERT_AERONAVE_PA.Add(o_GENM_VENCERT_AERONAVE_PA);
                    }

                    cn.Close();
                    return l_GENM_VENCERT_AERONAVE_PA;
                }
            }
        }

        public int prd_VenCert_cont(string XID_ANO, string XID_MES)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PARQUE_AEREO.Prd_Count_Notif_Vencert", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_MES, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Venc_Notif", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    int CANT_VENCIMIENTOS = 0;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        CANT_VENCIMIENTOS = DataUtil.ObjectToIntTryParse(dr["CANT_VENCIMIENTOS"]);
                    }

                    cn.Close();
                    return CANT_VENCIMIENTOS;
                }
            }
        }

        public List<T_GENM_VENCERT_AERONAVE_PA> prd_sel_pag_NotificacionVenCert(string objano, string objmes, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PARQUE_AEREO.Prd_SelectNotif_VencCert", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32( CShrapEncryption.DecryptString(objano.ToString().Trim(),VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objmes.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Venc_Notif", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_VENCERT_AERONAVE_PA> l_GENM_VENCERT_AERONAVE_PA = new List<T_GENM_VENCERT_AERONAVE_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_VENCERT_AERONAVE_PA o_GENM_VENCERT_AERONAVE_PA = new T_GENM_VENCERT_AERONAVE_PA();
                        o_GENM_VENCERT_AERONAVE_PA.XID_VENCERT_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_VENCERT_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_VENCERT_AERONAVE_PA.RNUM = Convert.ToInt16(dr["RNUM"].ToString().Trim());
                        o_GENM_VENCERT_AERONAVE_PA.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_GENM_VENCERT_AERONAVE_PA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_GENM_VENCERT_AERONAVE_PA.DESC_SERVICIO = dr["DESC_SERVICIO"].ToString().Trim();
                        o_GENM_VENCERT_AERONAVE_PA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_GENM_VENCERT_AERONAVE_PA.STR_APARTIR = dr["STR_PARTIR"].ToString().Trim();
                        o_GENM_VENCERT_AERONAVE_PA.DESC_FABRICANTE = dr["DES_FABRICANTE"].ToString() + " - " + dr["DESC_MODELO"].ToString();
                        o_GENM_VENCERT_AERONAVE_PA.TotalVirtual = Convert.ToInt32(cmd.Parameters[5].Value.ToString().Trim());
                        l_GENM_VENCERT_AERONAVE_PA.Add(o_GENM_VENCERT_AERONAVE_PA);
                    }

                    cn.Close();
                    return l_GENM_VENCERT_AERONAVE_PA;
                }
            }
        }


        public List<T_GENM_VENCERT_AERONAVE_PA> prd_Export_VenCert(string Id_Ano, string Id_Mes)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PARQUE_AEREO.Prd_ExportVencCert", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Ano.Trim(),VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Mes.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_VenCert", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_VENCERT_AERONAVE_PA> l_GENM_VENCERT_AERONAVE_PA = new List<T_GENM_VENCERT_AERONAVE_PA>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_VENCERT_AERONAVE_PA obj = new T_GENM_VENCERT_AERONAVE_PA();
                        obj.XID_VENCERT_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_VENCERT_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj.RNUM = Convert.ToInt16(dr["RNUM"].ToString().Trim());
                        obj.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        obj.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        obj.DESC_SERVICIO = dr["DESC_SERVICIO"].ToString().Trim();
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj.STR_APARTIR = dr["STR_PARTIR"].ToString().Trim();
                        obj.DESC_FABRICANTE = dr["DES_FABRICANTE"].ToString();
                        obj.DESC_MODELO = dr["DESC_MODELO"].ToString();
                        obj.STR_FECHA_CERT_VENC = dr["FECHA_CERT_VENC"].ToString();
                        l_GENM_VENCERT_AERONAVE_PA.Add(obj);
                    }

                    cn.Close();
                    return l_GENM_VENCERT_AERONAVE_PA;
                }
            }

        }
    }
}
