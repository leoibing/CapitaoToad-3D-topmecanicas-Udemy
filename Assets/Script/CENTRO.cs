using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class CENTRO : MonoBehaviour {


	private CinemachineFreeLook camera;
	[SerializeField]
	private WaitForSeconds tempo = new WaitForSeconds(0.9f);
	// Use this for initialization
	void Start () {
		
		camera = GetComponent<CinemachineFreeLook>();
	}
	
	// Update is called once per frame
	void Update () {
		
		if(Input.GetKeyDown(KeyCode.Space))
		{
			camera.m_RecenterToTargetHeading.m_enabled = true;
			StartCoroutine("DesligaAlinhamento");			
		}
	}

	IEnumerator DesligaAlinhamento()
	{
		yield return tempo;
		camera.m_RecenterToTargetHeading.m_enabled = false;
	}
}
