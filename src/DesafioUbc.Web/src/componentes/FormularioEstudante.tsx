import type { Dispatch, FormEvent, SetStateAction } from 'react';
import type { RequisicaoEstudante } from '../tipos';

interface FormularioEstudanteProps {
  dadosFormulario: RequisicaoEstudante;
  definirDadosFormulario: Dispatch<SetStateAction<RequisicaoEstudante>>;
  idEmEdicao: number | null;
  salvando: boolean;
  aoSalvar: () => Promise<void>;
  aoCancelarEdicao: () => void;
}

export function FormularioEstudante({
  dadosFormulario,
  definirDadosFormulario,
  idEmEdicao,
  salvando,
  aoSalvar,
  aoCancelarEdicao
}: FormularioEstudanteProps) {
  function alterarCampoTexto(campo: keyof RequisicaoEstudante, valor: string) {
    definirDadosFormulario((anterior) => ({
      ...anterior,
      [campo]: valor
    }));
  }

  function alterarCampoNumero(campo: 'idade' | 'serie' | 'notaMedia', valor: string) {
    definirDadosFormulario((anterior) => ({
      ...anterior,
      [campo]: valor === '' ? 0 : Number(valor)
    }));
  }

  async function submeterFormulario(evento: FormEvent<HTMLFormElement>) {
    evento.preventDefault();
    await aoSalvar();
  }

  return (
    <section className="quadro-formulario">
      <div className="quadro-formulario__cabecalho">
        <span className="quadro-formulario__etiqueta">{idEmEdicao ? 'Edição' : 'Cadastro'}</span>
        <h2>{idEmEdicao ? 'Atualizar estudante' : 'Adicionar estudante'}</h2>
        <p>Preencha os dados completos do aluno para persistir na API protegida por JWT.</p>
      </div>

      <form onSubmit={submeterFormulario} className="row g-3">
        <div className="col-12">
          <label className="form-label">Nome</label>
          <input
            className="form-control"
            value={dadosFormulario.nome}
            onChange={(evento) => alterarCampoTexto('nome', evento.target.value)}
            placeholder="Nome do estudante"
            required
          />
        </div>

        <div className="col-sm-4">
          <label className="form-label">Idade</label>
          <input
            type="number"
            className="form-control"
            value={dadosFormulario.idade}
            onChange={(evento) => alterarCampoNumero('idade', evento.target.value)}
            min={1}
            max={120}
            required
          />
        </div>

        <div className="col-sm-4">
          <label className="form-label">Série</label>
          <input
            type="number"
            className="form-control"
            value={dadosFormulario.serie}
            onChange={(evento) => alterarCampoNumero('serie', evento.target.value)}
            min={1}
            max={12}
            required
          />
        </div>

        <div className="col-sm-4">
          <label className="form-label">Nota média</label>
          <input
            type="number"
            className="form-control"
            value={dadosFormulario.notaMedia}
            onChange={(evento) => alterarCampoNumero('notaMedia', evento.target.value)}
            min={0}
            max={10}
            step={0.1}
            required
          />
        </div>

        <div className="col-12">
          <label className="form-label">Endereço</label>
          <input
            className="form-control"
            value={dadosFormulario.endereco}
            onChange={(evento) => alterarCampoTexto('endereco', evento.target.value)}
            placeholder="Rua, número e complemento"
            required
          />
        </div>

        <div className="col-12">
          <label className="form-label">Nome do pai</label>
          <input
            className="form-control"
            value={dadosFormulario.nomePai}
            onChange={(evento) => alterarCampoTexto('nomePai', evento.target.value)}
            placeholder="Responsável paterno"
            required
          />
        </div>

        <div className="col-12">
          <label className="form-label">Nome da mãe</label>
          <input
            className="form-control"
            value={dadosFormulario.nomeMae}
            onChange={(evento) => alterarCampoTexto('nomeMae', evento.target.value)}
            placeholder="Responsável materna"
            required
          />
        </div>

        <div className="col-12">
          <label className="form-label">Data de nascimento</label>
          <input
            type="date"
            className="form-control"
            value={dadosFormulario.dataNascimento}
            onChange={(evento) => alterarCampoTexto('dataNascimento', evento.target.value)}
            required
          />
        </div>

        <div className="col-12 d-flex gap-2">
          <button type="submit" className="btn btn-primario flex-fill" disabled={salvando}>
            {salvando ? 'Salvando...' : idEmEdicao ? 'Salvar alterações' : 'Cadastrar estudante'}
          </button>

          {idEmEdicao && (
            <button type="button" className="btn btn-outline-secondary" onClick={aoCancelarEdicao}>
              Cancelar
            </button>
          )}
        </div>
      </form>
    </section>
  );
}
