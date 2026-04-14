export type TipoMensagem = 'sucesso' | 'erro' | 'info';

export interface Estudante {
  id: number;
  nome: string;
  idade: number;
  serie: number;
  notaMedia: number;
  endereco: string;
  nomePai: string;
  nomeMae: string;
  dataNascimento: string;
}

export interface RequisicaoEstudante {
  nome: string;
  idade: number;
  serie: number;
  notaMedia: number;
  endereco: string;
  nomePai: string;
  nomeMae: string;
  dataNascimento: string;
}

export interface RespostaLogin {
  token: string;
  expiraEm: string;
  nomeUsuario: string;
}

export interface UsuarioAutenticado {
  token: string;
  expiraEm: string;
  nomeUsuario: string;
}

export interface MensagemFeedback {
  tipo: TipoMensagem;
  texto: string;
}

export const estudanteInicial: RequisicaoEstudante = {
  nome: '',
  idade: 10,
  serie: 5,
  notaMedia: 7,
  endereco: '',
  nomePai: '',
  nomeMae: '',
  dataNascimento: '2014-01-01'
};
