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
    public class T_GENM_BANDEJA_CIAA_DA : BaseConexion
    {
        public T_GENM_SUCESO_AEREO prd_get_suceso_aereo(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANDEJA_CIAA.prd_get_suceso_aereo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Enviado", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Flg_Situacion", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Suceso_Aereo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Index, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Suceso_Aereo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_SUCESO_AEREO oGenmAeronaveSuceso = new T_GENM_SUCESO_AEREO();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    oGenmAeronaveSuceso.FLG_ENVIADO = DataUtil.ObjectToIntTryParse(cmd.Parameters[0].Value.ToString().Trim());
                    oGenmAeronaveSuceso.FLG_SITUACION = DataUtil.ObjectToIntTryParse(cmd.Parameters[1].Value.ToString().Trim());

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        
                        oGenmAeronaveSuceso.XID_SUCESO_AEREO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_SUCESO_AEREO"]), VariablesWeb.AuthKey);
                        oGenmAeronaveSuceso.CODIGO_CIAA = DataUtil.ObjectToString(dr["CODIGO_CIAA"]);
                        oGenmAeronaveSuceso.PROPIETARIO_AERONAVE = DataUtil.ObjectToString(dr["PROPIETARIO_AERONAVE"]);
                        oGenmAeronaveSuceso.MATRICULA = DataUtil.ObjectToString(dr["MATRICULA"]);
                        oGenmAeronaveSuceso.FABRICANTE = DataUtil.ObjectToString(dr["FABRICANTE"]);
                        oGenmAeronaveSuceso.MODELO = DataUtil.ObjectToString(dr["MODELO"]);
                        oGenmAeronaveSuceso.FECHA_LOCAL = DataUtil.ObjectToString(dr["FECHA_LOCAL"]);
                        oGenmAeronaveSuceso.UBICACION = DataUtil.ObjectToString(dr["UBICACION"]);
                        oGenmAeronaveSuceso.CLASIFICACION_SUCESO = DataUtil.ObjectToString(dr["CLASIFICACION_SUCESO"]);
                        oGenmAeronaveSuceso.FATALIDADES = DataUtil.ObjectToInt32(dr["FATALIDADES"]);
                        oGenmAeronaveSuceso.ESTADO_SUCESO = DataUtil.ObjectToString(dr["ESTADO_SUCESO"]);
                        oGenmAeronaveSuceso.FASE_VUELO_SUCESO = DataUtil.ObjectToString(dr["FASE_VUELO_SUCESO"]);
                        oGenmAeronaveSuceso.TIPO_OPERACION_SUCESO = DataUtil.ObjectToString(dr["TIPO_OPERACION_SUCESO"]);                                                
                    }

                    cn.Close();

                    return oGenmAeronaveSuceso;
                }
            }
        }

        public List<T_GENM_SUCESO_AEREO> prd_pag_suceso_aereo(int Id_Persona_Juridica, string CODIGO_CIAA, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANDEJA_CIAA.prd_pag_suceso_aereo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Codigo_Ciaa", OracleDbType.Varchar2, ParameterDirection.Input).Value = CODIGO_CIAA;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Suceso_Aereo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_SUCESO_AEREO> lGenmAeronaveSuceso = new List<T_GENM_SUCESO_AEREO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_SUCESO_AEREO oGenmAeronaveSuceso = new T_GENM_SUCESO_AEREO();
                        oGenmAeronaveSuceso.XID_SUCESO_AEREO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_SUCESO_AEREO"]), VariablesWeb.AuthKey);
                        oGenmAeronaveSuceso.CODIGO_CIAA = DataUtil.ObjectToString(dr["CODIGO_CIAA"]);
                        oGenmAeronaveSuceso.PROPIETARIO_AERONAVE = DataUtil.ObjectToString(dr["PROPIETARIO_AERONAVE"]);
                        oGenmAeronaveSuceso.MATRICULA = DataUtil.ObjectToString(dr["MATRICULA"]);
                        oGenmAeronaveSuceso.FABRICANTE = DataUtil.ObjectToString(dr["FABRICANTE"]);
                        oGenmAeronaveSuceso.MODELO = DataUtil.ObjectToString(dr["MODELO"]);
                        oGenmAeronaveSuceso.FECHA_LOCAL = DataUtil.ObjectToString(dr["FECHA_LOCAL"]);
                        oGenmAeronaveSuceso.UBICACION = DataUtil.ObjectToString(dr["UBICACION"]);
                        oGenmAeronaveSuceso.CLASIFICACION_SUCESO = DataUtil.ObjectToString(dr["CLASIFICACION_SUCESO"]);
                        oGenmAeronaveSuceso.FATALIDADES = DataUtil.ObjectToInt32(dr["FATALIDADES"]);
                        oGenmAeronaveSuceso.ESTADO_SUCESO = DataUtil.ObjectToString(dr["ESTADO_SUCESO"]);
                        oGenmAeronaveSuceso.FASE_VUELO_SUCESO = DataUtil.ObjectToString(dr["FASE_VUELO_SUCESO"]);
                        oGenmAeronaveSuceso.TIPO_OPERACION_SUCESO = DataUtil.ObjectToString(dr["TIPO_OPERACION_SUCESO"]);
                        oGenmAeronaveSuceso.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        oGenmAeronaveSuceso.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[0].Value));
                        lGenmAeronaveSuceso.Add(oGenmAeronaveSuceso);
                    }

                    cn.Close();

                    return lGenmAeronaveSuceso;
                }
            }
        }

    }
}
