using UnityEngine;
using UnityEngine.SceneManagement;


public class GardenToKitchen : MonoBehaviour {
    public void GardenTransition() {
        SceneManager.LoadScene("InsideTheHouse");
    } // end GardenTransition

} // end GardenToKitchen
