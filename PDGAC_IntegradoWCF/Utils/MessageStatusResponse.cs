using System.Runtime.Serialization;

namespace PDGAC_IntegradoWCF.Utils
{
    [DataContract]
    public class MessageStatusResponse
    {
        public MessageStatusResponse(string message, string code = "")
        {
            Message = message;
            Code = code;
        }

        [DataMember]
        public string Code { get; }
        [DataMember]
        public string Message { get; }
    }
}