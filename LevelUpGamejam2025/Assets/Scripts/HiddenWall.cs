using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using DG.Tweening;


public class HiddenWall : MonoBehaviour
{
    SpriteRenderer SR;
    [SerializeField] float targetAlpha;
    [SerializeField] float fadeDuration;
    void Awake()
    {
        SR = gameObject.GetComponent<SpriteRenderer>();
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            SR.DOFade( targetAlpha, fadeDuration);
        }   
  }
}
