using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class Gamemanager : MonoBehaviour
{

    public static Gamemanager instance;

    public int moedasQ,cristaisQ;
    public Animator casaAnim;
    [SerializeField] private Text txtValor;


    void RecuperaDados(Scene cena, LoadSceneMode modo)
    {
        casaAnim = GameObject.FindWithTag("casaAnim").GetComponent<Animator>();
        txtValor = GameObject.FindWithTag("txtValor").GetComponent<Text>();
    }


    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        SceneManager.sceneLoaded += RecuperaDados;

		moedasQ = 0;
		cristaisQ = 0;
	}

    // Start is called before the first frame update
    void Start()
    {
        MoveHeroi._respondeUIMorte += PersonagemMorreu;
        UI._respondeUIFade += CarregaCena;
    }

    void PersonagemMorreu()
    {
        //print("Morreu");
    }

    void CarregaCena()
    {
        SceneManager.LoadScene(0);
    }

    // Update is called once per frame
    void Update()
    {
        txtValor.text = moedasQ.ToString();
        AnimacaoInit();
    }

    void AnimacaoInit()
    {
        if(cristaisQ >= 3)
        {
            casaAnim.Play("CasaAnim");
        }
    }
}
