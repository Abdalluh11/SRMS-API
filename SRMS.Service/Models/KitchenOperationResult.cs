namespace SRMS.Service.Models;

public sealed record KitchenOperationResult(string Code, string Message)
{
    public bool Succeeded => Code == "Success";
}
