using GymManagmentSystem.PLL.Common;

namespace GymManagmentSystem.PL.Common;

public record Result(bool Success,string? Error = null, ResultKind Kind = ResultKind.Ok )
{
    public static Result Ok() => new(true);
    public static Result Fail(string Error, ResultKind kind = ResultKind.Conflict) => new(false,Error,kind);
    public static Result NotFound(string Error = "NotFound") => new(false,Error,ResultKind.NotFound);
    public static Result Validation(string Error) => new(false,Error,ResultKind.ValidationError);
}
public record Result<T>(bool Success,T Value, string? Error = null, ResultKind Kind = ResultKind.Ok)
{
    public static Result<T> Ok(T value) => new(true,value);
    public static Result<T> Fail(string Error, ResultKind kind = ResultKind.Conflict) => new(false,default! ,Error, kind);
    public static Result<T> NotFound(string Error = "NotFound") => new(false, default!, Error, ResultKind.NotFound);
}
