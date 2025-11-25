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
    public class T_GEND_PV_FILE_EMISION_PERMISO_DA : BaseConexion
    {
        public Dictionary<string, object> Prd_Insert_File_Emision_Pv(T_GEND_PV_FILE_EMISION_PERMISO o_GEND_PV_FILE_EMISION_PERMISO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PERMISO_VUELO.PRD_INSERT_FILE_EMISION_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("OUT_FLG_RESULT", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pv_Emision_Permis_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GEND_PV_FILE_EMISION_PERMISO.XID_EMISION_PERMIS_VUELO_PV, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Nombre_Referencial", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GEND_PV_FILE_EMISION_PERMISO.NOMBRE_REFERENCIAL);
                    cmd.Parameters.Add("In_Nombre_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GEND_PV_FILE_EMISION_PERMISO.NOMBRE_FILE);
                    cmd.Parameters.Add("In_Ruta_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GEND_PV_FILE_EMISION_PERMISO.RUTA_FILE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GEND_PV_FILE_EMISION_PERMISO.FLG_ESTADO).ToString();                
                    cmd.Parameters.Add("In_Usuario_Reg", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GEND_PV_FILE_EMISION_PERMISO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_GEND_PV_FILE_EMISION_PERMISO.FEC_REG);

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

        public T_GEND_PV_FILE_EMISION_PERMISO Prd_Mselect_File_Emision_Pv(string XID_EMISION_PERMIS_VUELO_PV)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PERMISO_VUELO.PRD_MSELECT_FILE_EMISION_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Pv_Emision_Permis_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(XID_EMISION_PERMIS_VUELO_PV, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_File_Emision_Pv", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_PV_FILE_EMISION_PERMISO o_GEND_FILE_EMISION_PV = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GEND_FILE_EMISION_PV = new T_GEND_PV_FILE_EMISION_PERMISO();
                        o_GEND_FILE_EMISION_PV.XID_PV_FILE_EMISION_PERMISO = CShrapEncryption.EncryptString(dr["ID_PV_FILE_EMISION_PERMISO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_FILE_EMISION_PV.NOMBRE_REFERENCIAL = DataUtil.NullString(dr["NOMBRE_REFERENCIAL"].ToString().Trim());
                        o_GEND_FILE_EMISION_PV.NOMBRE_FILE = DataUtil.NullString(dr["NOMBRE_FILE"].ToString().Trim());
                        o_GEND_FILE_EMISION_PV.RUTA_FILE = DataUtil.NullString(dr["RUTA_FILE"].ToString().Trim());
                    }

                    cn.Close();
                    return o_GEND_FILE_EMISION_PV;
                }
            }
        }

        public Dictionary<string, object> Prd_Remove_File_Emision_Pv(string XID_EMISION_PERMIS_VUELO_PV, int ID_TIPO_FILE) 
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PERMISO_VUELO.PRD_REMOVE_FILE_EMISION_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("OUT_FLG_RESULT", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Emision_Permis_Vuelo_Pv", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(XID_EMISION_PERMIS_VUELO_PV, VariablesWeb.AuthKey));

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

        public T_GEND_FILE_EMISION_PV Prd_Mselect_Transmision_AMHS (string XCONT_PERMISO, int ID_TIPO_FILE)  //ANTIGUO CONTROLADOR Y PACKAGE
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_MSELECT_TRANSMISION_AMHS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Cont_Permiso", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(XCONT_PERMISO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_TipoFile", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(ID_TIPO_FILE);//(1 => AMHS / 2 => CONSTANCIA PV)
                    cmd.Parameters.Add("Out_Cur_Transmision_AMHS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_FILE_EMISION_PV _o_GEND_FILE_EMISION_PV = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        _o_GEND_FILE_EMISION_PV = new T_GEND_FILE_EMISION_PV();
                        _o_GEND_FILE_EMISION_PV.XID_EMISION_PERMIS_VUELO_PV = CShrapEncryption.EncryptString(dr["ID_EMISION_PV"].ToString().Trim(), VariablesWeb.AuthKey);
                        _o_GEND_FILE_EMISION_PV.NOMBRE = DataUtil.NullString(dr["NOM_ARCHIVO"].ToString().Trim());
                        _o_GEND_FILE_EMISION_PV.DESC_FILE = DataUtil.NullString(dr["DESC_FILE"].ToString().Trim());
                    }

                    cn.Close();
                    return _o_GEND_FILE_EMISION_PV;
                }
            }
        }
    }
}
