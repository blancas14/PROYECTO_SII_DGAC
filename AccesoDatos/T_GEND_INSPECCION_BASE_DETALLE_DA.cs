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
    public class T_GEND_INSPECCION_BASE_DETALLE_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_GEND_INSPECCION_BASE_DETALLE> prd_sel_pag_inspeccion_base_detalle(string txtinspeccionBase, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_pagina_Ins_Base_Detalle", cn))
                {
                    string CB_INPECCION_BASE = txtinspeccionBase.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtinspeccionBase.ToString().Trim(), VariablesWeb.AuthKey);
                    
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_inspeccion_base", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CB_INPECCION_BASE);
                    cmd.Parameters.Add("Out_Cur_Inspeccion_Base", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_INSPECCION_BASE_DETALLE> l_INSPECCION_BASE_DETALLE = new List<T_GEND_INSPECCION_BASE_DETALLE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_INSPECCION_BASE_DETALLE o_INSPECCION_BASE_DETALLE = new T_GEND_INSPECCION_BASE_DETALLE();
                        o_INSPECCION_BASE_DETALLE.XID_INSPECCION_BASE_DETALLE = CShrapEncryption.EncryptString(dr["ID_INSPECCION_BASE_DETALLE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_INSPECCION_BASE_DETALLE.XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_INSPECCION_BASE_DETALLE.CORDINACION_TECNICA = dr["CORDINACION_TECNICA"].ToString().Trim();
                        o_INSPECCION_BASE_DETALLE.PLAN_ANUAL = dr["PLAN_ANUAL"].ToString().Trim();
                        o_INSPECCION_BASE_DETALLE.PLAN_MENSUAL = dr["PLAN_MENSUAL"].ToString().Trim();
                        o_INSPECCION_BASE_DETALLE.INSPECCION = dr["INSPECCION"].ToString().Trim();
                        o_INSPECCION_BASE_DETALLE.XID_PLAN_VIGI_ANUAL_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGI_ANUAL_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_INSPECCION_BASE_DETALLE.XID_ACTIVIDAD = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_INSPECCION_BASE_DETALLE.XID_INSPECCION = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_INSPECCION_BASE_DETALLE.XID_INSPECCION_BASE = CShrapEncryption.EncryptString(dr["ID_INSPECCION_BASE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_INSPECCION_BASE_DETALLE.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_INSPECCION_BASE_DETALLE.Add(o_INSPECCION_BASE_DETALLE);
                    }

                    cn.Close();
                    return l_INSPECCION_BASE_DETALLE;
                }
            }
        }
    }
}
