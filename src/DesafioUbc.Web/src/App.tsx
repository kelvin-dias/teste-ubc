import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom';
import { BarraCarregamentoRota } from './componentes/BarraCarregamentoRota';
import { RotaProtegida } from './componentes/RotaProtegida';
import { ProvedorAutenticacao } from './contextos/AutenticacaoContexto';
import { PaginaEstudantes } from './paginas/PaginaEstudantes';
import { PaginaLogin } from './paginas/PaginaLogin';

export default function App() {
  return (
    <ProvedorAutenticacao>
      <BrowserRouter>
        <Routes>
          <Route path="/login" element={<PaginaLogin />} />
          <Route element={<RotaProtegida />}>
            <Route path="/estudantes" element={<PaginaEstudantes />} />
          </Route>
          <Route path="/" element={<Navigate to="/estudantes" replace />} />
          <Route path="/carregando" element={<BarraCarregamentoRota />} />
          <Route path="*" element={<Navigate to="/estudantes" replace />} />
        </Routes>
      </BrowserRouter>
    </ProvedorAutenticacao>
  );
}
