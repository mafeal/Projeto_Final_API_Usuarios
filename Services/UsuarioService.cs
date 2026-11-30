using System.Net;
using System.Net.Mail;
using Microsoft.AspNetCore.Identity;
using Projeto_Final_API_Usuarios.Constants;
using Projeto_Final_API_Usuarios.Dtos;
using Projeto_Final_API_Usuarios.Models;
using Projeto_Final_API_Usuarios.Repositories;

namespace Projeto_Final_API_Usuarios.Services;

public class UsuarioService
{
    private readonly UsuarioRepository _repository;
    private readonly ILogger<UsuarioService> _logger;

    public UsuarioService(UsuarioRepository repository, ILogger<UsuarioService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    // TODO : Passar os erros de validação para constantes.

    public Tuple<int, SaidaUsuarioDto> GetUsuarios()
    {
        _logger.LogInformation("[INICIO][GET_USUARIOS] - Iniciando a listagem de usuários.");
        IEnumerable<RespostaUsuarioDto> usuarios = _repository.GetAllUsuarios();

        if (!usuarios.Any())
        {
            _logger.LogInformation("[FIM][GET_USUARIOS] - Nenhum usuário encontrado.");
            return new Tuple<int, SaidaUsuarioDto>((int)HttpStatusCode.NoContent, new());
        }
        var response = MontarOkResponse(usuarios);
        _logger.LogInformation("[FIM][GET_USUARIOS] - Listagem de usuários concluída com sucesso.");
        return new Tuple<int, SaidaUsuarioDto>((int)HttpStatusCode.OK, response);
    }

    public Tuple<int, dynamic> GetUsuarioPorId(Guid id)
    {
        _logger.LogInformation(
            "[INICIO][GET_USUARIO_POR_ID] - Iniciando a consulta de usuário por ID."
        );
        _logger.LogDebug(
            $"[INICIO][GET_USUARIO_POR_ID] - Iniciando - consulta de usuário com Id: {id}."
        );
        var usuario = _repository.GetUsuarioById(id);

        if (usuario == null)
        {
            _logger.LogInformation("[FIM][GET_USUARIO_POR_ID] - Usuário não encontrado.");
            _logger.LogDebug($"[FIM][GET_USUARIO_POR_ID] - Usuário com Id: {id} não encontrado.");
            var erroReponse = MontarErro(
                ErrosContants.COD_USUARIO_NAO_ENCONTRADO,
                ErrosContants.MSG_USUARIO_NAO_ENCONTRADO
            );
            return new Tuple<int, dynamic>((int)HttpStatusCode.NotFound, erroReponse);
        }

        var response = new SaidaUsuarioDto
        {
            DadosResposta = new List<RespostaUsuarioDto> { usuario },
            TempoDaResposta = "- ms",
        };
        _logger.LogInformation(
            "[FIM][GET_USUARIO_POR_ID] - Consulta de usuário por ID concluída com sucesso."
        );
        _logger.LogDebug(
            $"[FIM][GET_USUARIO_POR_ID] - Usuário com Id: {id} encontrado com sucesso."
        );
        return new Tuple<int, dynamic>((int)HttpStatusCode.OK, response);
    }

    public async Task<Tuple<int, dynamic>> PostUsuario(EntradaUsuarioDto entrada)
    {
        _logger.LogInformation("[INICIO][POST_USUARIO] - Iniciando o cadastro de usuário.");
        var entradaValida = ValidarEntradaUsuario(entrada);
        if (entradaValida is SaidaErroDto)
        {
            _logger.LogInformation("[ERRO][POST_USUARIO] - Erro ao cadastrar usuário.");
            return new Tuple<int, dynamic>((int)HttpStatusCode.BadRequest, entradaValida);
        }

        //TODO: Fazer a validação da existência do e-mail no cadastro, deve ser único.
        var usuariosExistentes = _repository.GetAllUsuarios();
        var emailExisteNaLista = usuariosExistentes.Any(u => u.Email == entrada.Email);
        if (emailExisteNaLista)
        {
            _logger.LogWarning("[ERRO][POST_USUARIO] - Conflito - E-mail já cadastrado.");
            _logger.LogDebug(
                $"[ERRO][POST_USUARIO] - Conflito - E-mail: {entrada.Email} já cadastrado."
            );
            var erroReponse = MontarErro(
                ErrosContants.COD_EMAIL_CADASTRADO,
                ErrosContants.MSG_EMAIL_CADASTRADO
            );
            return new Tuple<int, dynamic>((int)HttpStatusCode.Conflict, erroReponse);
        }

        var usuario = new Usuario
        {
            Nome = entrada.Nome!,
            Email = entrada.Email!,
            Cargo = entrada.Cargo!,
        };

        GerarSenhaHash(usuario, entrada.Senha!);

        await _repository.AddUsuarioAsync(usuario);

        var usuarioCadastrado = _repository.GetUsuarioById(usuario.Id);
        var response = new SaidaUsuarioDto
        {
            DadosResposta = new List<RespostaUsuarioDto> { usuarioCadastrado },
            TempoDaResposta = "- ms",
        };
        _logger.LogInformation("[FIM][POST_USUARIO] - Usuário cadastrado com sucesso.");
        return new Tuple<int, dynamic>((int)HttpStatusCode.OK, response);
    }

    private void GerarSenhaHash(Usuario usuario, string senha)
    {
        PasswordHasher<Usuario> _passwordHasher = new();
        usuario.SenhaHash = _passwordHasher.HashPassword(usuario, senha);
    }

    public async Task<Tuple<int, dynamic>> PutAlterarUsuarioPorId(
        Guid id,
        EntradaAlterarUsuarioDto entrada
    )
    {
        _logger.LogInformation("[INICIO][PUT_ALTERAR_USUARIO] - Iniciando a alteração de usuário.");
        _logger.LogDebug(
            $"[INICIO][PUT_ALTERAR_USUARIO] - Iniciando - alteração de usuário com Id: {id}."
        );
        var entradaValida = ValidarEntradaAlterarUsuario(entrada);
        if (entradaValida is SaidaErroDto)
        {
            _logger.LogInformation("[ERRO][PUT_ALTERAR_USUARIO] - Erro na validação da entrada.");
            _logger.LogDebug(
                $"[ERRO][PUT_ALTERAR_USUARIO] - Erro - Entrada inválida para usuário com Id: {id}."
            );
            return new Tuple<int, dynamic>((int)HttpStatusCode.BadRequest, entradaValida);
        }

        //Validação da existência do e-mail no cadastro, deve ser único.
        var usuariosExistentes = _repository.GetAllUsuarios();
        var emailExisteNaLista = usuariosExistentes.Any(u => u.Email == entrada.Email);
        if (emailExisteNaLista)
        {
            var erroReponse = MontarErro(
                ErrosContants.COD_EMAIL_CADASTRADO,
                ErrosContants.MSG_EMAIL_CADASTRADO
            );
            _logger.LogWarning("[ERRO][PUT_ALTERAR_USUARIO] - Conflito - E-mail já cadastrado.");
            _logger.LogDebug(
                $"[ERRO][PUT_ALTERAR_USUARIO] - Conflito - E-mail: {entrada.Email} já cadastrado."
            );
            return new Tuple<int, dynamic>((int)HttpStatusCode.Conflict, erroReponse);
        }

        var usuario = _repository.GetUsuarioById(id);

        if (usuario == null)
        {
            var erroReponse = MontarErro(
                ErrosContants.COD_USUARIO_NAO_ENCONTRADO,
                ErrosContants.MSG_USUARIO_NAO_ENCONTRADO
            );
            _logger.LogInformation("[ERRO][PUT_ALTERAR_USUARIO] - Usuário não encontrado.");
            _logger.LogDebug($"[ERRO][PUT_ALTERAR_USUARIO] - Usuário com Id: {id} não encontrado.");
            return new Tuple<int, dynamic>((int)HttpStatusCode.NotFound, erroReponse);
        }

        var usuarioAtualizado = AtualizarUsuario(usuario, entrada);

        await _repository.UpdateUsuarioAsync(usuarioAtualizado);

        var response = new SaidaUsuarioDto
        {
            DadosResposta = new List<RespostaUsuarioDto> { usuario },
            TempoDaResposta = "- ms",
        };
        _logger.LogInformation(
            "[FIM][PUT_ALTERAR_USUARIO] - Alteração de usuário concluída com sucesso."
        );
        _logger.LogDebug(
            $"[FIM][PUT_ALTERAR_USUARIO] - Usuário com Id: {id} alterado com sucesso."
        );
        return new Tuple<int, dynamic>((int)HttpStatusCode.OK, response);
    }

    public async Task<Tuple<int, dynamic>> PatchDesativarUsuarioPorId(Guid id)
    {
        _logger.LogInformation(
            "[INÍCIO][PATCH_DESATIVAR_USUARIO] - Iniciando desativação de usuário."
        );
        _logger.LogDebug(
            $"[INÍCIO][PATCH_DESATIVAR_USUARIO] - Iniciando - desativação de usuário com Id: {id}."
        );

        var usuario = _repository.GetUsuarioById(id);
        if (usuario == null)
        {
            var erroReponse = MontarErro(
                ErrosContants.COD_USUARIO_NAO_ENCONTRADO,
                ErrosContants.MSG_USUARIO_NAO_ENCONTRADO
            );
            _logger.LogInformation("[ERRO][PATCH_DESATIVAR_USUARIO] - Usuário não encontrado.");
            _logger.LogDebug(
                $"[ERRO][PATCH_DESATIVAR_USUARIO] - Usuário com Id: {id} não encontrado."
            );
            return new Tuple<int, dynamic>((int)HttpStatusCode.NotFound, erroReponse);
        }

        await _repository.UnactivateUsuarioAsync(usuario.Id);
        usuario = _repository.GetUsuarioById(id);

        var response = new SaidaUsuarioDto
        {
            DadosResposta = new List<RespostaUsuarioDto> { usuario },
            TempoDaResposta = "- ms",
        };
        _logger.LogInformation(
            "[FIM][PATCH_DESATIVAR_USUARIO] - Desativação de usuário concluída com sucesso."
        );
        _logger.LogDebug(
            $"[FIM][PATCH_DESATIVAR_USUARIO] - Usuário com Id: {id} desativado com sucesso."
        );
        return new Tuple<int, dynamic>((int)HttpStatusCode.OK, response);
    }

    private Usuario AtualizarUsuario(RespostaUsuarioDto usuario, EntradaAlterarUsuarioDto entrada)
    {
        bool usuarioNaoMudou =
            usuario.Nome == entrada.Nome
            && usuario.Email == entrada.Email
            && usuario.Cargo == entrada.Cargo;

        if (!string.IsNullOrEmpty(entrada.Nome))
            usuario.Nome = entrada.Nome;

        if (!string.IsNullOrEmpty(entrada.Email))
            usuario.Email = entrada.Email;

        if (!string.IsNullOrEmpty(entrada.Cargo))
            usuario.Cargo = entrada.Cargo;

        if (!usuarioNaoMudou)
        {
            usuario.AtualizadoEm = DateTime.UtcNow.ToString(ErrosContants.STRING_DATA_PADRAO);
        }

        Usuario usuarioAtualizado = new Usuario
        {
            Id = usuario.Id,
            Nome = usuario.Nome,
            Email = usuario.Email,
            Ativo = usuario.Ativo,
            CriadoEm = usuario.CriadoEm,
            AtualizadoEm = usuario.AtualizadoEm ?? null,
            Cargo = usuario.Cargo ?? "",
        };

        return usuarioAtualizado;
    }

    private SaidaUsuarioDto MontarOkResponse(IEnumerable<RespostaUsuarioDto> usuarios)
    {
        return new SaidaUsuarioDto { DadosResposta = [.. usuarios], TempoDaResposta = "- ms" };
    }

    private SaidaErroDto MontarErro(string _codigo, string _mensagem)
    {
        var listaDeErros = new List<RespostaErroDto>();
        var erro = new RespostaErroDto { Codigo = _codigo, Mensagem = _mensagem };

        listaDeErros.Add(erro);

        var erroReponse = new SaidaErroDto
        {
            DadosResposta = listaDeErros,
            TempoDaResposta = "14s",
        };

        return erroReponse;
    }

    private dynamic ValidarEntradaUsuario(EntradaUsuarioDto entrada)
    {
        _logger.LogInformation(
            "[INICIO][POST_USUARIO_VALIDAÇÃO] - Iniciando a validação da entrada de usuário."
        );
        var listaDeErros = new List<RespostaErroDto>();

        if (string.IsNullOrWhiteSpace(entrada.Nome) || entrada.Nome.Length < 3)
        {
            var erro = new RespostaErroDto
            {
                Codigo = ErrosContants.COD_NOME_INVALIDO,
                Mensagem = ErrosContants.MSG_NOME_INVALIDO,
            };
            listaDeErros.Add(erro);
            _logger.LogDebug($"[ERRO][POST_USUARIO_VALIDAÇÃO] - Nome inválido: {entrada.Nome}");
        }

        if (!MailAddress.TryCreate(entrada.Email, out var endereco) || !endereco.Host.Contains('.'))
        {
            var erro = new RespostaErroDto
            {
                Codigo = ErrosContants.COD_EMAIL_INVALIDO,
                Mensagem = ErrosContants.MSG_EMAIL_INVALIDO,
            };
            listaDeErros.Add(erro);
            _logger.LogDebug($"[ERRO][POST_USUARIO_VALIDAÇÃO] - E-mail inválido: {entrada.Email}");
        }

        if (entrada.Senha == null || entrada.Senha.Length < 8)
        {
            var erro = new RespostaErroDto
            {
                Codigo = ErrosContants.COD_SENHA_INVALIDA,
                Mensagem = ErrosContants.MSG_SENHA_INVALIDA,
            };
            listaDeErros.Add(erro);
            _logger.LogDebug($"[ERRO][POST_USUARIO_VALIDAÇÃO] - Senha inválida: {entrada.Senha}");
        }

        if (listaDeErros.Count > 0)
        {
            var erroReponse = new SaidaErroDto
            {
                DadosResposta = listaDeErros,
                TempoDaResposta = "- ms",
            };
            _logger.LogInformation(
                "[ERRO][POST_USUARIO_VALIDAÇÃO] - Erro na validação da entrada."
            );
            return erroReponse;
        }
        _logger.LogInformation("[SUCESSO][POST_USUARIO_VALIDAÇÃO] - Entrada de usuário válida.");
        return true;
    }

    private dynamic ValidarEntradaAlterarUsuario(EntradaAlterarUsuarioDto entrada)
    {
        _logger.LogInformation(
            "[INICIO][PUT_ALTERAR_USUARIO_VALIDAÇÃO] - Iniciando a validação da entrada de alteração de usuário."
        );
        var listaDeErros = new List<RespostaErroDto>();

        if (string.IsNullOrWhiteSpace(entrada.Nome) || entrada.Nome.Length < 3)
        {
            var erro = new RespostaErroDto
            {
                Codigo = ErrosContants.COD_NOME_INVALIDO,
                Mensagem = ErrosContants.MSG_NOME_INVALIDO,
            };
            listaDeErros.Add(erro);
            _logger.LogDebug(
                $"[ERRO][PUT_ALTERAR_USUARIO_VALIDAÇÃO] - Nome inválido: {entrada.Nome}"
            );
        }
        if (!string.IsNullOrWhiteSpace(entrada.Email))
        {
            if (
                !MailAddress.TryCreate(entrada.Email, out var endereco)
                || !endereco.Host.Contains('.')
            )
            {
                var erro = new RespostaErroDto
                {
                    Codigo = ErrosContants.COD_EMAIL_INVALIDO,
                    Mensagem = ErrosContants.MSG_EMAIL_INVALIDO,
                };
                listaDeErros.Add(erro);
                _logger.LogDebug(
                    $"[ERRO][PUT_ALTERAR_USUARIO_VALIDAÇÃO] - E-mail inválido: {entrada.Email}"
                );
            }
        }

        if (listaDeErros.Count > 0)
        {
            var erroReponse = new SaidaErroDto
            {
                DadosResposta = listaDeErros,
                TempoDaResposta = "- ms",
            };
            _logger.LogInformation(
                "[ERRO][PUT_ALTERAR_USUARIO_VALIDAÇÃO] - Erro na validação da entrada."
            );
            return erroReponse;
        }

        _logger.LogInformation(
            "[SUCESSO][PUT_ALTERAR_USUARIO_VALIDAÇÃO] - Entrada de usuário válida."
        );
        return true;
    }
}
