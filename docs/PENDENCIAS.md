# Pendências

## Abertas

- **P-003** · 2026-11-03 · `SalvarImagem` usa `ImageFormat.Jpeg`, que não aparece nos slides
  (o slide 7 usa só `Save(caminho)`). Foi mantido porque já tinha sido autorizado antes e
  porque, sem ele, `Save` grava as imagens novas em PNG mesmo com a extensão `.jpg`
  (enunciado, item e). Confirmar com o professor se for preciso.

## Resolvidas

- **P-001** · aberta em 2026-11-03 · resolvida em 2026-11-03 · cálculo de `sx`/`sy` em
  `AjustarTela()` ficou com `1` → escrito como `(float)ClientSize.Width / larguraOriginal`
  e `(float)ClientSize.Height / alturaOriginal`; compila sem erros nem avisos.
- **P-002** · aberta em 2026-11-03 · resolvida em 2026-11-03 · testar maximizar, restaurar,
  minimizar e processar duas vezes → o aluno testou no Visual Studio e relatou que tudo
  funcionou certinho (teste feito pelo aluno, não repetido nesta sessão).
- **P-004** · aberta em 2026-11-03 · resolvida em 2026-11-03 · correção estava só na branch
  da sessão → commit das alterações do Visual Studio na `master` (`00a3a33`), merge da
  `master` na branch com o conflito do `Form1.Designer.cs` resolvido à mão, e a `master`
  avançada até a branch. Conferido: sem marcadores de conflito, compila sem erros nem avisos.
