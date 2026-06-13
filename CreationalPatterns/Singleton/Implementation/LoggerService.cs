using System_Design.CreationalPatterns.Singleton.Interface;

namespace System_Design.CreationalPatterns.Singleton.Implementation
{
    public class LoggerService : ISingletonService
    {
        private readonly Guid _requestId;

        public LoggerService()
        {
            _requestId = Guid.NewGuid();
        }

        public Guid GetRequestId()
        {
            return _requestId;
        }
    }
}
