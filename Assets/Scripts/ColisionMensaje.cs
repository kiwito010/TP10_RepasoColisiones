using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ColisionMensaje : MonoBehaviour
{
    public TextMeshProUGUI txt_Colision;

    void Start(){
    txt_Colision.gameObject.SetActive(false);
    }


 public void OnCollisionEnter(Collision col){
    
    if (col.gameObject.CompareTag("Colision")){
        Destroy(col.gameObject);
        txt_Colision.gameObject.SetActive(true);
    }
    }
}