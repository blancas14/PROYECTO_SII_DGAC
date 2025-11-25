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
    public class T_GEND_INSP_EMPRESA_IDE_DA : BaseConexion    
    {
        public List<T_GEND_INSP_EMPRESA_IDE> prd_pagina_usuario_ide(string Id_Persona_Natural, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_pagina_usuario_ide", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Persona_Natural.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Trabajador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_INSP_EMPRESA_IDE> l_T_GEND_INSP_EMPRESA_IDE = new List<T_GEND_INSP_EMPRESA_IDE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_INSP_EMPRESA_IDE o_T_GEND_INSP_EMPRESA_IDE = new T_GEND_INSP_EMPRESA_IDE();
                        o_T_GEND_INSP_EMPRESA_IDE.XID_INS_EMPRESA_IDE = CShrapEncryption.EncryptString(dr["ID_INS_EMPRESA_IDE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_INSP_EMPRESA_IDE.XID_USUARIO = CShrapEncryption.EncryptString(dr["ID_USUARIO"].ToString().Trim(), VariablesWeb.AuthKey);
                        //o_T_GEND_INSP_EMPRESA_IDE.FULLNAME_INSPECTOR = dr["FULLNAME_INSPECTOR"].ToString();
                        o_T_GEND_INSP_EMPRESA_IDE.LOGIN = dr["LOGIN"].ToString();
                        o_T_GEND_INSP_EMPRESA_IDE.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_T_GEND_INSP_EMPRESA_IDE.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_T_GEND_INSP_EMPRESA_IDE.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());

                        l_T_GEND_INSP_EMPRESA_IDE.Add(o_T_GEND_INSP_EMPRESA_IDE);
                    }

                    cn.Close();
                    return l_T_GEND_INSP_EMPRESA_IDE;
                }
            }
        }

        public List<T_GEND_INSP_EMPRESA_IDE> prd_detalle_usuario_ide(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_detalle_usuario_ide", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ins_Empresa_Ide", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Trabajador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_INSP_EMPRESA_IDE> l_TGEND_INSP_EMPRESA_IDE = new List<T_GEND_INSP_EMPRESA_IDE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_INSP_EMPRESA_IDE o_T_GEND_INSP_EMPRESA_IDE = new T_GEND_INSP_EMPRESA_IDE();
                        o_T_GEND_INSP_EMPRESA_IDE.XID_INS_EMPRESA_IDE = CShrapEncryption.EncryptString(dr["ID_INS_EMPRESA_IDE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_INSP_EMPRESA_IDE.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_INSP_EMPRESA_IDE.LOGIN = DataUtil.ObjectToStringTryParse(dr["LOGIN"]);
                        o_T_GEND_INSP_EMPRESA_IDE.CONTRASENA = CShrapEncryption.DecryptStrCnn(dr["CONTRASENA"].ToString().Trim());
                        o_T_GEND_INSP_EMPRESA_IDE.ID_CARGO = DataUtil.ObjectToIntTryParse(dr["ID_CARGO"]);
                        o_T_GEND_INSP_EMPRESA_IDE.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_T_GEND_INSP_EMPRESA_IDE.NOMBRE_INSTRUCTOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSTRUCTOR"]);
                        o_T_GEND_INSP_EMPRESA_IDE.CORREO_INSTRUCTOR = DataUtil.ObjectToStringTryParse(dr["CORREO_INSTRUCTOR"]);
                        o_T_GEND_INSP_EMPRESA_IDE.NRO_CORRELATIVO = DataUtil.ObjectToIntTryParse(dr["NRO_CORRELATIVO"]);
                        o_T_GEND_INSP_EMPRESA_IDE.FECHA_CADUCIDAD = DataUtil.ObjectToDateTimeTryParse(dr["FECH_CADUCIDAD"]);                        
                        o_T_GEND_INSP_EMPRESA_IDE.NOMBRE_ARCHIVO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_ARCHIVO"]);
                        o_T_GEND_INSP_EMPRESA_IDE.PERMISOS_IDE = DataUtil.ObjectToStringTryParse(dr["PERMISOS_IDE"]);
                        o_T_GEND_INSP_EMPRESA_IDE.ID_CARGO_IDE = DataUtil.ObjectToIntTryParse(dr["ID_CARGO_IDE"]);
                        l_TGEND_INSP_EMPRESA_IDE.Add(o_T_GEND_INSP_EMPRESA_IDE);
                    }

                    cn.Close();
                    return l_TGEND_INSP_EMPRESA_IDE;

                }
            }
        }

    }
}
