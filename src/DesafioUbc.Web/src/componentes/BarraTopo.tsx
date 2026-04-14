interface BarraTopoProps {
  nomeUsuario: string;
  quantidadeEstudantes: number;
  onSair: () => void;
}

export function BarraTopo({ nomeUsuario, quantidadeEstudantes, onSair }: BarraTopoProps) {
  return (
    <section className="hero-dashboard">
      <div>
        <span className="hero-dashboard__etiqueta">Painel Acadêmico</span>
        <h1 className="hero-dashboard__titulo">Gestão de estudantes com autenticação JWT</h1>
        <p className="hero-dashboard__descricao">
          Usuário conectado: <strong>{nomeUsuario}</strong>. A base foi semeada com o CSV do desafio e está pronta para CRUD completo.
        </p>
      </div>

      <div className="hero-dashboard__acoes">
        <div className="hero-dashboard__resumo">
          <span>Total de estudantes</span>
          <strong>{quantidadeEstudantes}</strong>
        </div>
        <button type="button" className="btn btn-outline-light btn-sm" onClick={onSair}>
          Sair
        </button>
      </div>
    </section>
  );
}
