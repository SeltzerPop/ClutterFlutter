using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEditor.Experimental.GraphView;

public class PuzzleController : MonoBehaviour
{
   public List <GameObject> starPieces = new List<GameObject>();
    public DraggingController draggingController;
    public Vector3[] rotations;
    public GameObject completed;
    public GameObject puzzle;
    public KeyController keyController;
    bool puzzleSolved;
    public Animator anim;

    public SceneTransition transition;


    void Start()
    {
        puzzle = this.gameObject;
        if (GameObject.Find("Key Controller")) keyController = GameObject.Find ("Key Controller").GetComponent<KeyController>();
        if (GameObject.Find("Dragging Controller")) draggingController = GameObject.Find("Dragging Controller").GetComponent<DraggingController>();

        for (int i = 0; i < gameObject.transform.childCount; i++) { 
            var child = gameObject.transform.GetChild(i);
            starPieces.Add(child.gameObject);
        }

        for (int i = 0; i < starPieces.Count; i ++) {
            starPieces[i].transform.localEulerAngles = rotations[Random.Range(0, rotations.Length)];
        }
    }

    void Update()
    {
        CheckPuzzle();
       

        if (completed.transform.childCount == starPieces.Count) {
                    print("WOO");
                    StartCoroutine(Exit());
                }               
        
        
    }

  

    void CheckPuzzle()
    {
        for (int i = 0; i < starPieces.Count; i++)
        {

            if (starPieces[i].transform.localEulerAngles.z <= 5f && starPieces[i].transform.localEulerAngles.z >= -5f)
            {
                starPieces[i].transform.transform.localEulerAngles = new Vector3(0, 0, 0);
               
                print("Piece" + starPieces[i].transform.name + "is correct" +
                    "\n Completed " + completed.transform.childCount + "/" + starPieces.Count);

            }
            if (starPieces[i].transform.localEulerAngles.z == 0)
            {
                starPieces[i].transform.parent = completed.transform;
            }
            else { 
                starPieces[i].transform.parent = puzzle.transform;
            }
        }
    }

    IEnumerator Exit() {
        yield return new WaitForSeconds(0.2f);

        if (SceneManager.GetSceneByName("Sample Puzzle 3").isLoaded)
        {
            transition.RightClutterWall();
        }
        else if (SceneManager.GetSceneByName("Sample Puzzle 2").isLoaded)
        {
            transition.LeftClutterWall();
        }
        else if (SceneManager.GetSceneByName("Sample Puzzle 1").isLoaded) { 
            transition.LeftClutterWall();
        }
    }
    
}
