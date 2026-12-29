using System.Collections.Generic;
using UnityEngine;


[SerializeField]
public class RecipeDatabase : ScriptableObject
{
    public List<OrderData> orders;
}