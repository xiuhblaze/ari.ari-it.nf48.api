using System;
using System.Runtime.Serialization;

namespace Arysoft.ARI.NF48.Api.Controllers
{
    [Serializable]
    internal class BusinesException : Exception
    {
        public BusinesException()
        {
        }

        public BusinesException(string message) : base(message)
        {
        }

        public BusinesException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected BusinesException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}