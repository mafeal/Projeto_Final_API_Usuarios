using System.Diagnostics;
using System.Net;
using Microsoft.AspNetCore.Mvc;
using Projeto_Final_API_Usuarios.Dtos;
using Projeto_Final_API_Usuarios.Filters;
using Projeto_Final_API_Usuarios.Services;

namespace Projeto_Final_API_Usuarios.Endpoints;

public static class UsuariosEndpoints
{
    /* - Criar um README.md e explicar:
            * instruções de execução e a sequência de testes. Se o arquivo .http depender de IDs gerados durante a execução, explique como substituí-los ou utilize variáveis compatíveis com a ferramenta escolhida.
        
        ADICIONAIS:
        - Implementar um banco local SQLite e usar EF Core para persistir os dados.
        - Documentação Swagger.
        - Implementar testes unitários e de integração.
        - Usar FluentValidation para validar os dados de entrada.
    */

    // Classe para agrupar os logs do endpoint de usuários
    public class UsuariosEnpointsLogs { }

    public static RouteGroupBuilder MapUsuarios(this IEndpointRouteBuilder app)
    {
        var usuarios = app.MapGroup("/api/v1/usuarios").AddEndpointFilter<ApiKeyEndpointFilter>();

        usuarios
            .MapGet(
                "/",
                (
                    [FromServices] UsuarioService usuarioService,
                    ILogger<UsuariosEnpointsLogs> logger
                ) => ListarUsuarios(usuarioService, logger)
            )
            .WithName("Listar Usuarios")
            .WithTags("Usuários")
            .WithSummary("Lista todos os usuários")
            .WithDescription("Retorna os usuários cadastrados.")
            .Produces<SaidaUsuarioDto>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status401Unauthorized);

        usuarios
            .MapGet(
                "/{id:guid}",
                (
                    [FromServices] UsuarioService usuarioService,
                    ILogger<UsuariosEnpointsLogs> logger,
                    Guid id
                ) => ConsultaUsuarioPorId(usuarioService, logger, id)
            )
            .WithName("Consultar Usuario por Id")
            .WithTags("Usuários")
            .WithSummary("Consulta um usuário pelo Id")
            .WithDescription("Retorna o usuário correspondente ao Id informado.")
            .Produces<SaidaUsuarioDto>(StatusCodes.Status200OK)
            .Produces<SaidaErroDto>(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status500InternalServerError);

