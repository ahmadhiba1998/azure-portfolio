using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace _04_serverless_api;

public class AddNote
{
    private readonly ILogger<AddNote> _logger;

    public AddNote(ILogger<AddNote> logger)
    {
        _logger = logger;
    }

    [Function("AddNote")]
    public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequest req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");
        
    var input = await req.ReadFromJsonAsync<NewNote>();
    if(input is null || string.IsNullOrWhiteSpace(input.Text))
        {
            return new BadRequestObjectResult("Please send a note with some text.");
        }
        return new ObjectResult(input) {StatusCode = 201 };
    }
   

}
 public record NewNote(string Text);