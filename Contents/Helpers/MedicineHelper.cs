using System;
using System.Collections.Generic;

namespace ProbablyCargonia.Contents.Helpers;

public class MedicineHelper
{
    public static readonly Dictionary<string, int> pricePerU = new Dictionary<string, int> {
        {"test", 0},
        { "bicardine", 3 },
        {"aloxadone", 2}
    };
    
    public static readonly Dictionary<string, string> shortDesc = new Dictionary<string, string> {
        {"test", "null"},
        { "bicardine", "bicardine" },
        {"aloxadone", "Aloxadone"}
    };
    
    public static readonly Dictionary<string, string> longDesc = new Dictionary<string, string> {
        {"test", "null"},
        { "bicardine", "bicardine longgg" },
        { "aloxadone", "Aloxadone longgg"}
    };
    
    public static int GetMedicinePrice(int unit, String identifier)
    {
        return pricePerU.TryGetValue(identifier, out int value) ? unit * value : 0;
    }
}