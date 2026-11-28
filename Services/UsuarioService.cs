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
        _repository.CarregarDadosMockadosNoDicionario();
    }

    // TODO : Passar os erros de validação para constantes.

    public Tuple<int, SaidaUsuarioDto> GetUsuarios()
    {
        _logger.LogInformation("[INICIO][GET_USUARIOS] - Iniciando a listagem de usuários.");
        IEnumerable<Usuario> usuarios = _repository.UsuariosData.Values.ToList();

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
        _logger.LogInformation("[INICIO][GET_USUARIO_POR_ID] - Iniciando a consulta de usuário por ID.");
        _logger.LogDebug($"[INICIO][GET_USUARIO_POR_ID] - Iniciando - consulta de usuário com Id: {id}.");
        var usuarios = _repository.UsuariosData.Values.Where(u => u.Id.Equals(id));

        if (usuarios.Count() == 0)
        {
            _logger.LogInformation("[FIM][GET_USUARIO_POR_ID] - Usuário não encontrado.");
            _logger.LogDebug($"[FIM][GET_USUARIO_POR_ID] - Usuário com Id: {id} não encontrado.");
            var erroReponse = MontarErro(
                ErrosContants.COD_USUARIO_NAO_ENCONTRADO,
                ErrosContants.MSG_USUARIO_NAO_ENCONTRADO
            );
            return new Tuple<int, dynamic>((int)HttpStatusCode.NotFound, erroReponse);
        }

        var response = MontarOkResponse(usuarios);
        _logger.LogInformation("[FIM][GET_USUARIO_POR_ID] - Consulta de usuário por ID concluída com sucesso.");
        _logger.LogDebug($"[FIM][GET_USUARIO_POR_ID] - Usuário com Id: {id} encontrado com sucesso.");
        return new Tuple<int, dynamic>((int)HttpStatusCode.OK, response);
    }

    public Tuple<int, dynamic> PostUsuario(EntradaUsuarioDto entrada)
    {
        _logger.LogInformation("[INICIO][POST_USUARIO] - Iniciando o cadastro de usuário.");
        var entradaValida = ValidarEntradaUsuario(entrada);
        if (entradaValida is SaidaErroDto)
        {
            _logger.LogInformation("[ERRO][POST_USUARIO] - Erro ao cadastrar usuário.");
            return new Tuple<int, dynamic>((int)HttpStatusCode.BadRequest, entradaValida);
        }

        //TODO: Fazer a validação da existência do e-mail no cadastro, deve ser único.
        var usuariosExistentes = _repository.UsuariosData.Values.ToList();
        var emailExisteNaLista = usuariosExistentes.Any(u => u.Email == entrada.Email);
        if (emailExisteNaLista)
        {
            _logger.LogWarning("[ERRO][POST_USUARIO] - Conflito - E-mail já cadastrado.");
            _logger.LogDebug($"[ERRO][POST_USUARIO] - Conflito - E-mail: {entrada.Email} já cadastrado.");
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

        _repository.UsuariosData.TryAdd(usuario.Id, usuario);

        var usuarios = new List<Usuario> { usuario };

        var response = MontarOkResponse(usuarios);
        _logger.LogInformation("[FIM][POST_USUARIO] - Usuário cadastrado com sucesso.");
        return new Tuple<int, dynamic>((int)HttpStatusCode.OK, response);
    }

    private void GerarSenhaHash(Usuario usuario, string senha)
    {
        PasswordHasher<Usuario> _passwordHasher = new();
        usuario.SenhaHash = _passwordHasher.HashPassword(usuario, senha);
    }

    public Tuple<int, dynamic> PutAlterarUsuarioPorId(Guid id, EntradaAlterarUsuarioDto entrada)
    {
        _logger.LogInformation("[INICIO][PUT_ALTERAR_USUARIO] - Iniciando a alteração de usuário.");
        _logger.LogDebug($"[INICIO][PUT_ALTERAR_USUARIO] - Iniciando - alteração de usuário com Id: {id}.");
        var entradaValida = ValidarEntradaAlterarUsuario(entrada);
        if (entradaValida is SaidaErroDto)
        {
            _logger.LogInformation("[ERRO][PUT_ALTERAR_USUARIO] - Erro na validação da entrada.");
            _logger.LogDebug($"[ERRO][PUT_ALTERAR_USUARIO] - Erro - Entrada inválida para usuário com Id: {id}.");
            return new Tuple<int, dynamic>((int)HttpStatusCode.BadRequest, entradaValida);
        }

        //Validação da existência do e-mail no cadastro, deve ser único.
        var usuariosExistentes = _repository.UsuariosData.Values.ToList();
        var emailExisteNaLista = usuariosExistentes.Any(u => u.Email == entrada.Email);
        if (emailExisteNaLista)
        {
            var erroReponse = MontarErro(
                ErrosContants.COD_EMAIL_CADASTRADO,
                ErrosContants.MSG_EMAIL_CADASTRADO
            );
            _logger.LogWarning("[ERRO][PUT_ALTERAR_USUARIO] - Conflito - E-mail já cadastrado.");
            _logger.LogDebug($"[ERRO][PUT_ALTERAR_USUARIO] - Conflito - E-mail: {entrada.Email} já cadastrado.");
            return new Tuple<int, dynamic>((int)HttpStatusCode.Conflict, erroReponse);
        }

        var usuario = _repository.UsuariosData.Values.FirstOrDefault(u => u.Id.Equals(id));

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

        AtualizarUsuario(usuario, entrada);

        _repository.UsuariosData.TryAdd(id, usuario);

        var usuarios = new List<Usuario> { usuario };

        var response = MontarOkResponse(usuarios);
        _logger.LogInformation("[FIM][PUT_ALTERAR_USUARIO] - Alteração de usuário concluída com sucesso.");
        _logger.LogDebug($"[FIM][PUT_ALTERAR_USUARIO] - Usuário com Id: {id} alterado com sucesso.");
        return new Tuple<int, dynamic>((int)HttpStatusCode.OK, response);
    }

    public Tuple<int, dynamic> PatchDesativarUsuarioPorId(Guid id)
    {
        _logger.LogInformation("[INÍCIO][PATCH_DESATIVAR_USUARIO] - Iniciando desativação de usuário.");    
        _logger.LogDebug($"[INÍCIO][PATCH_DESATIVAR_USUARIO] - Iniciando - desativação de usuário com Id: {id}.");
        var usuario = _repository.UsuariosData.Values.FirstOrDefault(u => u.Id.Equals(id));

        if (usuario == null)
        {
            var erroReponse = MontarErro(
                ErrosContants.COD_USUARIO_NAO_ENCONTRADO,
                ErrosContants.MSG_USUARIO_NAO_ENCONTRADO
            );
            _logger.LogInformation("[ERRO][PATCH_DESATIVAR_USUARIO] - Usuário não encontrado.");
            _logger.LogDebug($"[ERRO][PATCH_DESATIVAR_USUARIO] - Usuário com Id: {id} não encontrado.");
            return new Tuple<int, dynamic>((int)HttpStatusCode.NotFound, erroReponse);
        }

        usuario.Ativo = false;
        _repository.UsuariosData.TryAdd(usuario.Id, usuario);

        var usuarios = new List<Usuario> { usuario };

        var response = MontarOkResponse(usuarios);
        _logger.LogInformation("[FIM][PATCH_DESATIVAR_USUARIO] - Desativação de usuário concluída com sucesso.");
        _logger.LogDebug($"[FIM][PATCH_DESATIVAR_USUARIO] - Usuário com Id: {id} desativado com sucesso.");
        return new Tuple<int, dynamic>((int)HttpStatusCode.OK, response);
    }

    // Métodos auxiliares privados
    private static IEnumerable<RespostaUsuarioDto> MapearRespostaUsuario(
        IEnumerable<Usuario> usuarios
    )
    {
        return usuarios.Select(u => new RespostaUsuarioDto
        {
            Id = u.Id,
            Nome = u.Nome,
            Email = u.Email,
            Ativo = u.Ativo,
            CriadoEm = u.CriadoEm,
            AtualizadoEm = u.AtualizadoEm ?? null,
            Cargo = u.Cargo,
        });
    }

    private Usuario AtualizarUsuario(Usuario usuario, EntradaAlterarUsuarioDto entrada)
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

        return usuario;
    }

    private SaidaUsuarioDto MontarOkResponse(IEnumerable<Usuario> usuarios)
    {
        var usuariosMapeados = MapearRespostaUsuario(usuarios);

        return new SaidaUsuarioDto { DadosResposta = usuariosMapeados, TempoDaResposta = "14s" };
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
        _logger.LogInformation("[INICIO][POST_USUARIO_VALIDAÇÃO] - Iniciando a validação da entrada de usuário.");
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
            _logger.LogInformation("[ERRO][POST_USUARIO_VALIDAÇÃO] - Erro na validação da entrada.");
            return erroReponse;
        }
        _logger.LogInformation("[SUCESSO][POST_USUARIO_VALIDAÇÃO] - Entrada de usuário válida.");
        return true;
    }

    private dynamic ValidarEntradaAlterarUsuario(EntradaAlterarUsuarioDto entrada)
    {
        _logger.LogInformation("[INICIO][PUT_ALTERAR_USUARIO_VALIDAÇÃO] - Iniciando a validação da entrada de alteração de usuário.");
        var listaDeErros = new List<RespostaErroDto>();

        if (string.IsNullOrWhiteSpace(entrada.Nome) || entrada.Nome.Length < 3)
        {
            var erro = new RespostaErroDto
            {
                Codigo = ErrosContants.COD_NOME_INVALIDO,
                Mensagem = ErrosContants.MSG_NOME_INVALIDO,
            };
            listaDeErros.Add(erro);
            _logger.LogDebug($"[ERRO][PUT_ALTERAR_USUARIO_VALIDAÇÃO] - Nome inválido: {entrada.Nome}");
        }

        if (!MailAddress.TryCreate(entrada.Email, out var endereco) || !endereco.Host.Contains('.'))
        {
            var erro = new RespostaErroDto
            {
                Codigo = ErrosContants.COD_EMAIL_INVALIDO,
                Mensagem = ErrosContants.MSG_EMAIL_INVALIDO,
            };
            listaDeErros.Add(erro);
            _logger.LogDebug($"[ERRO][PUT_ALTERAR_USUARIO_VALIDAÇÃO] - E-mail inválido: {entrada.Email}");
        }

        if (listaDeErros.Count > 0)
        {
            var erroReponse = new SaidaErroDto
            {
                DadosResposta = listaDeErros,
                TempoDaResposta = "- ms",
            };
            _logger.LogInformation("[ERRO][PUT_ALTERAR_USUARIO_VALIDAÇÃO] - Erro na validação da entrada.");
            return erroReponse;
        }

        _logger.LogInformation("[SUCESSO][PUT_ALTERAR_USUARIO_VALIDAÇÃO] - Entrada de usuário válida.");
        return true;
    }
}
