using System.Collections.Concurrent;
using Microsoft.EntityFrameworkCore;
using Projeto_Final_API_Usuarios.Data;
using Projeto_Final_API_Usuarios.Dtos;
using Projeto_Final_API_Usuarios.Models;

namespace Projeto_Final_API_Usuarios.Repositories;

public class UsuarioRepository(UsuariosDbContext _context)
{
    public IEnumerable<RespostaUsuarioDto> GetAllUsuarios()
    {
        var resultado = _context.Usuarios.AsNoTracking()
        .Select(u => new RespostaUsuarioDto
            {
                Id = u.Id,
                Nome = u.Nome,
                Email = u.Email,
                Ativo = u.Ativo,
                CriadoEm = u.CriadoEm,
                AtualizadoEm = u.AtualizadoEm ?? null,
                Cargo = u.Cargo,
            })
        .ToList();

        return resultado;
    }

    public RespostaUsuarioDto GetUsuarioById(Guid id)
    {
        var resultado = _context
            .Usuarios.AsNoTracking()
            .Where(u => u.Id == id)
            .Select(u => new RespostaUsuarioDto
            {
                Id = u.Id,
                Nome = u.Nome,
                Email = u.Email,
                Ativo = u.Ativo,
                CriadoEm = u.CriadoEm,
                AtualizadoEm = u.AtualizadoEm ?? null,
                Cargo = u.Cargo,
            })
            .FirstOrDefault();

        return resultado!;
    }

    public async Task<Usuario> AddUsuarioAsync(Usuario usuario)
    {
        try
        {
            await _context.Usuarios.AddAsync(usuario);
            await _context.SaveChangesAsync();
            return usuario;
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<Usuario> UpdateUsuarioAsync(Usuario usuario)
    {
        try
        {
            _context.Usuarios.Update(usuario);
            await _context.SaveChangesAsync();
            return usuario;
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<Usuario> UnactivateUsuarioAsync(Guid id)
    {
        var usuario = _context.Usuarios.FirstOrDefault(u => u.Id == id);
        if (usuario == null)
        {
            throw new Exception($"Usuário com Id {id} não encontrado.");
        }

        try
        {
            usuario.Ativo = false;
            _context.Usuarios.Update(usuario);
            await _context.SaveChangesAsync();
            return usuario;
        }
        catch (Exception)
        {
            throw;
        }
    }
    
}
