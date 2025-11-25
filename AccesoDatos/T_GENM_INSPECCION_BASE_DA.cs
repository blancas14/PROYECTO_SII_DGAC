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
    public class T_GENM_INSPECCION_BASE_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_GENM_INSPECCION_BASE> prd_sel_pag_inspeccion_base(string txtMes, string txtAno, string txtPersonaJuridica, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_pagina_Inspeccion_Base", cn))
                {
                    string CB_MES = txtMes.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtMes.ToString().Trim(), VariablesWeb.AuthKey);
                    string CB_ANO = txtAno.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtAno.ToString().Trim(), VariablesWeb.AuthKey);
                    string PERS_JURID = txtPersonaJuridica.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtPersonaJuridica.ToString().Trim(), VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CB_MES);
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CB_ANO);
                    cmd.Parameters.Add("In_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(PERS_JURID);
                    cmd.Parameters.Add("Out_Cur_Inspeccion_Base", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_INSPECCION_BASE> l_INSPECCION_BASE = new List<T_GENM_INSPECCION_BASE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INSPECCION_BASE o_INSPECCION_BASE = new T_GENM_INSPECCION_BASE();
                        o_INSPECCION_BASE.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_INSPECCION_BASE.XID_INSPECCION_BASE = CShrapEncryption.EncryptString(dr["ID_INSPECCION_BASE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_INSPECCION_BASE.TIPO_INSPECCION = dr["TIPO_INSPECCION"].ToString().Trim();
                        o_INSPECCION_BASE.MES = dr["MES"].ToString().Trim();
                        o_INSPECCION_BASE.TIPO_ACTIVIDAD = dr["TIPO_ACTIVIDAD"].ToString().Trim();
                        o_INSPECCION_BASE.XID_MES = CShrapEncryption.EncryptString(dr["ID_MES"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_INSPECCION_BASE.XID_ANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_INSPECCION_BASE.XID_OFICIO_INSPECCION = dr["ID_OFICIO_INSPECCION"].ToString().Trim();
                        o_INSPECCION_BASE.XFLG_VALIDAR = dr["FLG_VALIDAR"].ToString().Trim();
                        o_INSPECCION_BASE.XLEVANTADO = dr["VALIDA_LEVANTAMIENTO"].ToString().Trim();
                        o_INSPECCION_BASE.XID_TIPO_INSPECCION = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_INSPECCION_BASE.TotalVirtual = Convert.ToInt32(cmd.Parameters[6].Value.ToString().Trim());
                        o_INSPECCION_BASE.DES_ANO = dr["DES_ANO"].ToString().Trim();
                        l_INSPECCION_BASE.Add(o_INSPECCION_BASE);
                    }

                    cn.Close();
                    return l_INSPECCION_BASE;
                }
            }
        }
    }
}
