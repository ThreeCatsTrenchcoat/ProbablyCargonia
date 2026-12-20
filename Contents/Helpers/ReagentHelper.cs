using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using ProbablyCargonia.Contents.Items;
using UnityEngine;
using Random = System.Random;

namespace ProbablyCargonia.Contents.Helpers;

public class ReagentHelper
{
    public static Dictionary<string, ReagentData> reagentDatas = new Dictionary<string, ReagentData>();

    public class ReagentData()
    {
        //none editable field
        public string main;
        public Dictionary<string, float> impurities = new Dictionary<string, float>();
        public float[] gradeMin = new float[0];//low fair high percentage% of main component
        public float capacity;//ul
        public float buffer = 10;
        
        //editable field
        //public Dictionary<string, int> makeup = new Dictionary<string, int>();
        
        public Dictionary<string, float> SetRandomImpurity(int grade)
        {
            Random r = new Random();
            Dictionary<string, float> results = new();
            //string[] keys = impurities.Keys.ToArray();
            
            //add impurties
            float impurityTotal = (capacity * (1 - gradeMin[grade] - buffer));
            foreach(KeyValuePair<string, float> impurity in impurities)
            {
                results.Add(impurity.Key, impurity.Value*impurityTotal);
            }
            //add main liquid
            Debug.Log(capacity*gradeMin[grade]);
            results.Add(main, capacity*gradeMin[grade]);
            //add buffer(randomized) 
            
            string[] keys = results.Keys.ToArray();
            int[] values = new int[keys.Length];

            for (int i = 0; i < (int)Math.Round(buffer * capacity * 100); i++)
            {
                values[r.Next(values.Length)]++;
            }

            for (int i = 0; i < keys.Length; i++)
            {
                results[keys[i]] += values[i] / 100f;
            }

            return results;
        }
    }

    public static void InitReagentData()
    {
        reagentDatas.Add("oxygen_can", new ReagentData()//oxygen can
        {
            main = "element_oxygen_liquid",
            impurities =
            {
                {"element_nitrogen_liquid", 0.5f},
                {"carbon_dioxide_liquid", 0.5f}
            },//lowgrade percentage
            gradeMin = [0.5f, 0.8f],//percenatge of main reagent
            capacity = 1,//in ml
            buffer = 0.1f//percentage of randomized value
        });
    }

    public static void SetReagentGrade(GameItem reagent, string reagentID, int grade = 0)
    {
        SetChemContent(reagent, reagentDatas[reagentID].SetRandomImpurity(grade));
    }

    public static void SetChemContent(GameItem reagent, Dictionary<string, float> chemContent)
    {
        foreach (KeyValuePair<string, float> compound in chemContent)
        {
            ChemicalHelper.SetChemContentML(reagent, compound.Key, compound.Value);
        }
    }
}