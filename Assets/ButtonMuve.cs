using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Vuforia;

public class Button : MonoBehaviour
{
    public GameObject model;
    public ObserverBehaviour[] ImageTargets;
    public int currentTarget;
    public float speed = 1.0f;
    private bool isMoving = false;


    // Start is called before the first frame update
    void Start()
    {
        
    }
    public void MoveToNextMarker()
    {
        if (!isMoving) {
            StartCoroutine(MoverModelo());

        }
    }

    //coorutinas

    private IEnumerator MoverModelo()
    {
        isMoving=true;
        ObserverBehaviour target = GetNextDetectedTarget();
        if (target == null ) { 
            isMoving=false;
            yield break;

        }
        Vector3 starPosition = model.transform.position;
        Vector3 endPosition = target.transform.position;

        float journey=0;
        while (journey <= 1f){
            journey += Time.deltaTime * speed;
            model.transform.position = Vector3.Lerp(starPosition, endPosition, journey);
            yield return null;
        }


        currentTarget=(currentTarget+1)%ImageTargets.Length;
        isMoving =false;
    }
     
    private ObserverBehaviour GetNextDetectedTarget()
    {
        foreach (ObserverBehaviour target in ImageTargets){
            if(target != null && (target.TargetStatus.Status==Status.TRACKED || target.TargetStatus.Status == Status.EXTENDED_TRACKED))
            {
                return target;
            }

        }
        return null;

    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
