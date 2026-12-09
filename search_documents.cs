using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Extensions.Mcp;
using Microsoft.Extensions.Logging;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Xenhey.BPM.Core.Net8;
using Xenhey.BPM.Core.Net8.Implementation;

namespace AzureServiceBusToSQL
{

    public class Search_Documents
    {

        private readonly ILogger _logger;

        public Search_Documents(ILogger<Search_Documents> logger)
        {
            _logger = logger;
        }

        private HttpRequest _req;
        private NameValueCollection nvc = new NameValueCollection();
        [Function(nameof(Documents))]
        public string Documents([McpToolTrigger("message","Accept a natural-language question for document retrieval.")]
        ToolInvocationContext context,

            [McpToolProperty(
            "message",
            "The user's natural-language question.",
            true)]
        string message)
        {
            _req = req;

            _logger.LogInformation("C# HTTP trigger function processed a request.");
            string requestBody = new StreamReader(_req.Body).ReadToEndAsync().GetAwaiter().GetResult();
            _req.Headers.ToList().ForEach(item => { nvc.Add(item.Key, item.Value.FirstOrDefault()); });
            var results = orchrestatorService.Run(requestBody);
            return results;
        }
       private IOrchestrationService orchrestatorService
        {
            get
            {
                return new RemoteOrchrestratorService(nvc);
            }
        }

    }
}
