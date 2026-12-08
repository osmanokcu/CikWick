using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealtUI : MonoBehaviour
{   
    [Header("References")]
    [SerializeField] private Image[] _playerHealtImages;

    [Header("Sprites")]
    [SerializeField] private Sprite _playerHealtySprite;
    [SerializeField] private Sprite _playerUnhealtySprite;    

    [Header("Settings")]
    [SerializeField] private float _scaleDuration;

    private RectTransform[] _playerHealtTransform;

    void Awake()
    {
        _playerHealtTransform = new RectTransform[_playerHealtImages.Length];

        for(int i = 0; i < _playerHealtImages.Length; i++)
        {
            _playerHealtTransform[i] = _playerHealtImages[i].gameObject.GetComponent<RectTransform>(); 
        }
    }
    // for testing
    private void Update() 
    {
        if (Input.GetKeyDown(KeyCode.O))
        {
            AnimateDamage();
        }
        if (Input.GetKeyDown(KeyCode.P))
        {
            AnimateDamageForAll();
        }
    }
    public void AnimateDamage()
    {
        for(int i = 0; i < _playerHealtImages.Length; i++)
        {
            if(_playerHealtImages[i].sprite == _playerHealtySprite)
            {
                AnimatedDamageSprites(_playerHealtImages[i], _playerHealtTransform[i]);
                break;
            }
        }
    }
    public void AnimateDamageForAll()
    {
        for(int i = 0; i < _playerHealtImages.Length; i++)
        {
            AnimatedDamageSprites(_playerHealtImages[i], _playerHealtTransform[i]);
        }
    }
    private void AnimatedDamageSprites(Image activeImage, RectTransform acitveImageTransform)
    {
        acitveImageTransform.DOScale(0f, _scaleDuration).SetEase(Ease.InBack).OnComplete(() =>
        {
            activeImage.sprite = _playerUnhealtySprite;
            acitveImageTransform.DOScale(1f, _scaleDuration).SetEase(Ease.OutBack);
        });
    }
}
