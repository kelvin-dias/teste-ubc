import type { Estudante, RequisicaoEstudante, RespostaLogin } from '../tipos';

type ErroComStatus = Error & {
  status?: number;
};

interface OpcoesRequisicao {
  metodo?: 'GET' | 'POST' | 'PUT' | 'DELETE';
  corpo?: unknown;
  token?: string;
}

const urlApi = (import.meta.env.VITE_URL_API ?? 'http://localhost:5095').replace(/\/$/, '');

async function fazerRequisicao<T>(caminho: string, opcoes: OpcoesRequisicao = {}): Promise<T> {
  const headers = new Headers({
    Accept: 'application/json'
  });

  if (opcoes.corpo !== undefined) {
    headers.set('Content-Type', 'application/json');
  }

  if (opcoes.token) {
    headers.set('Authorization', `Bearer ${opcoes.token}`);
  }

  const resposta = await fetch(`${urlApi}${caminho}`, {
    method: opcoes.metodo ?? 'GET',
    headers,
    body: opcoes.corpo !== undefined ? JSON.stringify(opcoes.corpo) : undefined
  });

  if (resposta.status === 204) {
    return undefined as T;
  }

  if (!resposta.ok) {
    let mensagem = `Falha na requisição (${resposta.status}).`;

    try {
      const corpoErro = (await resposta.json()) as { mensagem?: string };
      if (corpoErro.mensagem) {
        mensagem = corpoErro.mensagem;
      }
    } catch {
    }

    const erro = new Error(mensagem) as ErroComStatus;
    erro.status = resposta.status;
    throw erro;
  }

  return (await resposta.json()) as T;
}

export function entrar(nomeUsuario: string, senha: string) {
  return fazerRequisicao<RespostaLogin>('/api/auth/login', {
    metodo: 'POST',
    corpo: { nomeUsuario, senha }
  });
}

export function listarEstudantes(token: string) {
  return fazerRequisicao<Estudante[]>('/api/students', {
    token
  });
}

export function criarEstudante(requisicao: RequisicaoEstudante, token: string) {
  return fazerRequisicao<Estudante>('/api/students', {
    metodo: 'POST',
    corpo: requisicao,
    token
  });
}

export function atualizarEstudante(id: number, requisicao: RequisicaoEstudante, token: string) {
  return fazerRequisicao<Estudante>(`/api/students/${id}`, {
    metodo: 'PUT',
    corpo: requisicao,
    token
  });
}

export function excluirEstudante(id: number, token: string) {
  return fazerRequisicao<void>(`/api/students/${id}`, {
    metodo: 'DELETE',
    token
  });
}
