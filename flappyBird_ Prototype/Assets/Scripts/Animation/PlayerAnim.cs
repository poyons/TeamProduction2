
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnim : MonoBehaviour
{
    [Header("‰Hª‚ÌSprite‚ğ3‚ÂƒAƒ^ƒbƒ`‚·‚é")]
    [SerializeField] List<Sprite> birdWing;

    [Header("‰Hª‚ÌSpriteRenderer")]
    [SerializeField] SpriteRenderer wingRenderer;

    [Header("ƒAƒjƒ[ƒVƒ‡ƒ“İ’è")]
    [SerializeField] float wingInterval = 0.2f;

    private int _currentWingIndex = 0;

    private void Start()
    {
        // ‰Hª‚ª“o˜^‚³‚ê‚Ä‚¢‚È‚¯‚ê‚ÎI—¹
        if (birdWing == null || birdWing.Count == 0 || wingRenderer == null)
        {
            Debug.LogWarning("‰Hª‚Ìİ’è‚ª•s‘«‚µ‚Ä‚¢‚Ü‚·");
            return;
        }

        // Å‰‚Ì‰Hª‚ğ•\¦
        wingRenderer.sprite = birdWing[0];

        StartCoroutine(WingMove());
    }

    /// <summary>
    /// ‰Hª•\¦‚ÌØ‚è‘Ö‚¦
    /// </summary>
    IEnumerator WingMove()
    {
        while (true)
        {
            yield return new WaitForSeconds(wingInterval);

            // Ÿ‚Ì‰Hª‚Ö
            _currentWingIndex++;

            // ÅŒã‚Ü‚Åi‚ñ‚¾‚çÅ‰‚É–ß‚·
            if (_currentWingIndex >= birdWing.Count)
            {
                _currentWingIndex = 0;
            }

            // ‰Hª‚ÌSprite‚ğ•ÏX
            wingRenderer.sprite = birdWing[_currentWingIndex];
        }
    }
}
