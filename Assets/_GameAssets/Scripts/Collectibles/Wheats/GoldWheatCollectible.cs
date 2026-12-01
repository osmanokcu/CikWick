using UnityEngine;

public class GoldWheatCollectible : MonoBehaviour, ICollectibles
{
    [SerializeField] private WheatDesignSO _wheatDesignSO;
    [SerializeField] private PlayerController _playerController;
    public void Collect()
    {
        _playerController.SetMovementSpeed(_wheatDesignSO.IncreaseDescreaseMultiplier, _wheatDesignSO.ResetBoostDuration);
        Destroy(gameObject);
    }
}
