namespace AplikacjaMVC.Models;

using System.Text.Json;

public class ResponseModel
{
    public string? Type { set; get; }
    public string? Data { set; get; }

    public string ToJson()
    {
        return JsonSerializer.Serialize(this);
    }
}