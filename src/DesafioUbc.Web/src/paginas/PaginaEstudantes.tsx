import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { AlertaFeedback } from '../componentes/AlertaFeedback';
import { BarraTopo } from '../componentes/BarraTopo';
import { FormularioEstudante } from '../componentes/FormularioEstudante';
import { TabelaEstudantes } from '../componentes/TabelaEstudantes';
import { usarAutenticacao } from '../contextos/AutenticacaoContexto';
import {
  atualizarEstudante,
  criarEstudante,
  excluirEstudante,
  listarEstudantes
} from '../servicos/clienteApi';
import type { Estudante, MensagemFeedback } from '../tipos';
import { estudanteInicial } from '../tipos';

function ordenarEstudantes(estudantes: Estudante[]) {
  return [...estudantes].sort((primeiro, segundo) => primeiro.nome.localeCompare(segundo.nome));
}

export function PaginaEstudantes() {
  const navigate = useNavigate();
  const { usuario, sair } = usarAutenticacao();
  const [estudantes, setEstudantes] = useState<Estudante[]>([]);
  const [dadosFormulario, setDadosFormulario] = useState(estudanteInicial);
  const [idEmEdicao, setIdEmEdicao] = useState<number | null>(null);
  const [carregando, setCarregando] = useState(true);
  const [salvando, setSalvando] = useState(false);
  const [excluindoId, setExcluindoId] = useState<number | null>(null);
  const [mensagem, setMensagem] = useState<MensagemFeedback | null>(null);

  useEffect(() => {
    if (!usuario) {
      return;
    }

    void carregarEstudantes();
  }, [usuario]);

  async function carregarEstudantes() {
    if (!usuario) {
      return;
    }

    setCarregando(true);

    try {
      const resposta = await listarEstudantes(usuario.token);
      setEstudantes(ordenarEstudantes(resposta));
    } catch (excecao) {
      tratarErro(excecao, 'Não foi possível carregar os estudantes.');
    } finally {
      setCarregando(false);
    }
  }

  async function salvarEstudante() {
    if (!usuario) {
      return;
    }

    setSalvando(true);

    try {
      if (idEmEdicao) {
        const estudanteAtualizado = await atualizarEstudante(idEmEdicao, dadosFormulario, usuario.token);
        setEstudantes((anterior) =>
          ordenarEstudantes(
            anterior.map((item) => (item.id === estudanteAtualizado.id ? estudanteAtualizado : item))
          )
        );
        setMensagem({ tipo: 'sucesso', texto: 'Estudante atualizado com sucesso.' });
      } else {
        const estudanteCriado = await criarEstudante(dadosFormulario, usuario.token);
        setEstudantes((anterior) => ordenarEstudantes([...anterior, estudanteCriado]));
        setMensagem({ tipo: 'sucesso', texto: 'Estudante cadastrado com sucesso.' });
      }

      limparFormulario();
    } catch (excecao) {
      tratarErro(excecao, 'Não foi possível salvar o estudante.');
    } finally {
      setSalvando(false);
    }
  }

  function editarEstudante(estudante: Estudante) {
    setIdEmEdicao(estudante.id);
    setDadosFormulario({
      nome: estudante.nome,
      idade: estudante.idade,
      serie: estudante.serie,
      notaMedia: estudante.notaMedia,
      endereco: estudante.endereco,
      nomePai: estudante.nomePai,
      nomeMae: estudante.nomeMae,
      dataNascimento: estudante.dataNascimento.slice(0, 10)
    });

    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  async function removerEstudante(estudante: Estudante) {
    if (!usuario) {
      return;
    }

    if (!window.confirm(`Deseja realmente excluir ${estudante.nome}?`)) {
      return;
    }

    setExcluindoId(estudante.id);

    try {
      await excluirEstudante(estudante.id, usuario.token);
      setEstudantes((anterior) => anterior.filter((item) => item.id !== estudante.id));

      if (idEmEdicao === estudante.id) {
        limparFormulario();
      }

      setMensagem({ tipo: 'sucesso', texto: 'Estudante excluído com sucesso.' });
    } catch (excecao) {
      tratarErro(excecao, 'Não foi possível excluir o estudante.');
    } finally {
      setExcluindoId(null);
    }
  }

  function limparFormulario() {
    setIdEmEdicao(null);
    setDadosFormulario(estudanteInicial);
  }

  function sairDoSistema() {
    sair();
    navigate('/login', { replace: true });
  }

  function tratarErro(excecao: unknown, mensagemPadrao: string) {
    if (excecao instanceof Error) {
      const status = (excecao as Error & { status?: number }).status;
      if (status === 401) {
        sairDoSistema();
        return;
      }

      setMensagem({
        tipo: 'erro',
        texto: excecao.message || mensagemPadrao
      });
      return;
    }

    setMensagem({
      tipo: 'erro',
      texto: mensagemPadrao
    });
  }

  const mediaGeral =
    estudantes.length === 0
      ? 0
      : estudantes.reduce((acumulador, estudante) => acumulador + estudante.notaMedia, 0) /
        estudantes.length;

  return (
    <main className="fundo-dashboard">
      <div className="container py-4 py-lg-5">
        <BarraTopo
          nomeUsuario={usuario?.nomeUsuario ?? 'usuário'}
          quantidadeEstudantes={estudantes.length}
          onSair={sairDoSistema}
        />

        <AlertaFeedback mensagem={mensagem} aoFechar={() => setMensagem(null)} />

        <div className="row g-4">
          <div className="col-xl-4">
            <FormularioEstudante
              dadosFormulario={dadosFormulario}
              definirDadosFormulario={setDadosFormulario}
              idEmEdicao={idEmEdicao}
              salvando={salvando}
              aoSalvar={salvarEstudante}
              aoCancelarEdicao={limparFormulario}
            />
          </div>

          <div className="col-xl-8">
            <section className="quadro-tabela">
              <div className="quadro-tabela__cabecalho">
                <div>
                  <span className="quadro-formulario__etiqueta">Resumo</span>
                  <h2>Estudantes cadastrados</h2>
                  <p>Use os controles da tabela para editar e excluir os registros autenticados.</p>
                </div>

                <div className="resumo-metricas">
                  <div className="resumo-metricas__cartao">
                    <span>Média geral</span>
                    <strong>{mediaGeral.toFixed(1)}</strong>
                  </div>
                  <div className="resumo-metricas__cartao">
                    <span>Em edição</span>
                    <strong>{idEmEdicao ? 'Sim' : 'Não'}</strong>
                  </div>
                </div>
              </div>

              <TabelaEstudantes
                estudantes={estudantes}
                carregando={carregando}
                excluindoId={excluindoId}
                aoEditar={editarEstudante}
                aoExcluir={removerEstudante}
              />
            </section>
          </div>
        </div>
      </div>
    </main>
  );
}
