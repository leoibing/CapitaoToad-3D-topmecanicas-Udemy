using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;



public class UI : MonoBehaviour
{

    [SerializeField] private GameObject audioPrefab;
    [SerializeField] private Image[] cristais;
    private int cristalAux = 0;

    [SerializeField] private Image fadeImg;

    //Evento
    public delegate void UIFade();
    public static event UIFade _respondeUIFade;


    // Start is called before the first frame update
    void Start()
    {

        DOTween.Init();
        MoveHeroi._respondeUIMorte += EfeitoFade;
    }

    void EfeitoFade()
    {
        fadeImg.DOFade(1, 1.5f).OnComplete(EventoFade);
    }

    void EventoFade()
    {
        if(_respondeUIFade != null)
        {
            _respondeUIFade();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("moeda"))            
        {
            Destroy(other.gameObject);
            Instantiate(audioPrefab, transform.position,Quaternion.identity);
            Gamemanager.instance.moedasQ += 10;
            
        }

        if (other.gameObject.CompareTag("cristal"))
        {
            Destroy(other.gameObject);
            Instantiate(audioPrefab, new Vector3(transform.position.x,transform.position.y,transform.position.z), Quaternion.identity);
            Gamemanager.instance.cristaisQ += 1;
            
            if(cristalAux < 3)
            {
                cristais[cristalAux].color = new Color(1, 1, 1);
                cristalAux++;
            }
            //print(cristalAux);
        }
    }


}