        usuarios
            .MapPost(
                "/",
                (
                    [FromServices] UsuarioService usuarioService,
                    ILogger<UsuariosEnpointsLogs> logger,
                    EntradaUsuarioDto entrada
                ) => CadastrarUsuario(usuarioService, logger, entrada)
            )
            .WithName("Cadastrar Usuario")
            .WithTags("Usuários")
            .WithSummary("Cadastra um novo usuário")
            .WithDescription("Registra um novo usuário no sistema.")
            .Produces<SaidaUsuarioDto>(StatusCodes.Status201Created)
            .Produces<SaidaErroDto>(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces<SaidaErroDto>(StatusCodes.Status409Conflict)
            .Produces(StatusCodes.Status500InternalServerError);

        usuarios
            .MapPut(
                "/{id:guid}",
                (
                    [FromServices] UsuarioService usuarioService,
                    ILogger<UsuariosEnpointsLogs> logger,
                    Guid id,
                    EntradaAlterarUsuarioDto entrada
                ) => AtualizarUsuario(usuarioService, logger, id, entrada)
            )
            .WithName("Atualizar Usuario")
            .WithTags("Usuários")
            .WithSummary("Atualiza um usuário existente")
            .WithDescription("Altera os dados de um usuário existente no sistema.")
            .Produces<SaidaUsuarioDto>(StatusCodes.Status200OK)
            .Produces<SaidaErroDto>(StatusCodes.Status400BadRequest)
            .Produces<SaidaErroDto>(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces<SaidaErroDto>(StatusCodes.Status409Conflict)
            .Produces(StatusCodes.Status500InternalServerError);

        usuarios
            .MapPatch(
                "/{id:guid}/desativacao",
                (
                    [FromServices] UsuarioService usuarioService,
                    [FromServices] ILogger<UsuariosEnpointsLogs> logger,
                    Guid id
                ) => DesativarUsuarioPorId(usuarioService, logger, id)
            )
            .WithName("Desativar Usuario")
            .WithTags("Usuários")
            .WithSummary("Desativa um usuário existente")
            .WithDescription("Desativa um usuário existente no sistema, sem excluí-lo.")
            .Produces<SaidaUsuarioDto>(StatusCodes.Status200OK)
            .Produces<SaidaErroDto>(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status500InternalServerError);

        return usuarios;
    }

    private static object DesativarUsuarioPorId(
        UsuarioService usuarioService,
        ILogger<UsuariosEnpointsLogs> logger,
        Guid id
    )
    {
        logger.LogInformation("[INICIO][DESATIVAR] - Iniciando a desativação de usuário.");
        logger.LogDebug($"[INICIO][DESATIVAR] - Iniciando - desativação de usuário com Id: {id}.");
        var cronometro = Stopwatch.StartNew();
        var response = usuarioService.PatchDesativarUsuarioPorId(id);

        switch (response.Item1)
        {
            case (int)HttpStatusCode.NotFound:
            {
                logger.LogInformation("[ERRO][DESATIVAR] - Usuário não encontrado.");
                logger.LogError($"[ERRO][DESATIVAR] - Usuário com Id: {id} não encontrado.");
                cronometro.Stop();
                response.Item2.TempoDaResposta = cronometro.ElapsedMilliseconds.ToString() + " ms";
                return Results.NotFound(response.Item2);
            }
            case (int)HttpStatusCode.OK:
            {
                logger.LogInformation("[FIM][DESATIVAR] - Finalizando a desativação de usuário.");
                logger.LogDebug(
                    $"[FIM][DESATIVAR] - Finalizando - desativação de usuário com Id: {id} com sucesso."
                );
                cronometro.Stop();
                response.Item2.TempoDaResposta = cronometro.ElapsedMilliseconds.ToString();
                return Results.Ok(response.Item2);
            }
            default:
            {
                logger.LogInformation(
                    "[ERRO][DESATIVAR] - Erro não esperado ao desativar usuário."
                );
                logger.LogError(
                    $"[ERRO][DESATIVAR] - Erro não esperado ao desativar usuário com Id: {id}."
                );
                cronometro.Stop();
                response.Item2.TempoDaResposta = cronometro.ElapsedMilliseconds.ToString() + " ms";

                return Results.InternalServerError();
            }
        }
    }

    private static object AtualizarUsuario(
        UsuarioService usuarioService,
        ILogger<UsuariosEnpointsLogs> logger,
        Guid id,
        EntradaAlterarUsuarioDto entrada
    )
    {
        logger.LogInformation("[INICIO][ATUALIZAR] - Iniciando a atualização de usuários.");
        logger.LogDebug($"[INICIO][ATUALIZAR] - Iniciando - atualização de usuário com Id: {id}.");
        var cronometro = Stopwatch.StartNew();
        var response = usuarioService.PutAlterarUsuarioPorId(id, entrada);

        switch (response.Item1)
        {
            case (int)HttpStatusCode.BadRequest:
            {
                logger.LogInformation("[ERRO][ATUALIZAR] - Erro na atualização de usuários.");
                logger.LogError(
                    $"[ERRO][ATUALIZAR] - Erro na atualização de usuários com Id: {id} | Dados inválidos."
                );
                cronometro.Stop();
                response.Item2.TempoDaResposta = cronometro.ElapsedMilliseconds.ToString() + " ms";
                return Results.BadRequest(response.Item2);
            }
            case (int)HttpStatusCode.NotFound:
            {
                logger.LogInformation("[ERRO][ATUALIZAR] - Usuário não encontrado.");
                logger.LogError($"[ERRO][ATUALIZAR] - Usuário com Id: {id} não encontrado.");
                cronometro.Stop();
                response.Item2.TempoDaResposta = cronometro.ElapsedMilliseconds.ToString() + " ms";
                return Results.NotFound(response.Item2);
            }
            case (int)HttpStatusCode.Conflict:
            {
                logger.LogInformation("[ERRO][ATUALIZAR] - Erro ao atualizar usuário - Conflito.");
                logger.LogError(
                    $"[ERRO][ATUALIZAR] - Erro ao atualizar usuário com Id: {id} | Conflito."
                );
                cronometro.Stop();
                response.Item2.TempoDaResposta = cronometro.ElapsedMilliseconds.ToString() + " ms";
                return Results.Conflict(response.Item2);
            }
            case (int)HttpStatusCode.OK:
            {
                logger.LogInformation("[FIM][ATUALIZAR] - Finalizando a atualização de usuário.");
                logger.LogDebug(
                    $"[FIM][ATUALIZAR] - Finalizando - atualização de usuário com Id: {id} com sucesso."
                );
                cronometro.Stop();
                response.Item2.TempoDaResposta = cronometro.ElapsedMilliseconds.ToString();
                return Results.Ok(response.Item2);
            }
            default:
            {
                logger.LogInformation("[ERRO][ATUALIZAR] - Erro inesperado ao atualizar usuário.");
                logger.LogError(
                    $"[ERRO][ATUALIZAR] - Erro inesperado ao atualizar usuário com Id: {id} | Erro desconhecido."
                );
                cronometro.Stop();
                response.Item2.TempoDaResposta = cronometro.ElapsedMilliseconds.ToString() + " ms";
                return Results.InternalServerError();
            }
        }
    }

    private static object CadastrarUsuario(
        UsuarioService usuarioService,
        ILogger<UsuariosEnpointsLogs> logger,
        EntradaUsuarioDto entrada
    )
    {
        logger.LogInformation("[INICIO][CADASTRAR] - Iniciando o cadastro de usuários.");

        var cronometro = Stopwatch.StartNew();
        var response = usuarioService.PostUsuario(entrada);

        switch (response.Item1)
        {
            case (int)HttpStatusCode.BadRequest:
            {
                logger.LogInformation("[ERRO][CADASTRAR] - Erro ao cadastrar usuario.");
                cronometro.Stop();
                response.Item2.TempoDaResposta = cronometro.ElapsedMilliseconds.ToString() + " ms";
                return Results.BadRequest(response.Item2);
            }
            case (int)HttpStatusCode.Conflict:
            {
                logger.LogInformation("[ERRO][CADASTRAR] - Erro ao cadastrar usuario.");
                cronometro.Stop();
                response.Item2.TempoDaResposta = cronometro.ElapsedMilliseconds.ToString() + " ms";
                return Results.Conflict(response.Item2);
            }
            case (int)HttpStatusCode.OK:
            {
                logger.LogInformation("[FIM][CADASTRAR] - Finalizando o cadastro de usuários.");
                cronometro.Stop();
                response.Item2.TempoDaResposta = cronometro.ElapsedMilliseconds.ToString() + " ms";
                return Results.Created("/", response.Item2);
            }
            default:
            {
                logger.LogInformation("[ERRO][CADASTRAR] - Erro ao cadastrar usuario.");
                cronometro.Stop();
                response.Item2.TempoDaResposta = cronometro.ElapsedMilliseconds.ToString() + " ms";
                return Results.InternalServerError();
            }
        }
    }

    private static object ListarUsuarios(
        UsuarioService usuarioService,
        ILogger<UsuariosEnpointsLogs> logger
    )
    {
        logger.LogInformation("[INICIO][LISTAR] - Iniciando a listagem de usuários.");
        var cronometro = Stopwatch.StartNew();
        var response = usuarioService.GetUsuarios();

        switch (response.Item1)
        {
            case (int)HttpStatusCode.NoContent:
            {
                logger.LogInformation("[FIM][LISTAR] - Finalizando a listagem sem conteúdo.");
                return Results.NoContent();
            }
            case (int)HttpStatusCode.OK:
            {
                logger.LogInformation("[FIM][LISTAR] - Finalizando a listagem de usuários.");
                cronometro.Stop();
                response.Item2.TempoDaResposta = cronometro.ElapsedMilliseconds.ToString() + " ms";
                return Results.Ok(response.Item2);
            }
            default:
                logger.LogInformation("[ERRO][LISTAR] - Erro ao listar usuários.");
                cronometro.Stop();
                response.Item2.TempoDaResposta = cronometro.ElapsedMilliseconds.ToString() + " ms";
                return Results.InternalServerError();
        }
    }

    private static object ConsultaUsuarioPorId(
        UsuarioService usuarioService,
        ILogger<UsuariosEnpointsLogs> logger,
        Guid id
    )
    {
        logger.LogInformation("[INICIO][CONSULTAR] - Iniciando a consulta de usuário.");
        logger.LogDebug($"[INICIO][CONSULTAR] - Iniciando - consulta de usuário com Id: {id}.");
        var cronometro = Stopwatch.StartNew();
        var response = usuarioService.GetUsuarioPorId(id);

        switch (response.Item1)
        {
            case (int)HttpStatusCode.NotFound:
            {
                logger.LogInformation("[ERRO][CONSULTAR] - Usuário não encontrado.");
                logger.LogError($"[ERRO][CONSULTAR] - Usuário com Id: {id} não encontrado.");
                cronometro.Stop();
                response.Item2.TempoDaResposta = cronometro.ElapsedMilliseconds.ToString() + " ms";
                return Results.NotFound(response.Item2);
            }
            case (int)HttpStatusCode.OK:
            {
                logger.LogInformation("[FIM][CONSULTAR] - Finalizando a consulta de usuário.");
                logger.LogDebug(
                    $"[FIM][CONSULTAR] - Finalizando - consulta de usuário com Id: {id} com sucesso."
                );
                cronometro.Stop();
                response.Item2.TempoDaResposta = cronometro.ElapsedMilliseconds.ToString();
                return Results.Ok(response.Item2);
            }
            default:
            {
                logger.LogInformation("[ERRO][CONSULTAR] - Erro inesperado ao consultar usuário.");
                logger.LogError(
                    $"[ERRO][CONSULTAR] - Erro inesperado ao consultar usuário com Id: {id} | Erro desconhecido."
                );
                cronometro.Stop();
                response.Item2.TempoDaResposta = cronometro.ElapsedMilliseconds.ToString() + " ms";
                return Results.InternalServerError();
            }
        }
    }
}
