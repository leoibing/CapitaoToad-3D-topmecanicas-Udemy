using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveHeroi : MonoBehaviour
{

    [SerializeField]Vector3 moveDir = Vector3.zero;
    [SerializeField] CharacterController controller;

    [SerializeField] float velMove;

    [SerializeField] Animator animator;
    
    [SerializeField] Camera camC;

    private bool pararMove = false;

    private bool nada;

    //Eventos
    public delegate void UIMorte();
    public static event UIMorte _respondeUIMorte;



    // Start is called before the first frame update
    void Start()
    {


        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        controller = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!pararMove)
        {
            if (controller.isGrounded)
            {
                CalculoMovimentoAng();
                animator.SetFloat("MoveSpeed", moveDir.magnitude * velMove, 0.03f, Time.deltaTime);
				////moveDir.y -= gravidade * Time.deltaTime;
				//controller.SimpleMove(moveDir);
			}

        }
       
    }

    void CalculoMovimentoAng()
    {
        var hori = Input.GetAxis("Horizontal");
        var vert = Input.GetAxis("Vertical");

        Vector3 frente = camC.transform.forward;
        Vector3 direita = camC.transform.right;

        frente.Normalize();
        direita.Normalize();

        moveDir = frente * vert + direita * hori;
        moveDir.y = 0;
        moveDir *= velMove;

        if(moveDir.magnitude > 0)
        {
            Quaternion rot = Quaternion.LookRotation(moveDir);
            transform.rotation = rot;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("agua"))
        {
            pararMove = true;
            animator.SetTrigger("Morte");
            if(_respondeUIMorte != null)
            {
                _respondeUIMorte();
            }

        }

        if (other.gameObject.CompareTag("vitoria"))
        {
            pararMove = true;
            animator.SetTrigger("Vitoria");

        }
    }


}
