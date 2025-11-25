using AccesoDatos.Base;
using Entidades;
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
    public class T_GENM_PERMISO_AMBITO_AUT_DA : BaseConexion
    {
        //PAGINA TIPO DE PERMISO AMBITO
        public List<T_GENM_PERMISO_AMBITO_AUT> PRD_PAG_TIPO_PERMISO_AMBITO(string XID_TIPO_AMBITO, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_PAG_TIPO_PERMISO_AMBITO",cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ambito", OracleDbType.Int32,ParameterDirection.Input).Value=XID_TIPO_AMBITO.Trim().Length==0 ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_TIPO_AMBITO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_PermisoAmbito", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERMISO_AMBITO_AUT> l_GENM_PERMISO_AMBITO_AUT = new List<T_GENM_PERMISO_AMBITO_AUT>();
                    T_GENM_PERMISO_AMBITO_AUT obj_PermisoAmbito = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_PermisoAmbito = new T_GENM_PERMISO_AMBITO_AUT();
                        obj_PermisoAmbito.XID_PERMISO_AMBITO_AUT = CShrapEncryption.EncryptString(dr["ID_PERMISO_AMBITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_PermisoAmbito.DESC_AMBITO = dr["DESC_AMBITO"].ToString().Trim();
                        obj_PermisoAmbito.DESC_TIPO_AUTORIZACION = dr["DESC_AUTORIZACION"].ToString().Trim();
                        obj_PermisoAmbito.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_GENM_PERMISO_AMBITO_AUT.Add(obj_PermisoAmbito);
                    }

                    cn.Close();

                    return l_GENM_PERMISO_AMBITO_AUT;
                }
            }
        }

        //PAGINA TIPO DE AMBITO
        public List<T_MAE_PV_TIPO_AMBITO> PRD_LISTA_AMBITO_AUT(string DESCRIPCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_LISTA_AMBITO_AUT", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("IN_DESCRIPCION", OracleDbType.Varchar2, ParameterDirection.Input).Value = DESCRIPCION.Trim().ToUpper();
                    cmd.Parameters.Add("OUT_CUR_AMBITO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_PV_TIPO_AMBITO> l_MAE_TIPO_AMBITO_AUT = new List<T_MAE_PV_TIPO_AMBITO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_PV_TIPO_AMBITO o_T_MAE_TIPO_AMBITO_AUT = new T_MAE_PV_TIPO_AMBITO();
                        o_T_MAE_TIPO_AMBITO_AUT.XID_PV_TIPO_AMBITO = CShrapEncryption.EncryptString(dr["ID_TIPO_AMBITO"].ToString(), VariablesWeb.AuthKey);
                        o_T_MAE_TIPO_AMBITO_AUT.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_TIPO_AMBITO_AUT.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        l_MAE_TIPO_AMBITO_AUT.Add(o_T_MAE_TIPO_AMBITO_AUT);
                    }

                    cn.Close();
                    return l_MAE_TIPO_AMBITO_AUT;
                }
            }
        }

    }
}
