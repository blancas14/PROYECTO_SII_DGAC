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
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_FDP_DA : BaseConexion
    {
        public List<T_GENM_FDP> prd_sel_pag_fdp(int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FDP.prd_sel_pag_fdp", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_FDP> l_T_GENM_FDP = new List<T_GENM_FDP>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_FDP o_T_GENM_FDP = new T_GENM_FDP();
                        o_T_GENM_FDP.XID_FDP = CShrapEncryption.EncryptString(dr["ID_FDP"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_FDP.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_GENM_FDP.ARCHIVO = dr["ARCHIVO"].ToString().Trim();
                        o_T_GENM_FDP.XFECHA = dr["FECHA"].ToString().Trim();
                        o_T_GENM_FDP.XHORA = dr["HORA"].ToString().Trim();
                        o_T_GENM_FDP.TotalVirtual = Convert.ToInt32(cmd.Parameters[0].Value.ToString().Trim());
                        l_T_GENM_FDP.Add(o_T_GENM_FDP);
                    }

                    cn.Close();
                    return l_T_GENM_FDP;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_fdp(T_GENM_FDP o_FDP, XElement xDatosFdp)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FDP.prd_inserta_fdp", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_FDP.ARCHIVO;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_FDP.DESCRIPCION;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_FDP.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_FDP.FEC_REG;
                    cmd.Parameters.Add("In_Xml_Datos_FDP", OracleDbType.XmlType, ParameterDirection.Input).Value = xDatosFdp.ToString();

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

        public List<T_GENM_DATOS_FDP> prd_lista_datos_fdp(string Id_Fdp, string Descripcion, string Flg_Conforme, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FDP.prd_lista_datos_fdp", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Fdp", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Fdp.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Codigo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Descripcion).ToUpper();
                    cmd.Parameters.Add("In_Flg_Conforme", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Flg_Conforme);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Detalle", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Salida", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DATOS_FDP> l_Datos = new List<T_GENM_DATOS_FDP>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DATOS_FDP o_Datos = new T_GENM_DATOS_FDP();
                        o_Datos.ID_DATOS_FDP = DataUtil.ObjectToIntTryParse(dr["ID_DATOS_FDP"]);
                        o_Datos.ASSUME = DataUtil.ObjectToStringTryParse(dr["ASSUME"]);
                        o_Datos.FECHA_ASSUME = DataUtil.ObjectToStringTryParse(dr["FECHA_ASSUME"]);
                        o_Datos.HORA_ASSUME = DataUtil.ObjectToStringTryParse(dr["HORA_ASSUME"]);
                        o_Datos.RECIEVED = DataUtil.ObjectToStringTryParse(dr["RECIEVED"]);
                        o_Datos.FECHA_RECEIVED = DataUtil.ObjectToStringTryParse(dr["FECHA_RECEIVED"]);
                        o_Datos.HORA_RECEIVED = DataUtil.ObjectToStringTryParse(dr["HORA_RECEIVED"]);
                        o_Datos.SECTOR = DataUtil.ObjectToStringTryParse(dr["SECTOR"]);
                        o_Datos.CODIGO = DataUtil.ObjectToStringTryParse(dr["CODIGO"]);
                        o_Datos.TotalVirtual = Convert.ToInt32(cmd.Parameters[0].Value.ToString().Trim());
                        l_Datos.Add(o_Datos);

                        o_Datos.l_T_GEND_TRANSFER_FDP = new List<T_GEND_TRANSFER_FDP>();

                        foreach (DataRow dr1 in ds.Tables[1].Rows)
                        {

                            if (o_Datos.ID_DATOS_FDP == DataUtil.ObjectToIntTryParse(dr1["ID_DATOS_FDP"]))
                            {
                                T_GEND_TRANSFER_FDP o_Transfer = new T_GEND_TRANSFER_FDP();
                                o_Transfer.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr1["DESCRIPCION"]);
                                o_Transfer.FECHA = DataUtil.ObjectToStringTryParse(dr1["FECHA"]);
                                o_Transfer.HORA = DataUtil.ObjectToStringTryParse(dr1["HORA"]);
                                o_Datos.l_T_GEND_TRANSFER_FDP.Add(o_Transfer);
                            }
                        }

                        o_Datos.l_T_GEND_FDP_FINAL = new List<T_GEND_FDP_FINAL>();
                        foreach (DataRow dr2 in ds.Tables[2].Rows)
                        {

                            if (o_Datos.ID_DATOS_FDP == DataUtil.ObjectToIntTryParse(dr2["ID_DATOS_FDP"]))
                            {
                                T_GEND_FDP_FINAL o_Transfer = new T_GEND_FDP_FINAL();
                                o_Transfer.SECTOR_TRANSFER = DataUtil.ObjectToStringTryParse(dr2["SECTOR_TRANSFER"]);
                                o_Transfer.FECHA_TRANSFER = DataUtil.ObjectToStringTryParse(dr2["FECHA_TRANSFER"]);
                                o_Transfer.NUMERO_HORA = DataUtil.ObjectToStringTryParse(dr2["NUMERO_HORA"]);
                                o_Datos.l_T_GEND_FDP_FINAL.Add(o_Transfer);
                            }
                        }

                    }
                    
                    

                    cn.Close();
                    return l_Datos;
                }
            }
        }

        public T_GENM_FDP prd_detalle_fdp(int Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FDP.prd_detalle_fdp", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Fdp", OracleDbType.Int32, ParameterDirection.Input).Value = Index;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_FDP o_T_GENM_FDP = new T_GENM_FDP();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {                        
                        o_T_GENM_FDP.XID_FDP = CShrapEncryption.EncryptString(dr["ID_FDP"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_FDP.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_GENM_FDP.ARCHIVO = dr["ARCHIVO"].ToString().Trim();
                        o_T_GENM_FDP.XFECHA = dr["FECHA"].ToString().Trim();
                        o_T_GENM_FDP.XHORA = dr["HORA"].ToString().Trim();                     
                     
                    }

                    cn.Close();
                    return o_T_GENM_FDP;
                }
            }
        }

        public List<T_GENM_FDP> prd_lista_fdp(int Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FDP.prd_detalle_fdp", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Fdp", OracleDbType.Int32, ParameterDirection.Input).Value = Index;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_FDP> l_T_GENM_FDP = new List<T_GENM_FDP>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_FDP o_T_GENM_FDP = new T_GENM_FDP();
                        o_T_GENM_FDP.XID_FDP = CShrapEncryption.EncryptString(dr["ID_FDP"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_FDP.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_GENM_FDP.ARCHIVO = dr["ARCHIVO"].ToString().Trim();
                        o_T_GENM_FDP.XFECHA = dr["FECHA"].ToString().Trim();
                        o_T_GENM_FDP.XHORA = dr["HORA"].ToString().Trim();
                        l_T_GENM_FDP.Add(o_T_GENM_FDP);
                    }

                    cn.Close();
                    return l_T_GENM_FDP;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_fdp_final(T_GENM_DATOS_FDP objT_GENM_DATOS_FDP, XElement xDatosFdp)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FDP.prd_inserta_fdp_final", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Datos_Fdp", OracleDbType.Int32, ParameterDirection.Input).Value = objT_GENM_DATOS_FDP.ID_DATOS_FDP;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objT_GENM_DATOS_FDP.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objT_GENM_DATOS_FDP.FEC_REG;
                    cmd.Parameters.Add("In_Xml_FDP_Final", OracleDbType.XmlType, ParameterDirection.Input).Value = xDatosFdp.ToString();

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

        public Dictionary<string, object> prd_excluir_fdp_final(T_GENM_DATOS_FDP objT_GENM_DATOS_FDP)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FDP.prd_excluir_fdp_final", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Datos_Fdp", OracleDbType.Int32, ParameterDirection.Input).Value = objT_GENM_DATOS_FDP.ID_DATOS_FDP;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objT_GENM_DATOS_FDP.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objT_GENM_DATOS_FDP.FEC_REG;
                    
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

        public List<T_GENM_DATOS_FDP> prd_rpt_fdp(string Id_Fdp)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FDP.prd_rpt_fdp", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Fdp", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Fdp.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DATOS_FDP> l_Datos = new List<T_GENM_DATOS_FDP>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DATOS_FDP o_Datos = new T_GENM_DATOS_FDP();
                        o_Datos.VUELO = DataUtil.ObjectToStringTryParse(dr["VUELO"]);
                        o_Datos.ORIGEN = DataUtil.ObjectToStringTryParse(dr["ORIGEN"]);
                        o_Datos.DESTINO = DataUtil.ObjectToStringTryParse(dr["DESTINO"]);
                        o_Datos.SECTOR = DataUtil.ObjectToStringTryParse(dr["SECTOR_TRANSFER"]);
                        o_Datos.FECHA_TRANSFER = DataUtil.ObjectToStringTryParse(dr["FECHA_TRANSFER"]);
                        o_Datos.HORA_TRANSFER = DataUtil.ObjectToIntTryParse(dr["NUMERO_HORA"]);
                        l_Datos.Add(o_Datos);                        

                    }
                                        
                    cn.Close();
                    return l_Datos;
                }
            }
        }

        public List<T_GENM_DATOS_FDP> prd_lista_corregido_fdp(string Id_Fdp, string Descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FDP.prd_lista_corregido_fdp", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Fdp", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Fdp.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Codigo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Descripcion).ToUpper();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Detalle", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Salida", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DATOS_FDP> l_Datos = new List<T_GENM_DATOS_FDP>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DATOS_FDP o_Datos = new T_GENM_DATOS_FDP();
                        o_Datos.ID_DATOS_FDP = DataUtil.ObjectToIntTryParse(dr["ID_DATOS_FDP"]);
                        o_Datos.ASSUME = DataUtil.ObjectToStringTryParse(dr["ASSUME"]);
                        o_Datos.FECHA_ASSUME = DataUtil.ObjectToStringTryParse(dr["FECHA_ASSUME"]);
                        o_Datos.HORA_ASSUME = DataUtil.ObjectToStringTryParse(dr["HORA_ASSUME"]);
                        o_Datos.RECIEVED = DataUtil.ObjectToStringTryParse(dr["RECIEVED"]);
                        o_Datos.FECHA_RECEIVED = DataUtil.ObjectToStringTryParse(dr["FECHA_RECEIVED"]);
                        o_Datos.HORA_RECEIVED = DataUtil.ObjectToStringTryParse(dr["HORA_RECEIVED"]);
                        o_Datos.SECTOR = DataUtil.ObjectToStringTryParse(dr["SECTOR"]);
                        o_Datos.CODIGO = DataUtil.ObjectToStringTryParse(dr["CODIGO"]);
                        o_Datos.TotalVirtual = Convert.ToInt32(cmd.Parameters[0].Value.ToString().Trim());
                        l_Datos.Add(o_Datos);

                        o_Datos.l_T_GEND_TRANSFER_FDP = new List<T_GEND_TRANSFER_FDP>();

                        foreach (DataRow dr1 in ds.Tables[1].Rows)
                        {

                            if (o_Datos.ID_DATOS_FDP == DataUtil.ObjectToIntTryParse(dr1["ID_DATOS_FDP"]))
                            {
                                T_GEND_TRANSFER_FDP o_Transfer = new T_GEND_TRANSFER_FDP();
                                o_Transfer.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr1["DESCRIPCION"]);
                                o_Transfer.FECHA = DataUtil.ObjectToStringTryParse(dr1["FECHA"]);
                                o_Transfer.HORA = DataUtil.ObjectToStringTryParse(dr1["HORA"]);
                                o_Datos.l_T_GEND_TRANSFER_FDP.Add(o_Transfer);
                            }
                        }

                        //o_Datos.l_T_GEND_FDP_FINAL = new List<T_GEND_FDP_FINAL>();
                        //foreach (DataRow dr2 in ds.Tables[2].Rows)
                        //{

                        //    if (o_Datos.ID_DATOS_FDP == DataUtil.ObjectToIntTryParse(dr2["ID_DATOS_FDP"]))
                        //    {
                        //        T_GEND_FDP_FINAL o_Transfer = new T_GEND_FDP_FINAL();
                        //        o_Transfer.SECTOR_TRANSFER = DataUtil.ObjectToStringTryParse(dr2["SECTOR_TRANSFER"]);
                        //        o_Transfer.FECHA_TRANSFER = DataUtil.ObjectToStringTryParse(dr2["FECHA_TRANSFER"]);
                        //        o_Transfer.NUMERO_HORA = DataUtil.ObjectToStringTryParse(dr2["NUMERO_HORA"]);
                        //        o_Datos.l_T_GEND_FDP_FINAL.Add(o_Transfer);
                        //    }
                        //}

                    }



                    cn.Close();
                    return l_Datos;
                }
            }
        }

    }
}
