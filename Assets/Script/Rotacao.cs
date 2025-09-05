using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Rotacao : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        DOTween.Init();
        transform.DORotate(new Vector3(90, 90, 0), 1).SetLoops(-1, LoopType.Incremental);
    }


}
