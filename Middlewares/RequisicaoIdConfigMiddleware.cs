namespace Projeto_Final_API_Usuarios.Middlewares;

public class RequisicaoIdConfigMiddleware(RequestDelegate next)
{
    private const string X_REQUEST_ID = "x-request-id";

    // 1. Lê o header da requisição (ou adiciona um novo se não existir)
    public async Task InvokeAsync(HttpContext context)
    {
        if (
            !context.Request.Headers.TryGetValue(X_REQUEST_ID, out var xRequestId)
            || string.IsNullOrWhiteSpace(xRequestId)
        )
        {
            xRequestId = Guid.NewGuid().ToString();
            context.Request.Headers[X_REQUEST_ID] = xRequestId;
            Console.WriteLine(
                $"[REQUEST_ID_MIDDLEWARE] Id: {xRequestId} incluído no header da requisição."
            );
        }

        // 2. Registra o callback para adicionar o valor na resposta antes dela iniciar
        context.Response.OnStarting(() =>
        {
            // Evita erro caso outro middleware já tenha adicionado o mesmo header
            if (!context.Response.Headers.ContainsKey(X_REQUEST_ID))
            {
                context.Response.Headers.Append(X_REQUEST_ID, xRequestId);
            }
            return Task.CompletedTask;
        });

        await next(context);
    }
}
