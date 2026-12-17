using System.IO;
using UnityEngine;

public static class DecisionLog
{
    static string Path_ => Path.Combine(Application.persistentDataPath, "decisoes.csv");

    public static void Write(string item, int level, float cost, float moneyBefore,
                             float gainPred, float roiPred, bool wasBest)
    {
        if (!File.Exists(Path_))
            File.WriteAllText(Path_, "tempo_s;item;nivel;custo;dinheiro_antes;ganho_prev_min;retorno_prev_min;era_a_sugerida\n");
        File.AppendAllText(Path_,
            $"{Time.time:F0};{item};{level};{cost:F0};{moneyBefore:F0};{gainPred:F2};{roiPred:F2};{wasBest}\n");
    }
}