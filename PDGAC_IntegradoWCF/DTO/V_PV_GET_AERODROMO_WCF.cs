using PDGAC_IntegradoWCF.Filters;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace PDGAC_IntegradoWCF.DTO
{
	[DataContract]
	public class V_PV_GET_AERODROMO_WCF
	{
		[DataMember]
		[Required(ErrorMessage = "El campo Tipo de Búsqueda es obligatorio.")]
		[EncryptedString(ErrorMessage = "El campo Tipo de Búsqueda es inválido.")]
		public string TIPO_BUSQUEDA { get; set; }
	}
}
