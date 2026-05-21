namespace HelpDesk.Results.Results;

public sealed class HtmlResult : IResult
{
    private readonly string _html;

    public HtmlResult(string html)
    {
        _html = html ?? throw new ArgumentNullException(nameof(html));
    }

    public async Task ExecuteAsync(HttpContext context)
    {
        context.Response.ContentType = "text/html; charset=utf-8";
        await context.Response.WriteAsync(_html);
    }
}