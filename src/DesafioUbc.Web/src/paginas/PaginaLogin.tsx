import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { usarAutenticacao } from '../contextos/AutenticacaoContexto';

export function PaginaLogin() {
  const navigate = useNavigate();
  const { entrar } = usarAutenticacao();
  const [nomeUsuario, setNomeUsuario] = useState('admin');
  const [senha, setSenha] = useState('123456');
  const [erro, setErro] = useState('');
  const [autenticando, setAutenticando] = useState(false);

  async function submeterFormulario(evento: React.FormEvent<HTMLFormElement>) {
    evento.preventDefault();
    setErro('');
    setAutenticando(true);

    try {
      await entrar(nomeUsuario, senha);
      navigate('/estudantes', { replace: true });
    } catch (excecao) {
      if (excecao instanceof Error) {
        setErro(excecao.message);
      } else {
        setErro('Não foi possível autenticar.');
      }
    } finally {
      setAutenticando(false);
    }
  }

  return (
    <main className="fundo-login">
      <div className="container py-5">
        <div className="row justify-content-center align-items-center g-4">
          <div className="col-lg-6">
            <section className="hero-login">
              <span className="hero-login__etiqueta">Desafio Técnico</span>
              <h1 className="hero-login__titulo">WebAPI em .NET 8 com React e autenticação pronta para demonstração.</h1>
              <p className="hero-login__descricao">
                O front foi organizado em componentes e contexto, enquanto a API usa EF Core em memória, seed do CSV e JWT para proteger o CRUD.
              </p>
              <div className="hero-login__credenciais">
                <span>Credencial padrão</span>
                <strong>admin / 123456</strong>
              </div>
            </section>
          </div>

          <div className="col-lg-5">
            <section className="cartao-login">
              <div className="mb-4">
                <span className="cartao-login__etiqueta">Login</span>
                <h2 className="cartao-login__titulo">Entrar no painel</h2>
              </div>

              <form onSubmit={submeterFormulario} className="row g-3">
                <div className="col-12">
                  <label className="form-label">Nome de usuário</label>
                  <input
                    className="form-control"
                    value={nomeUsuario}
                    onChange={(evento) => setNomeUsuario(evento.target.value)}
                    required
                  />
                </div>

                <div className="col-12">
                  <label className="form-label">Senha</label>
                  <input
                    type="password"
                    className="form-control"
                    value={senha}
                    onChange={(evento) => setSenha(evento.target.value)}
                    required
                  />
                </div>

                {erro && (
                  <div className="col-12">
                    <div className="alert alert-danger mb-0">{erro}</div>
                  </div>
                )}

                <div className="col-12">
                  <button type="submit" className="btn btn-primario w-100" disabled={autenticando}>
                    {autenticando ? 'Entrando...' : 'Entrar'}
                  </button>
                </div>
              </form>
            </section>
          </div>
        </div>
      </div>
    </main>
  );
}
