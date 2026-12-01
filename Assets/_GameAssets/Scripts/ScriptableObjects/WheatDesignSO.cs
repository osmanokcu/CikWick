using UnityEngine;
[CreateAssetMenu(fileName = "WheatDesignSO", menuName = "ScriptableObjects/WheatDesignSO")]
public class WheatDesignSO : ScriptableObject
{
    [SerializeField] private float _increaseDescreaseMultiplier;
    [SerializeField] private float _resetBoostDuration;
    public float IncreaseDescreaseMultiplier => _increaseDescreaseMultiplier;
    public float ResetBoostDuration => _resetBoostDuration;
} 
