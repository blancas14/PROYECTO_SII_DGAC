using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public class BEOrdenInspeccion
    {
        [DataMember] 
        public List<T_GENM_FILTRO_BUSQUEDA> T_Genm_Actividad { get; set; }
        public List<T_GENM_FILTRO_BUSQUEDA> T_Genm_Estado { get; set; }
        public List<T_GENM_FILTRO_BUSQUEDA> T_Genm_Inspector { get; set; }
        public List<T_GENM_FILTRO_BUSQUEDA> T_Genm_Compania { get; set; }
        public List<T_GENM_FILTRO_BUSQUEDA> T_Genm_Coordinador_Tecnico { get; set; }
        public List<T_GENM_FILTRO_BUSQUEDA> T_Genm_Tipo_Inspeccion { get; set; }
        public List<T_GENM_FILTRO_BUSQUEDA> T_Genm_Direccion { get; set; }        
        public List<T_GENM_FILTRO_BUSQUEDA> T_Genm_Moneda { get; set; }
        public List<T_GENM_FILTRO_BUSQUEDA> T_Genm_Viatico { get; set; }
        public List<T_GENM_FILTRO_BUSQUEDA> T_Genm_PsjTerrestre { get; set; }
        public List<T_GENM_FILTRO_BUSQUEDA> T_Genm_PsjAereo { get; set; }
        public List<T_GENM_FILTRO_BUSQUEDA> T_Genm_Movilidad { get; set; } 
    }
    

    public partial class T_GENM_FILTRO_BUSQUEDA
    {
        public T_GENM_FILTRO_BUSQUEDA()
        {

        }

        [DataMember]
        public int ID { get; set; }
        [DataMember] 
        public string DESCRIPCION { get; set; } 
    }


}
