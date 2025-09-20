using UnityEngine;

public class AddSlotToBackpack : MonoBehaviour
{
    public GameObject prefabsToInstantiate;
    public Transform parentObject;

    public void SpawnPrefabs()
    {
        GameObject newObject = Instantiate(prefabsToInstantiate, parentObject);
    }
}
