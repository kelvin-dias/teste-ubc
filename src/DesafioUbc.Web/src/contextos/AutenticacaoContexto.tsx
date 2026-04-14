import { createContext, useContext, useEffect, useState } from 'react';
import type { ReactNode } from 'react';
import { entrar as entrarApi } from '../servicos/clienteApi';
import type { RespostaLogin, UsuarioAutenticado } from '../tipos';

interface ValorAutenticacaoContexto {
  usuario: UsuarioAutenticado | null;
  carregandoInicializacao: boolean;
  entrar: (nomeUsuario: string, senha: string) => Promise<void>;
  sair: () => void;
}

const chaveArmazenamento = 'desafio-ubc.usuario';
const AutenticacaoContexto = createContext<ValorAutenticacaoContexto | undefined>(undefined);

function obterUsuarioPersistido() {
  if (typeof window === 'undefined') {
    return null;
  }

  const conteudo = localStorage.getItem(chaveArmazenamento);
  if (!conteudo) {
    return null;
  }

  try {
    const usuario = JSON.parse(conteudo) as UsuarioAutenticado;
    if (new Date(usuario.expiraEm).getTime() <= Date.now()) {
      localStorage.removeItem(chaveArmazenamento);
      return null;
    }

    return usuario;
  } catch {
    localStorage.removeItem(chaveArmazenamento);
    return null;
  }
}

function converterRespostaLogin(resposta: RespostaLogin): UsuarioAutenticado {
  return {
    token: resposta.token,
    expiraEm: resposta.expiraEm,
    nomeUsuario: resposta.nomeUsuario
  };
}

export function ProvedorAutenticacao({ children }: { children: ReactNode }) {
  const [usuario, setUsuario] = useState<UsuarioAutenticado | null>(() => obterUsuarioPersistido());
  const [carregandoInicializacao, setCarregandoInicializacao] = useState(true);

  useEffect(() => {
    setUsuario(obterUsuarioPersistido());
    setCarregandoInicializacao(false);
  }, []);

  async function entrar(nomeUsuario: string, senha: string) {
    const resposta = await entrarApi(nomeUsuario, senha);
    const proximoUsuario = converterRespostaLogin(resposta);

    localStorage.setItem(chaveArmazenamento, JSON.stringify(proximoUsuario));
    setUsuario(proximoUsuario);
  }

  function sair() {
    localStorage.removeItem(chaveArmazenamento);
    setUsuario(null);
  }

  return (
    <AutenticacaoContexto.Provider
      value={{
        usuario,
        carregandoInicializacao,
        entrar,
        sair
      }}
    >
      {children}
    </AutenticacaoContexto.Provider>
  );
}

export function usarAutenticacao() {
  const contexto = useContext(AutenticacaoContexto);

  if (!contexto) {
    throw new Error('O contexto de autenticação precisa ser utilizado dentro do provedor.');
  }

  return contexto;
}
