using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace _04_serverless_api;

public class GetNotes
{
    private readonly ILogger<GetNotes> _logger;

    public GetNotes(ILogger<GetNotes> logger)
    {
        _logger = logger;
    }

    [Function("GetNotes")]
    public IActionResult Run([HttpTrigger(AuthorizationLevel.Function, "get")] HttpRequest req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");
        

    var notes = new List<Note>
    {
        new Note(1, "This is note 1"),
        new Note(2, "This is note 2")
    };
    
        return new OkObjectResult(notes);
    }

}
    public record Note(int Id, string Name);