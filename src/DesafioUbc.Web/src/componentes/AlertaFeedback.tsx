import type { MensagemFeedback } from '../tipos';

interface AlertaFeedbackProps {
  mensagem: MensagemFeedback | null;
  aoFechar: () => void;
}

export function AlertaFeedback({ mensagem, aoFechar }: AlertaFeedbackProps) {
  if (!mensagem) {
    return null;
  }

  const classe =
    mensagem.tipo === 'erro' ? 'danger' : mensagem.tipo === 'sucesso' ? 'success' : 'primary';

  return (
    <div className={`alert alert-${classe} alert-dismissible fade show shadow-sm`} role="alert">
      {mensagem.texto}
      <button type="button" className="btn-close" aria-label="Fechar" onClick={aoFechar} />
    </div>
  );
}
