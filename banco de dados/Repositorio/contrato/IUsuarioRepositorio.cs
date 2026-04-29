using banco_de_dados.Models;

namespace banco_de_dados.Repositorio.contrato
{
    public interface IUsuarioRepositorio
    {
        //CRUD

        IEnumerable<usuario> ObterTodosUsuarios();

        void Cadastrar(usuario usuario);

        void Atualizar(usuario usuario);

        usuario ObterUsuario(int Id);

        void Excluir(int Id);
    }
}
