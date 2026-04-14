import { Navigate, Outlet } from 'react-router-dom';
import { usarAutenticacao } from '../contextos/AutenticacaoContexto';

export function RotaProtegida() {
  const { usuario, carregandoInicializacao } = usarAutenticacao();

  if (carregandoInicializacao) {
    return (
      <div className="tela-carregamento">
        <div className="spinner-border text-light" role="status" />
      </div>
    );
  }

  return usuario ? <Outlet /> : <Navigate to="/login" replace />;
}
