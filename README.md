# Arctic Cleaners

Jogo 3D em primeira pessoa (Unity) em que limpas uma cidade soterrada em neve, vendes a neve a uma estação de esqui e decides como gastar o dinheiro. Projeto final de **Sistemas Informáticos de Suporte à Decisão** (CTeSP Desenvolvimento de Videojogos e Aplicações Multimédia, 2026/27) — **Modalidade B: jogo digital de decisão**.

Grupo: Tiago Lopes, [Nome 2], [Nome 3]

## Requisitos
- Unity **6000.6.9f1** (URP 17.6.0, Input System 1.20.1, TextMeshPro/uGUI 2.6.0)
- Windows (perfil de build em `Assets/Settings/Build Profiles/Windows.asset`)
- Não são precisos serviços pagos, contas nem internet.

## Instalar e abrir
1. Clonar ou extrair o projeto (sem as pastas `Library`, `Temp`, `Obj`, `Logs`).
2. Abrir a pasta no Unity Hub com a versão acima e deixar importar.
3. Abrir a cena `Assets/Scenes/Main.unity` e carregar em **Play**.
4. Alternativa sem Unity: executar o build em `Build/Arctic Cleaners.exe`.

## Controlos
| Ação | Tecla |
|---|---|
| Mover / olhar | WASD / rato |
| Limpar neve | botão esquerdo do rato (em direção ao chão) |
| Vender neve | entrar na zona da estação de esqui |
| Abrir/fechar loja | **B** |

## Regras do jogo
- Estado inicial: 0 €, mochila 0/100, taxa de limpeza 5/s, raio 0,5 m, velocidade 5 m/s, preço 1 €/unidade, neve 1,7 unidades/m² (valores definidos no objeto `GameState` da cena `Main`, que sobrepõem os valores por omissão do script).
- Cada compra é uma decisão: **Pá melhor**, **Pá larga**, **Mochila maior**, **Botas** (parâmetros em `Assets/Data/*.asset`).
- Restrições: só se compra com dinheiro suficiente; há nível máximo por melhoria; a mochila é finita.
- A loja mostra, para cada item, custo, ganho previsto (€/min) e retorno (min = custo/ganho). O texto “melhor retorno” marca a **melhor compra** (menor retorno).
- Cada compra é registada em `decisoes.csv` (pasta `Application.persistentDataPath`; no Windows: `%USERPROFILE%\AppData\LocalLow\Los Pigeons\Arctic Cleaners\`).

## Repor o estado inicial
Parar e voltar a carregar em Play (o `SnowField` repõe o terreno). Apagar `decisoes.csv` para começar um novo registo.

## Percurso de demonstração (≈ 5–10 min)
1. Limpar neve até encher a mochila e vender na estação.
2. Abrir a loja (B) e confirmar que “melhor retorno” está em **Mochila maior** (retorno 1,4 min no estado inicial; Pá melhor 3,8, Pá larga 2,1, Botas 3,5).
3. Comprar Mochila maior ×3, depois Pá melhor e Botas, observando como mudam ganhos e retornos.
4. Comparar cenários: com o jogo em Play, mudar `ShopManager.avgDistance` (60 → 30) e ver os retornos recalculados: a melhor compra passa a ser a **Pá larga** (0,9 min).
5. Abrir `decisoes.csv` e conferir o histórico.

O jogo **não tem aleatoriedade**: repetir a mesma sequência a partir do estado inicial dá os mesmos resultados (não há *seed*).

## Testes (T1–T5)
Descritos em `Dossie_Evidencias_ArcticCleaners.pdf`. Os valores esperados reproduzem-se com:

```bash
python Tests/modelo_referencia.py
```
(Python 3, sem dependências; réplica independente das fórmulas de `ShopManager.cs`.)

## Limitações
- Sem filtragem/segmentação dos indicadores ou do histórico.
- Sem automação: só há limpeza manual e as 4 melhorias da loja.
- O modelo usa uma distância média fixa (60 m) e ignora o esgotamento da neve.

## Estrutura
- `Assets/Scripts/` — lógica (`GameState`, `ShopManager`, `UpgradeDef`, `SnowField`, `PlayerCleaner`, `PlayerMove`, `DecisionLog`, UI)
- `Assets/Data/` — melhorias (ScriptableObjects)
- `Assets/Scenes/Main.unity` — cena principal
- `Tests/` — modelo de referência
- `docs/` — relatório e dossiê (PDF)

## Recursos e créditos
- Texturas de neve (Poly Haven, CC0) [COMPLETAR confirmar fonte/licença]
- Restantes assets: [COMPLETAR]
- Apoio de IA: ver registo no dossiê.

## Licença
Ver `LICENSE`.
