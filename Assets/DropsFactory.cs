using UnityEngine;

public class DropsFactory : MonoBehaviour
{
    [SerializeField]
    GameObject DropPrefab;

    public void DisplayData(List<DropData> drops)
    {
        var existingDropViews = GetComponentsInChildren<DropView>();

        //create missing
        //delete nonexistants
        //update existing views
        for (int i = existingDropViews.Length; i < drops.Count; i++)
        {
            Instantiate(DropPrefab);
        }

        for (int i = drops.Count; i < existingDropViews.Length; i++)
        {
            Destroy(existingDropViews[i]);
        }



    }
}
