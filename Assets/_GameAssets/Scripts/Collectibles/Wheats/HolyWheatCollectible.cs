using UnityEngine;

public class HolyWheatCollectible : MonoBehaviour, ICollectibles
{
    [SerializeField] private WheatDesignSO _wheatDesignSO;
    [SerializeField] private PlayerController _playerController;
    public void Collect()
    {
        _playerController.SetJumpForce(_wheatDesignSO.IncreaseDescreaseMultiplier, _wheatDesignSO.ResetBoostDuration);
        Destroy(gameObject);
    }
}
