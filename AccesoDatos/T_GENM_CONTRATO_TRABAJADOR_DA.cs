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
    public class T_GENM_CONTRATO_TRABAJADOR_DA : BaseConexion
    {
        /// <summary>
        /// Listado de Contrato
        /// </summary>
        /// <param name="descripcion"></param>
        /// <param name="NumPag"></param>
        /// <param name="CantRegxPag"></param>
        /// <returns></returns>
        public List<T_GENM_CONTRATO_TRABAJADOR> PRD_SELECT_CONTRATOS(string XID_TRABAJADOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_SELECT_CONTRATOS", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_TRABAJADOR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Trabajador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CONTRATO_TRABAJADOR> l_GENM_CONTRATO_TRABAJADOR = new List<T_GENM_CONTRATO_TRABAJADOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CONTRATO_TRABAJADOR o_T_GENM_CONTRATO_TRABAJADOR = new T_GENM_CONTRATO_TRABAJADOR();
                        o_T_GENM_CONTRATO_TRABAJADOR.XID_CONTRATO_TRABAJADOR = CShrapEncryption.EncryptString(dr["ID_CONTRATO_TRABAJADOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_CONTRATO_TRABAJADOR.XID_HTRABAJADOR = CShrapEncryption.EncryptString(dr["ID_HTRABAJADOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_CONTRATO_TRABAJADOR.XID_TRABAJADOR = CShrapEncryption.EncryptString(dr["ID_TRABAJADOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_CONTRATO_TRABAJADOR.XID_DIRECCION_MTC = CShrapEncryption.EncryptString(dr["ID_DIRECCION_MTC"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_CONTRATO_TRABAJADOR.XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_CONTRATO_TRABAJADOR.XID_TIPO_CONTRATO = CShrapEncryption.EncryptString(dr["ID_TIPO_CONTRATO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_CONTRATO_TRABAJADOR.XID_ANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_CONTRATO_TRABAJADOR.DESC_ANIO = DataUtil.NullString(dr["DESCRIPCION"].ToString().Trim());
                        o_T_GENM_CONTRATO_TRABAJADOR.XID_MES = CShrapEncryption.EncryptString(dr["ID_MES"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_CONTRATO_TRABAJADOR.ID_MES = DataUtil.ObjectToInt32(dr["ID_MES"]);
                        o_T_GENM_CONTRATO_TRABAJADOR.DESC_FECHA_CONTRATO = dr["DESC_FECHA_CONTRATO"].ToString().Trim();
                        o_T_GENM_CONTRATO_TRABAJADOR.CANT_DIAS_VACACION = DataUtil.ObjectToInt32(dr["CANT_DIAS_VACACION"]);

                        l_GENM_CONTRATO_TRABAJADOR.Add(o_T_GENM_CONTRATO_TRABAJADOR);
                    }

                    cn.Close();
                    return l_GENM_CONTRATO_TRABAJADOR;
                }
            }
        }
    }
}
