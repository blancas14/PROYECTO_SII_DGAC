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
    public class T_GEND_TRIPULANTE_INSPECCION_DA : BaseConexion
    {
        public List<T_GEND_TRIPULANTE_INSPECCION> prd_lista_inspeccion_personal(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_lista_inspeccion_personal", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspeccion_Lista", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_TRIPULANTE_INSPECCION> l_Tripulante_Insp = new List<T_GEND_TRIPULANTE_INSPECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_TRIPULANTE_INSPECCION o_Tripulante = new T_GEND_TRIPULANTE_INSPECCION();
                        o_Tripulante.XID_TRIPULANTE_INSPECCION = CShrapEncryption.EncryptString(dr["ID_TRIPULANTE_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Tripulante.XID_INSPECCION_LISTA_DSA = CShrapEncryption.EncryptString(dr["ID_INSPECCION_LISTA_DSA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Tripulante.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(dr["ID_PERSONAL_AERONAUTICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Tripulante.XID_LICENCIA = CShrapEncryption.EncryptString(dr["ID_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Tripulante.NOMBRES_TRIP = DataUtil.ObjectToStringTryParse(dr["NOMBRES_TRIP"]);
                        o_Tripulante.APELLIDO_PATERNO_TRIP = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO_TRIP"]);
                        o_Tripulante.APELLIDO_MATERNO_TRIP = DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO_TRIP"]);
                        o_Tripulante.XID_NACIONALIDAD = CShrapEncryption.EncryptString(dr["ID_NACIONALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Tripulante.DESC_NACIONALIDAD = DataUtil.ObjectToStringTryParse(dr["DESC_NACIONALIDAD"]);
                        o_Tripulante.XID_TIPO_FUNCION = CShrapEncryption.EncryptString(dr["ID_TIPO_FUNCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Tripulante.DESC_TIPO_FUNCION = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_FUNCION"]);
                        o_Tripulante.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Tripulante.DESC_TIPO_LICENCIA = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_LICENCIA"]);
                        o_Tripulante.NRO_LICENCIA = DataUtil.ObjectToStringTryParse(dr["NRO_LICENCIA"]);
                        o_Tripulante.XFECHA_APTO_MEDICO = DataUtil.DateToStrDMY(dr["FECHA_APTO_MEDICO"]);
                        o_Tripulante.FLG_VENCIDO_TRIPULANTE = DataUtil.ObjectToStringTryParse(dr["FLG_VENCIDO_TRIPULANTE"]);
                        l_Tripulante_Insp.Add(o_Tripulante);
                    }

                    cn.Close();
                    return l_Tripulante_Insp;
                }
            }
        }
    }
}
