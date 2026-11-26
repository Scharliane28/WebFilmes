namespace WebFilmes.Services
{
    public record ResultadoServico(bool Sucesso, bool NaoEncontrado = false, string? ErroImagem = null)
    {
        public static ResultadoServico Ok() => new(true);
        public static ResultadoServico FilmeNaoEncontrado() => new(false, NaoEncontrado: true);
        public static ResultadoServico ImagemInvalida(string erro) => new(false, ErroImagem: erro);
    }

}
