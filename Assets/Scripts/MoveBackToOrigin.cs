using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using Unity.VisualScripting;

public class MoveBackToOrigin : MonoBehaviour
{
    public GameObject coveringGameObject;

    public List<Vector3> originalPosition = new List<Vector3> ();
    public List<Transform> moveableObjects = new List<Transform>();
    public Transform surroundKeyPosition;
    public DraggingController draggingController;
    public bool grabbedItem = false;
    GameObject currentCollisionOBJ;
    Vector3 currentScale;
    public bool movedAway;

    public GameObject targetKey;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
        if (GameObject.Find("Dragging Controller") != false)
        {
            //getting dragging controller for raycast 
            draggingController = GameObject.Find("Dragging Controller").GetComponent<DraggingController>();
        }


        for (int i = 0; i < gameObject.transform.childCount; i++) {
            // adding all children to list 
             var child = gameObject.transform.GetChild(i).gameObject;
            moveableObjects.Add(child.transform);


            
            originalPosition.Add(child.transform.localPosition);

           /*if the surrounding key position target and the Game Object covering the key is set in the inspector, 
            * change the original position of the obstructing object to the new target position
            */
           
            if (surroundKeyPosition != null)
            {
                if (coveringGameObject != null)
                {
                    if (child.transform.name == coveringGameObject.name)
                    {
                        originalPosition[i] = surroundKeyPosition.localPosition;
                    }
                }
            }

            currentCollisionOBJ = null;
            //if (targetKey != null) targetKey.GetComponent<BoxCollider2D>().size = Vector3.zero;
        }


    }

    void Update()
    {
        StartCoroutine(MovetoOriginPoint());

        //get current colliding object and store in variable when rraycast is hit and mouse button is pressed
        if (draggingController.hit)
        {
           

            if (Input.GetMouseButtonDown(0))
            {
                if (draggingController.hit.transform.name == coveringGameObject.name)
                {
                    currentCollisionOBJ = draggingController.hit.collider.gameObject;
                }
                StartCoroutine(PopAnimation());
            }
            if (Input.GetMouseButtonUp(0))
            {
                StartCoroutine(ReturnScale());

            }
        }

        for (int i = 0; i < moveableObjects.Count; i++)
        {

            //pulled moving objects over time from Unity Documentation: 
            // https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/vector3/movetowards
            //change covering game object over key 's collider very small so player can select the treasure chest. 
            

                if (coveringGameObject.transform.localPosition == surroundKeyPosition.position)
                {
                    moveableObjects[i].GetComponent<BoxCollider2D>().size = Vector3.one / 4f;
                    movedAway = true;

                    // if (targetKey != null) targetKey.GetComponent<BoxCollider2D>().size = Vector3.one*5;
                }
            

        }
    }

    IEnumerator MovetoOriginPoint() {
        float speed = 10f * Time.deltaTime; // set speed for movement

        for (int i = 0; i < moveableObjects.Count; i++)
        {
            if (moveableObjects[i].localPosition != originalPosition[i] && originalPosition[i] != surroundKeyPosition.position)
            {

                print("Move Back to origin point");
                moveableObjects[i].localPosition = Vector3.MoveTowards(moveableObjects[i].localPosition, originalPosition[i], speed);

                //if currently moving object is close to it's original position, stay at original position point
            }
                if (Vector3.Distance(moveableObjects[i].localPosition, originalPosition[i]) < 0.001f)
                {
                    moveableObjects[i].localPosition = originalPosition[i];

                }

                if (currentCollisionOBJ != null &&
                    currentCollisionOBJ.name == coveringGameObject.name &&
                    originalPosition[i] == surroundKeyPosition.position)
                {
                    moveableObjects[i].localPosition = Vector3.MoveTowards(moveableObjects[i].localPosition, originalPosition[i], speed);
                }

            
        }

            yield return new WaitForSeconds(0.2f);

    }



    IEnumerator PopAnimation() {
        draggingController.hit.transform.localScale *= 1.01f;
        yield return new WaitForSeconds(0.2f);
        
        
    }

    IEnumerator ReturnScale() {
        draggingController.hit.transform.localScale /= 1.01f;
        yield return new WaitForSeconds(0.2f);
    }
}

