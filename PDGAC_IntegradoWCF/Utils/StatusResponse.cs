using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace PDGAC_IntegradoWCF.Utils
{
    [DataContract]
    [Serializable]
    public class StatusResponse<T> : StatusResponse
    {
        public StatusResponse()
        {
        }
        public StatusResponse(string message, string code = null)
        {
            Message = message;
            Code = code;
        }

        [DataMember]
        public T Data { get; set; }
    }

    [DataContract]
    [Serializable]
    public class StatusResponse
    {
        public StatusResponse()
        {
        }

        public StatusResponse(string message, string code = "")
        {
            Message = message;
            Code = code;
        }

        [DataMember]
        public bool Success { get; set; }

        [DataMember]
        public string Code { get; set; }

        [DataMember]
        public string Message { get; set; }

        [DataMember]
        public List<string> Validations { get; set; }
    }
}