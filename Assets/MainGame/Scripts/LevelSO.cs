using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
[CreateAssetMenu()]
public class LevelSO : ScriptableObject
{
    public Transform levelPrefab;
    public int level;
    public int moveCount;
}
