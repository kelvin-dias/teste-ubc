import type { Estudante } from '../tipos';

interface TabelaEstudantesProps {
  estudantes: Estudante[];
  carregando: boolean;
  excluindoId: number | null;
  aoEditar: (estudante: Estudante) => void;
  aoExcluir: (estudante: Estudante) => Promise<void>;
}

function formatarData(data: string) {
  return new Intl.DateTimeFormat('pt-BR').format(new Date(data));
}

export function TabelaEstudantes({
  estudantes,
  carregando,
  excluindoId,
  aoEditar,
  aoExcluir
}: TabelaEstudantesProps) {
  if (carregando) {
    return (
      <div className="quadro-tabela__vazio">
        <div className="spinner-border text-primary" role="status" />
      </div>
    );
  }

  if (estudantes.length === 0) {
    return <div className="quadro-tabela__vazio">Nenhum estudante encontrado.</div>;
  }

  return (
    <div className="table-responsive">
      <table className="table align-middle tabela-estudantes">
        <thead>
          <tr>
            <th>Estudante</th>
            <th>Série</th>
            <th>Nota</th>
            <th>Data de nascimento</th>
            <th>Responsáveis</th>
            <th className="text-end">Ações</th>
          </tr>
        </thead>
        <tbody>
          {estudantes.map((estudante) => (
            <tr key={estudante.id}>
              <td>
                <div className="tabela-estudantes__principal">{estudante.nome}</div>
                <div className="tabela-estudantes__secundario">{estudante.endereco}</div>
              </td>
              <td>{estudante.serie}ª</td>
              <td>
                <span className="badge text-bg-light">{estudante.notaMedia.toFixed(1)}</span>
              </td>
              <td>{formatarData(estudante.dataNascimento)}</td>
              <td>
                <div className="tabela-estudantes__principal">{estudante.nomePai}</div>
                <div className="tabela-estudantes__secundario">{estudante.nomeMae}</div>
              </td>
              <td className="text-end">
                <div className="d-flex justify-content-end gap-2">
                  <button type="button" className="btn btn-outline-primary btn-sm" onClick={() => aoEditar(estudante)}>
                    Editar
                  </button>
                  <button
                    type="button"
                    className="btn btn-outline-danger btn-sm"
                    onClick={() => aoExcluir(estudante)}
                    disabled={excluindoId === estudante.id}
                  >
                    {excluindoId === estudante.id ? 'Excluindo...' : 'Excluir'}
                  </button>
                </div>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
